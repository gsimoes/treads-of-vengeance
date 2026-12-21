using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ThreadsOfVengeance.Core;
using UnityEngine;

namespace ThreadsOfVengeance.Playtest
{
    // Watches a scenario play. Answers what the checks ask and writes the timeline an agent reads afterwards.
    internal sealed class Recorder : IReadings, IDisposable
    {
        private const int MostErrors = 20;

        private sealed class Track
        {
            public float Now, AtMark, Min, Max;
        }

        private sealed class Trail
        {
            public string Now;
            public readonly List<string> Path = new List<string>();
        }

        private readonly Dictionary<string, Track> numbers = new Dictionary<string, Track>();
        private readonly Dictionary<string, Trail> texts = new Dictionary<string, Trail>();
        private readonly Dictionary<string, int> counts = new Dictionary<string, int>();
        private readonly HashSet<string> broken = new HashSet<string>();
        private readonly StreamWriter timeline;
        private readonly int fps, sampleEvery;
        private int frame, markFrame;

        public readonly List<string> Errors = new List<string>();
        public int Warnings { get; private set; }

        // Game time since the scenario started. Frames are a fixed length, so this repeats exactly.
        public float Now => frame / (float)fps;

        public IEnumerable<string> Known => numbers.Keys.Concat(texts.Keys).Concat(counts.Keys).Append("time");

        public Recorder(string file, int fps)
        {
            this.fps = fps;
            sampleEvery = Mathf.Max(1, fps / 10);
            timeline = new StreamWriter(file, false, new UTF8Encoding(false)) { AutoFlush = true };
            Telemetry.Emitted += OnEmitted;
            Application.logMessageReceived += OnLog;
            Read();
            Mark("start");
        }

        // Call once after each frame the game has played.
        public void Advance()
        {
            frame++;
            Read();
        }

        // Checks that look back (max, min, span, delta, count, path, time) look back to the latest mark.
        public void Mark(string label)
        {
            markFrame = frame;
            foreach (Track track in numbers.Values) track.AtMark = track.Min = track.Max = track.Now;
            foreach (Trail trail in texts.Values)
            {
                trail.Path.Clear();
                trail.Path.Add(trail.Now);
            }
            counts.Clear();
            Write(Line("mark").Add("name", label));
        }

        public void Note(string kind, string name, string value = null, bool? ok = null, string note = null)
        {
            JsonLine line = Line(kind).Add("name", name);
            if (value != null) line.Add("value", value);
            if (ok.HasValue) line.Add("ok", ok.Value);
            if (!string.IsNullOrEmpty(note)) line.Add("note", note);
            Write(line);
        }

        public bool TryRead(string function, string name, out float number, out string text)
        {
            number = 0f;
            text = null;
            if (function == "count")
            {
                // An event that has not fired counts as zero, so a misspelt name reads 0 rather than failing.
                counts.TryGetValue(name, out int count);
                number = count;
                return true;
            }
            if (function == "path")
            {
                if (!texts.TryGetValue(name, out Trail trail)) return false;
                text = string.Join(">", trail.Path);
                return true;
            }
            if (function == null && name == "time")
            {
                number = (frame - markFrame) / (float)fps;
                return true;
            }
            if (numbers.TryGetValue(name, out Track track))
            {
                switch (function)
                {
                    case null: number = track.Now; break;
                    case "max": number = track.Max; break;
                    case "min": number = track.Min; break;
                    case "span": number = track.Max - track.Min; break;
                    case "delta": number = track.Now - track.AtMark; break;
                }
                return true;
            }
            if (function == null && texts.TryGetValue(name, out Trail current))
            {
                text = current.Now;
                return true;
            }
            return false;
        }

        public void Dispose()
        {
            Telemetry.Emitted -= OnEmitted;
            Application.logMessageReceived -= OnLog;
            timeline.Dispose();
        }

        private void Read()
        {
            foreach (KeyValuePair<string, Func<float>> probe in Telemetry.Numbers.ToList())
            {
                if (!TryProbe(probe.Key, probe.Value, out float value)) continue;
                if (float.IsNaN(value) || float.IsInfinity(value))
                {
                    Break(probe.Key, "read " + value);
                    continue;
                }
                if (!numbers.TryGetValue(probe.Key, out Track track))
                    numbers[probe.Key] = track = new Track { AtMark = value, Min = value, Max = value };
                track.Now = value;
                track.Min = Mathf.Min(track.Min, value);
                track.Max = Mathf.Max(track.Max, value);
            }

            foreach (KeyValuePair<string, Func<string>> probe in Telemetry.Texts.ToList())
            {
                if (!TryProbe(probe.Key, probe.Value, out string value)) continue;
                value = value ?? "";
                if (!texts.TryGetValue(probe.Key, out Trail trail))
                {
                    texts[probe.Key] = trail = new Trail { Now = value };
                    trail.Path.Add(value);
                    Write(Line("state").Add("name", probe.Key).Add("value", value));
                }
                else if (trail.Now != value)
                {
                    Write(Line("state").Add("name", probe.Key).Add("value", value).Add("was", trail.Now));
                    trail.Now = value;
                    trail.Path.Add(value);
                }
            }

            if (frame % sampleEvery != 0 || numbers.Count == 0) return;
            JsonLine sample = Line("sample");
            foreach (KeyValuePair<string, Track> entry in numbers.OrderBy(n => n.Key, StringComparer.Ordinal))
                sample.Add(entry.Key, entry.Value.Now);
            Write(sample);
        }

        private bool TryProbe<T>(string name, Func<T> read, out T value)
        {
            try
            {
                value = read();
                return true;
            }
            catch (Exception problem)
            {
                value = default;
                Break(name, "threw " + problem.GetType().Name + ": " + problem.Message);
                return false;
            }
        }

        // A reading that cannot be trusted fails the scenario once, rather than once a frame.
        private void Break(string name, string what)
        {
            if (!broken.Add(name)) return;
            Fail($"reading '{name}' {what}");
            Write(Line("log").Add("name", "Telemetry").Add("value", $"reading '{name}' {what}"));
        }

        private void Fail(string message)
        {
            if (Errors.Count < MostErrors) Errors.Add(message);
            else if (Errors.Count == MostErrors) Errors.Add("more errors followed; see the timeline");
        }

        private void OnEmitted(string name, string detail)
        {
            counts.TryGetValue(name, out int count);
            counts[name] = count + 1;
            // Raised while the next frame plays, so it carries that frame's time.
            var line = new JsonLine().Add("t", (frame + 1) / (float)fps).Add("kind", "event").Add("name", name);
            if (!string.IsNullOrEmpty(detail)) line.Add("value", detail);
            Write(line);
        }

        private void OnLog(string message, string stack, LogType type)
        {
            if (type == LogType.Warning) Warnings++;
            bool error = type == LogType.Error || type == LogType.Exception || type == LogType.Assert;
            if (error) Fail($"{type}: {message}");
            JsonLine line = Line("log").Add("name", type.ToString()).Add("value", message);
            if (error && !string.IsNullOrEmpty(stack)) line.Add("stack", stack.Trim());
            Write(line);
        }

        private JsonLine Line(string kind) => new JsonLine().Add("t", Now).Add("kind", kind);

        private void Write(JsonLine line) => timeline.WriteLine(line.ToString());
    }
}
