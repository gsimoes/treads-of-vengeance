using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace ThreadsOfVengeance.Playtest
{
    // Every file under Playtests/scenarios becomes one test here, so scenarios run the same way
    // from Tools/playtest.py, the editor's Test Runner, or an MCP test call.
    [Category("Playtest")]
    public sealed class Scenarios
    {
        private static IEnumerable<string> Names() => PlaytestRun.ScenarioNames();

        [UnityTest]
        public IEnumerator Play([ValueSource(nameof(Names))] string name)
        {
            Scenario scenario = Scenario.Load(PlaytestRun.ScenarioFile(name));
            var result = new PlaytestRun.Result { name = name, about = scenario.about ?? "" };
            IEnumerator play = ScenarioPlayer.Play(scenario, Path.Combine(PlaytestRun.OutputFolder, name), result);
            try
            {
                while (true)
                {
                    try
                    {
                        if (!play.MoveNext()) break;
                    }
                    catch (Exception problem)
                    {
                        result.failures.Add($"the playtest harness threw {problem}");
                        break;
                    }
                    yield return play.Current;
                }
            }
            finally
            {
                (play as IDisposable)?.Dispose();
                result.status = result.failures.Count + result.errors.Count == 0 ? "passed" : "failed";
                PlaytestRun.Report(result);
            }

            if (result.status != "passed")
                Assert.Fail(string.Join("\n", result.failures.Concat(result.errors)));
        }
    }
}
