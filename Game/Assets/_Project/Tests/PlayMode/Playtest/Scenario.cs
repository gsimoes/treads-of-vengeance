using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace ThreadsOfVengeance.Playtest
{
    // One scripted playthrough, read from Playtests/scenarios/<name>.json.
    [Serializable]
    public sealed class Scenario
    {
        public string about;
        public string scene;
        public int fps = 60;
        public Step[] steps;

        [NonSerialized] public string Unreadable;

        [Serializable]
        public sealed class Step
        {
            // Exactly one of these says what the step does.
            public string press, release, tap, hold;
            public float wait;
            public float[] aim;
            public string until, expect, mark, shot, bot;

            // Details for the step above.
            public float seconds;
            public float within;
            public float film;
            public int seed;
            public string note;

            public List<string> Verbs()
            {
                var verbs = new List<string>();
                if (!string.IsNullOrEmpty(press)) verbs.Add("press");
                if (!string.IsNullOrEmpty(release)) verbs.Add("release");
                if (!string.IsNullOrEmpty(tap)) verbs.Add("tap");
                if (!string.IsNullOrEmpty(hold)) verbs.Add("hold");
                if (wait > 0f) verbs.Add("wait");
                if (aim != null && aim.Length > 0) verbs.Add("aim");
                if (!string.IsNullOrEmpty(until)) verbs.Add("until");
                if (!string.IsNullOrEmpty(expect)) verbs.Add("expect");
                if (!string.IsNullOrEmpty(mark)) verbs.Add("mark");
                if (!string.IsNullOrEmpty(shot)) verbs.Add("shot");
                if (!string.IsNullOrEmpty(bot)) verbs.Add("bot");
                return verbs;
            }
        }

        public static Scenario Load(string file)
        {
            try
            {
                return JsonUtility.FromJson<Scenario>(File.ReadAllText(file)) ?? new Scenario { Unreadable = "the file is empty" };
            }
            catch (Exception problem) when (problem is ArgumentException || problem is IOException)
            {
                return new Scenario { Unreadable = problem.Message };
            }
        }

        // Everything wrong with the file that can be known without playing it.
        public List<string> Problems()
        {
            var found = new List<string>();
            if (Unreadable != null)
            {
                found.Add("cannot read the scenario: " + Unreadable);
                return found;
            }

            if (string.IsNullOrWhiteSpace(about)) found.Add("'about' is missing: say in one sentence what this playthrough proves");
            if (string.IsNullOrWhiteSpace(scene)) found.Add("'scene' is missing: give a path such as Assets/_Project/Scenes/RenPreview.unity");
            else if (!File.Exists(Path.Combine(PlaytestRun.ProjectFolder, scene))) found.Add($"scene '{scene}' does not exist");
            if (fps < 10 || fps > 240) found.Add($"'fps' is {fps}; use 10 to 240");
            if (steps == null || steps.Length == 0) found.Add("'steps' is empty");

            for (int i = 0; steps != null && i < steps.Length; i++)
            {
                Step step = steps[i];
                List<string> verbs = step.Verbs();
                if (verbs.Count != 1)
                {
                    found.Add($"step {i + 1} must do exactly one thing but does {verbs.Count}" +
                        (verbs.Count > 0 ? $" ({string.Join(", ", verbs)})" : "; check the spelling of its key"));
                    continue;
                }

                // JsonUtility leaves an absent string empty rather than null.
                string button = new[] { step.press, step.release, step.tap, step.hold }.FirstOrDefault(b => !string.IsNullOrEmpty(b));
                bool named = button != null && button[0] == '$' && button.Length > 1 && verbs[0] != "release";
                if (button != null && !named && !InputDriver.Knows(button))
                    found.Add($"step {i + 1}: '{button}' is not a key or mouse button. {InputDriver.Help}");
                if (verbs[0] == "bot" && !FightBot.Styles.Contains(step.bot))
                    found.Add($"step {i + 1}: there is no '{step.bot}' bot; use {string.Join(", ", FightBot.Styles)}");
                if (verbs[0] == "hold" && step.seconds <= 0f) found.Add($"step {i + 1}: 'hold' needs 'seconds'");
                if (verbs[0] == "aim" && (step.aim.Length != 2 || step.aim[0] < 0f || step.aim[0] > 1f || step.aim[1] < 0f || step.aim[1] > 1f))
                    found.Add($"step {i + 1}: 'aim' is [x, y] across the view, each from 0 to 1 starting bottom left");

                string check = verbs[0] == "until" ? step.until : verbs[0] == "expect" ? step.expect : null;
                if (check == null) continue;
                try
                {
                    Expression.Parse(check);
                }
                catch (FormatException problem)
                {
                    found.Add($"step {i + 1}: {problem.Message}");
                }
            }
            return found;
        }
    }
}
