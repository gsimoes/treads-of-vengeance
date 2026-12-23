using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using ThreadsOfVengeance.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ThreadsOfVengeance.Playtest
{
    // Plays one scenario: loads its scene, drives the inputs, checks what it expects.
    // Yields only null or an AsyncOperation, so the caller can step it and catch what it throws.
    internal static class ScenarioPlayer
    {
        // Every run sees the same view, whatever window or screen it happens to have.
        private const float Aspect = 16f / 9f;
        private const float DefaultWait = 5f;

        public static IEnumerator Play(Scenario scenario, string folder, PlaytestRun.Result result)
        {
            List<string> problems = scenario.Problems();
            if (problems.Count > 0)
            {
                result.failures.AddRange(problems);
                yield break;
            }

            Directory.CreateDirectory(folder);
            float pace = Time.captureDeltaTime;
            var input = new InputDriver();
            Recorder recorder = null;
            try
            {
                // Fixed-length frames: a run repeats exactly and takes no longer than the machine needs.
                Time.captureDeltaTime = 1f / scenario.fps;
                input.Begin();
                yield return Load(scenario.scene);
                foreach (Camera camera in Camera.allCameras) camera.aspect = Aspect;
                yield return null;

                recorder = new Recorder(Path.Combine(folder, "events.jsonl"), scenario.fps);
                result.timeline = "events.jsonl";
                for (int i = 0; i < scenario.steps.Length; i++)
                {
                    Scenario.Step step = scenario.steps[i];
                    string verb = step.Verbs()[0];
                    string label = $"step {i + 1}";
                    string why = string.IsNullOrEmpty(step.note) ? "" : $" ({step.note})";

                    if (verb == "press" || verb == "tap" || verb == "hold")
                    {
                        string button = verb == "press" ? step.press : verb == "tap" ? step.tap : step.hold;
                        if (button[0] == '$')
                        {
                            // The game chose the key, so ask it which one.
                            string reading = button.Substring(1);
                            button = Telemetry.Texts.TryGetValue(reading, out var read) ? read() : null;
                            if (button == null || !InputDriver.Knows(button))
                            {
                                result.failures.Add($"{label}: {reading} is '{button ?? "not reported"}', which is not a key to press{why}");
                                break;
                            }
                        }
                        input.Press(button);
                        recorder.Note("input", "press", button);
                        if (verb == "press") continue;
                        for (int left = verb == "tap" ? 1 : Frames(step.seconds, scenario.fps); left > 0; left--)
                        {
                            yield return null;
                            recorder.Advance();
                        }
                        input.Release(button);
                        recorder.Note("input", "release", button);
                    }
                    else if (verb == "release")
                    {
                        input.Release(step.release);
                        recorder.Note("input", "release", step.release);
                    }
                    else if (verb == "wait")
                    {
                        for (int left = Frames(step.wait, scenario.fps); left > 0; left--)
                        {
                            yield return null;
                            recorder.Advance();
                        }
                    }
                    else if (verb == "aim")
                    {
                        var view = new Vector3(step.aim[0], step.aim[1], 0f);
                        Camera camera = Camera.main;
                        Vector2 point = camera != null
                            ? (Vector2)camera.ViewportToScreenPoint(view)
                            : new Vector2(view.x * Screen.width, view.y * Screen.height);
                        input.Aim(point);
                        recorder.Note("input", "aim", string.Format(CultureInfo.InvariantCulture, "{0:0.###},{1:0.###}", view.x, view.y));
                    }
                    else if (verb == "mark")
                    {
                        recorder.Mark(step.mark);
                    }
                    else if (verb == "shot")
                    {
                        string file = Path.Combine("shots", step.shot + ".png");
                        string problem = Snapshot.Take(Path.Combine(folder, file));
                        if (problem == null) result.shots.Add(file.Replace('\\', '/'));
                        else result.failures.Add($"{label}: could not take shot '{step.shot}': {problem}");
                        recorder.Note("shot", step.shot, problem ?? file.Replace('\\', '/'), problem == null);
                    }
                    else if (verb == "bot")
                    {
                        var bot = new FightBot(step.bot, step.seed, input);
                        float limit = step.within > 0f ? step.within : 60f;
                        int left = Frames(limit, scenario.fps), every = step.film > 0f ? Frames(step.film, scenario.fps) : 0;
                        for (int f = 0; left > 0 && !FightBot.Over; left--, f++)
                        {
                            if (every > 0 && f % every == 0) Snapshot.Take(Path.Combine(folder, "film", $"{f / every:0000}.png"));
                            bot.Step(1f / scenario.fps);
                            yield return null;
                            recorder.Advance();
                        }
                        bot.Stop();
                        recorder.Note("bot", step.bot, FightBot.Over ? "finished" : "ran out of time", FightBot.Over);
                        if (!FightBot.Over)
                            result.failures.Add($"{label}: the {step.bot} bot did not finish the fight in {limit.ToString("0", CultureInfo.InvariantCulture)}s{why}");
                    }
                    else if (verb == "expect")
                    {
                        Expression.Outcome outcome = Expression.Parse(step.expect).Evaluate(recorder);
                        recorder.Note("expect", step.expect, outcome.Problem ?? outcome.Actual, outcome.Ok, step.note);
                        if (outcome.Ok) continue;
                        result.failures.Add(outcome.Problem != null
                            ? $"{label}: cannot check '{step.expect}': {outcome.Problem}{why}"
                            : $"{label}: expected {step.expect} but got {outcome.Actual}{why}");
                    }
                    else
                    {
                        Expression check = Expression.Parse(step.until);
                        float limit = step.within > 0f ? step.within : DefaultWait;
                        Expression.Outcome outcome = check.Evaluate(recorder);
                        for (int left = Frames(limit, scenario.fps); left > 0 && !outcome.Ok; left--)
                        {
                            yield return null;
                            recorder.Advance();
                            outcome = check.Evaluate(recorder);
                        }
                        recorder.Note("until", step.until, outcome.Problem ?? outcome.Actual, outcome.Ok, step.note);
                        if (outcome.Ok) continue;
                        result.failures.Add(outcome.Problem != null
                            ? $"{label}: cannot check '{step.until}': {outcome.Problem}{why}"
                            : $"{label}: waited {limit.ToString("0.##", CultureInfo.InvariantCulture)}s for {step.until} but it stayed {outcome.Actual}{why}");
                        // Whatever follows assumed the wait succeeded, so its failures would only be noise.
                        break;
                    }
                }
            }
            finally
            {
                if (recorder != null)
                {
                    result.seconds = recorder.Now;
                    result.warnings = recorder.Warnings;
                    result.errors.AddRange(recorder.Errors);
                    recorder.Dispose();
                }
                input.Dispose();
                Time.captureDeltaTime = pace;
            }
        }

        private static int Frames(float seconds, int fps) => Mathf.Max(1, Mathf.RoundToInt(seconds * fps));

        private static AsyncOperation Load(string scene)
        {
#if UNITY_EDITOR
            // Loads by path, so a scene does not have to be in the build settings to be played.
            return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                scene, new LoadSceneParameters(LoadSceneMode.Single));
#else
            return SceneManager.LoadSceneAsync(scene, LoadSceneMode.Single);
#endif
        }
    }
}
