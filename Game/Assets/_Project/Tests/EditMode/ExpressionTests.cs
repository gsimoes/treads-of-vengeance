using System;
using System.Collections.Generic;
using NUnit.Framework;
using ThreadsOfVengeance.Playtest;

namespace ThreadsOfVengeance.Tests
{
    public sealed class ExpressionTests
    {
        // Answers with whatever the test put in, keyed the way a check asks: "max(ren.height)" or "ren.move".
        private sealed class Fixed : IReadings
        {
            public readonly Dictionary<string, float> Numbers = new Dictionary<string, float>();
            public readonly Dictionary<string, string> Texts = new Dictionary<string, string>();

            public IEnumerable<string> Known => Numbers.Keys;

            public bool TryRead(string function, string name, out float number, out string text)
            {
                string key = function == null ? name : $"{function}({name})";
                text = null;
                if (Numbers.TryGetValue(key, out number)) return true;
                return Texts.TryGetValue(key, out text);
            }
        }

        private static Expression.Outcome Check(string source, Fixed readings) => Expression.Parse(source).Evaluate(readings);

        [Test]
        public void ReadsEveryPart()
        {
            Expression parsed = Expression.Parse("  span(ren.height)  ~  1.9 +- 0.05 ");
            Assert.AreEqual("span", parsed.Function);
            Assert.AreEqual("ren.height", parsed.Name);
            Assert.AreEqual("~", parsed.Operator);
            Assert.AreEqual("1.9", parsed.Value);
            Assert.AreEqual(0.05f, parsed.Tolerance);
        }

        [Test]
        public void ABareNameHasNoFunction()
        {
            Expression parsed = Expression.Parse("ren.move == Idle");
            Assert.IsNull(parsed.Function);
            Assert.AreEqual("ren.move", parsed.Name);
            Assert.AreEqual("Idle", parsed.Value);
        }

        [TestCase("ren.x > 1", 1.5f, true)]
        [TestCase("ren.x > 1", 1f, false)]
        [TestCase("ren.x >= 1", 1f, true)]
        [TestCase("ren.x < 1", 0.5f, true)]
        [TestCase("ren.x <= 1", 1.01f, false)]
        [TestCase("ren.x == 1", 1f, true)]
        [TestCase("ren.x != 1", 1f, false)]
        [TestCase("ren.x ~ 1 +- 0.1", 1.1f, true)]
        [TestCase("ren.x ~ 1 +- 0.1", 1.101f, false)]
        [TestCase("ren.x ~ 1 +- 0.1", 0.85f, false)]
        [TestCase("ren.x ~ -4.44 +- 0.01", -4.445f, true)]
        public void ComparesNumbers(string source, float actual, bool passes)
        {
            var readings = new Fixed { Numbers = { ["ren.x"] = actual } };
            Assert.AreEqual(passes, Check(source, readings).Ok);
        }

        [TestCase("ren.move == Idle", "Idle", true)]
        [TestCase("ren.move == Idle", "Run", false)]
        [TestCase("ren.move != Idle", "Run", true)]
        [TestCase("path(ren.move) has Jab>Cross", "Idle>Jab>Cross>Kick", true)]
        [TestCase("path(ren.move) has Jab>Kick", "Idle>Jab>Cross>Kick", false)]
        [TestCase("path(ren.move) == Idle>Jab>Idle", "Idle>Jab>Idle", true)]
        public void ComparesText(string source, string actual, bool passes)
        {
            Expression parsed = Expression.Parse(source);
            string key = parsed.Function == null ? parsed.Name : $"{parsed.Function}({parsed.Name})";
            var readings = new Fixed { Texts = { [key] = actual } };
            Assert.AreEqual(passes, parsed.Evaluate(readings).Ok);
        }

        [Test]
        public void ReportsWhatItSaw()
        {
            var readings = new Fixed { Numbers = { ["max(ren.height)"] = 1.52f } };
            Expression.Outcome outcome = Check("max(ren.height) ~ 1.9 +- 0.05", readings);
            Assert.IsFalse(outcome.Ok);
            Assert.AreEqual("1.52", outcome.Actual);
            Assert.IsNull(outcome.Problem);
        }

        [Test]
        public void NamesWhatIsKnownWhenTheReadingIsMissing()
        {
            var readings = new Fixed { Numbers = { ["ren.x"] = 0f } };
            Expression.Outcome outcome = Check("ren.y == 0", readings);
            Assert.IsFalse(outcome.Ok);
            StringAssert.Contains("ren.y", outcome.Problem);
            StringAssert.Contains("ren.x", outcome.Problem);
        }

        [Test]
        public void ExplainsAnOrderedComparisonOfText()
        {
            var readings = new Fixed { Texts = { ["ren.move"] = "Idle" } };
            Expression.Outcome outcome = Check("ren.move > 3", readings);
            Assert.IsFalse(outcome.Ok);
            StringAssert.Contains("text", outcome.Problem);
        }

        [TestCase("")]
        [TestCase("ren.x")]
        [TestCase("ren.x = 1")]
        [TestCase("ren.x ~ 1")]
        [TestCase("ren.x == 1 +- 0.1")]
        [TestCase("ren.x > fast")]
        [TestCase("average(ren.x) > 1")]
        [TestCase("path(ren.move) > 1")]
        [TestCase("count(fx.snap) == once")]
        [TestCase("max(ren.x) has 1")]
        public void RejectsWhatItCannotRead(string source)
        {
            Assert.Throws<FormatException>(() => Expression.Parse(source));
        }
    }
}
