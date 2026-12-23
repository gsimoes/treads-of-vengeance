using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using ThreadsOfVengeance.Playtest;

namespace ThreadsOfVengeance.Tests
{
    // Catches a misspelt key or an unreadable check in seconds, before anything is played.
    public sealed class ScenarioFilesTests
    {
        private static IEnumerable<string> Names() => PlaytestRun.ScenarioNames();

        [Test]
        public void IsWellFormed([ValueSource(nameof(Names))] string name)
        {
            List<string> problems = Scenario.Load(PlaytestRun.ScenarioFile(name)).Problems();
            Assert.IsEmpty(problems, string.Join("\n", problems));
        }

        [Test]
        public void ReportsEveryProblemInAFile()
        {
            string file = Path.Combine(Path.GetTempPath(), "tov-broken-scenario.json");
            File.WriteAllText(file, @"{
                ""scene"": ""Assets/Nowhere.unity"",
                ""steps"": [
                    { ""tap"": ""w"", ""wait"": 1 },
                    { ""presss"": ""w"" },
                    { ""tap"": ""1"" },
                    { ""hold"": ""d"" },
                    { ""aim"": [2, 0.5] },
                    { ""expect"": ""ren.x ~ 1"" },
                    { ""tap"": ""space"" },
                    { ""tap"": ""$ren.prompt"" },
                    { ""release"": ""$ren.prompt"" }
                ]
            }");
            try
            {
                List<string> problems = Scenario.Load(file).Problems();
                Assert.AreEqual(9, problems.Count, string.Join("\n", problems));
                Assert.IsTrue(problems.Any(p => p.Contains("'about'")));
                Assert.IsTrue(problems.Any(p => p.Contains("Assets/Nowhere.unity")));
                Assert.IsTrue(problems.Any(p => p.StartsWith("step 1 ") && p.Contains("tap, wait")));
                Assert.IsTrue(problems.Any(p => p.StartsWith("step 2 ") && p.Contains("spelling")));
                Assert.IsTrue(problems.Any(p => p.StartsWith("step 3:") && p.Contains("'1'")));
                Assert.IsTrue(problems.Any(p => p.StartsWith("step 4:") && p.Contains("seconds")));
                Assert.IsTrue(problems.Any(p => p.StartsWith("step 5:") && p.Contains("aim")));
                Assert.IsTrue(problems.Any(p => p.StartsWith("step 6:") && p.Contains("+-")));
                Assert.IsTrue(problems.Any(p => p.StartsWith("step 9:") && p.Contains("$ren.prompt")));
            }
            finally
            {
                File.Delete(file);
            }
        }

        [Test]
        public void ReportsAFileItCannotParse()
        {
            string file = Path.Combine(Path.GetTempPath(), "tov-unparsable-scenario.json");
            File.WriteAllText(file, "{ \"steps\": [ ");
            try
            {
                List<string> problems = Scenario.Load(file).Problems();
                Assert.AreEqual(1, problems.Count);
                StringAssert.StartsWith("cannot read the scenario", problems[0]);
            }
            finally
            {
                File.Delete(file);
            }
        }
    }
}
