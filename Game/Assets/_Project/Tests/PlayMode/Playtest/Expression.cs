using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace ThreadsOfVengeance.Playtest
{
    // A check written in a scenario, such as "max(ren.height) ~ 1.9 +- 0.05".
    public sealed class Expression
    {
        public const string Help =
            "Write '<reading> <op> <value>'. A reading is a name, 'time', or max|min|span|delta|count|path(name). " +
            "An op is == != < <= > >=, '~' followed by '+- tolerance', or 'has' for text.";

        public static readonly string[] Functions = { "max", "min", "span", "delta", "count", "path" };

        private static readonly Regex Shape = new Regex(
            @"^\s*(?:(?<fn>[a-z]+)\(\s*(?<name>[^()\s]+)\s*\)|(?<name>[^()\s]+))" +
            @"\s+(?<op>==|!=|<=|>=|<|>|~|has)\s+(?<value>.+?)(?:\s+\+-\s*(?<tol>\S+))?\s*$");

        public string Source { get; private set; }
        public string Function { get; private set; }
        public string Name { get; private set; }
        public string Operator { get; private set; }
        public string Value { get; private set; }
        public float Tolerance { get; private set; }

        public readonly struct Outcome
        {
            public readonly bool Ok;
            public readonly string Actual;
            public readonly string Problem;

            public Outcome(bool ok, string actual, string problem = null)
            {
                Ok = ok;
                Actual = actual;
                Problem = problem;
            }
        }

        public static Expression Parse(string source)
        {
            Match match = Shape.Match(source ?? "");
            if (!match.Success) throw new FormatException($"Cannot read '{source}'. {Help}");

            var parsed = new Expression
            {
                Source = source.Trim(),
                Function = match.Groups["fn"].Success ? match.Groups["fn"].Value : null,
                Name = match.Groups["name"].Value,
                Operator = match.Groups["op"].Value,
                Value = match.Groups["value"].Value.Trim()
            };
            if (parsed.Function != null && !Functions.Contains(parsed.Function))
                throw new FormatException($"'{parsed.Function}' in '{source}' is not one of {string.Join(", ", Functions)}.");

            bool text = parsed.Function == "path";
            bool numeric = parsed.Function != null && !text;
            bool ordered = parsed.Operator != "==" && parsed.Operator != "!=" && parsed.Operator != "has";
            if (text && ordered) throw new FormatException($"'{source}' compares text, so use ==, != or has.");
            if (numeric && parsed.Operator == "has") throw new FormatException($"'{source}' compares a number, so 'has' does not apply.");
            if ((numeric || ordered) && !TryNumber(parsed.Value, out _))
                throw new FormatException($"'{source}' compares a number but '{parsed.Value}' is not one.");

            Group tolerance = match.Groups["tol"];
            if (parsed.Operator == "~")
            {
                if (!tolerance.Success || !TryNumber(tolerance.Value, out float within) || within < 0f)
                    throw new FormatException($"'{source}' uses ~, so say how close is close enough: '~ 1.9 +- 0.05'.");
                parsed.Tolerance = within;
            }
            else if (tolerance.Success)
                throw new FormatException($"'{source}' gives a tolerance, which only applies to ~.");
            return parsed;
        }

        public Outcome Evaluate(IReadings readings)
        {
            if (!readings.TryRead(Function, Name, out float number, out string text))
                return new Outcome(false, null,
                    $"nothing is called '{Name}'. Known: {string.Join(", ", readings.Known.OrderBy(n => n))}");

            if (text != null)
            {
                switch (Operator)
                {
                    case "==": return new Outcome(text == Value, text);
                    case "!=": return new Outcome(text != Value, text);
                    case "has": return new Outcome(text.Contains(Value), text);
                    default: return new Outcome(false, text, $"'{Name}' is text, so use ==, != or has");
                }
            }

            string actual = number.ToString("0.####", CultureInfo.InvariantCulture);
            if (!TryNumber(Value, out float expected))
                return new Outcome(false, actual, $"'{Name}' is a number but '{Value}' is not");
            switch (Operator)
            {
                case "==": return new Outcome(Mathf.Approximately(number, expected), actual);
                case "!=": return new Outcome(!Mathf.Approximately(number, expected), actual);
                case "<": return new Outcome(number < expected, actual);
                case "<=": return new Outcome(number <= expected, actual);
                case ">": return new Outcome(number > expected, actual);
                case ">=": return new Outcome(number >= expected, actual);
                // Readings are reported to four decimals, so one that reads as exactly on the edge passes.
                case "~": return new Outcome(Mathf.Abs(number - expected) <= Tolerance + 0.00005f, actual);
                default: return new Outcome(false, actual, $"'{Name}' is a number, so 'has' does not apply");
            }
        }

        private static bool TryNumber(string value, out float number) =>
            float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out number);
    }
}
