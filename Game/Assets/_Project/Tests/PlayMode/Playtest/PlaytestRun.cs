using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace ThreadsOfVengeance.Playtest
{
    // Where a run reads its scenarios and writes what happened. Tools/playtest.py sets the
    // environment variables; a run started inside the editor falls back to the repository's folders.
    public static class PlaytestRun
    {
        [Serializable]
        public sealed class Summary
        {
            public string status;
            public string unity;
            public bool headless;
            public int passed, failed;
            public List<Result> scenarios = new List<Result>();
        }

        [Serializable]
        public sealed class Result
        {
            public string name, about, status;
            public float seconds;
            public int warnings;
            public string timeline;
            public List<string> failures = new List<string>();
            public List<string> errors = new List<string>();
            public List<string> shots = new List<string>();
        }

        private static Summary summary;
        private static string output;

        public static string ProjectFolder => Path.GetDirectoryName(Application.dataPath);

        public static string ScenarioFolder =>
            Setting("TOV_PLAYTEST_SCENARIOS") ?? Path.GetFullPath(Path.Combine(ProjectFolder, "..", "Playtests", "scenarios"));

        public static string OutputFolder => output ??= Setting("TOV_PLAYTEST_OUT") ?? Path.GetFullPath(
            Path.Combine(ProjectFolder, "..", ".playtest", "runs", DateTime.Now.ToString("yyyyMMdd-HHmmss") + "-editor"));

        public static string ScenarioFile(string name) => Path.Combine(ScenarioFolder, name + ".json");

        // Names are paths under the scenario folder without the extension, such as "ren/jump".
        public static IEnumerable<string> ScenarioNames()
        {
            if (!Directory.Exists(ScenarioFolder)) return Enumerable.Empty<string>();
            string only = Setting("TOV_PLAYTEST_ONLY");
            string[] chosen = only?.Split(';');
            return Directory.GetFiles(ScenarioFolder, "*.json", SearchOption.AllDirectories)
                .Select(file => Path.ChangeExtension(Path.GetRelativePath(ScenarioFolder, file), null).Replace('\\', '/'))
                .Where(name => chosen == null || chosen.Contains(name))
                .OrderBy(name => name, StringComparer.Ordinal);
        }

        // Rewritten after every scenario, so a run that dies midway still leaves what it learned.
        public static void Report(Result result)
        {
            summary ??= new Summary { unity = Application.unityVersion, headless = Application.isBatchMode };
            summary.scenarios.Add(result);
            summary.passed = summary.scenarios.Count(s => s.status == "passed");
            summary.failed = summary.scenarios.Count - summary.passed;
            summary.status = summary.failed == 0 ? "passed" : "failed";
            Directory.CreateDirectory(OutputFolder);
            File.WriteAllText(Path.Combine(OutputFolder, "summary.json"), JsonUtility.ToJson(summary, true));
        }

        private static string Setting(string name)
        {
            string value = Environment.GetEnvironmentVariable(name);
            return string.IsNullOrWhiteSpace(value) ? null : value;
        }

        // Play mode can start without reloading the domain, which would append to the previous run.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            summary = null;
            output = null;
        }
    }
}
