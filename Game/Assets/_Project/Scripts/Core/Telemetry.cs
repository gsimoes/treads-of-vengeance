using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ThreadsOfVengeance.Core
{
    // What the game reports about itself to a playtest. Nothing is read until a playtest listens.
    public static class Telemetry
    {
        private static readonly Dictionary<string, Func<float>> numbers = new Dictionary<string, Func<float>>();
        private static readonly Dictionary<string, Func<string>> texts = new Dictionary<string, Func<string>>();

        // Raised for things that happen in an instant: a hit lands, an effect fires, a door opens.
        public static event Action<string, string> Emitted;

        public static IReadOnlyDictionary<string, Func<float>> Numbers => numbers;
        public static IReadOnlyDictionary<string, Func<string>> Texts => texts;

        public static void Number(string name, Func<float> read) => numbers[name] = read;
        public static void Text(string name, Func<string> read) => texts[name] = read;
        public static void Flag(string name, Func<bool> read) => texts[name] = () => read() ? "true" : "false";
        public static void Emit(string name, string detail = "") => Emitted?.Invoke(name, detail);

        // A component registers under its own prefix in OnEnable and forgets it in OnDisable.
        public static void Forget(string prefix)
        {
            foreach (string name in numbers.Keys.Where(n => n.StartsWith(prefix, StringComparison.Ordinal)).ToList())
                numbers.Remove(name);
            foreach (string name in texts.Keys.Where(n => n.StartsWith(prefix, StringComparison.Ordinal)).ToList())
                texts.Remove(name);
        }

        // Play mode can start without reloading the domain, which would keep last session's readings.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            numbers.Clear();
            texts.Clear();
            Emitted = null;
        }
    }
}
