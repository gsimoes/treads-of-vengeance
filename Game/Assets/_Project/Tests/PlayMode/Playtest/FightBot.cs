using System;
using System.Collections.Generic;
using ThreadsOfVengeance.Core;
using UnityEngine;

namespace ThreadsOfVengeance.Playtest
{
    // Plays a whole fight through the keyboard, the way a person might. It sees the game a moment late,
    // presses keys at a human pace and misjudges things, so it finds what scripted presses cannot.
    internal sealed class FightBot
    {
        public static readonly string[] Styles = { "brawler", "careful", "mobile" };

        private const float ReactionTime = 0.2f, TapEvery = 0.16f;

        private struct Sight
        {
            public float Time, Gap, Health, Reserve;
            public string Enemy, Me, Prompt;
        }

        private readonly InputDriver input;
        private readonly string style;
        private readonly System.Random random;
        private readonly Queue<Sight> seen = new Queue<Sight>();
        private readonly HashSet<string> held = new HashSet<string>();
        private readonly Dictionary<string, float> taps = new Dictionary<string, float>();
        private Sight now;
        private bool wasReeling;
        private float time, nextTap, pressAt = -1f, retreatUntil, nextJump = 1f, diveAt = -1f;

        public FightBot(string style, int seed, InputDriver input)
        {
            this.style = style;
            this.input = input;
            random = new System.Random(seed);
        }

        public static bool Over => Telemetry.Texts["fight.state"]() != "Fighting";

        // Decides what to press for the coming frame.
        public void Step(float dt)
        {
            time += dt;
            Look();
            foreach (string key in new List<string>(taps.Keys))
                if (time >= taps[key]) { input.Release(key); taps.Remove(key); }

            string toward = now.Gap >= 0f ? "d" : "a", away = now.Gap >= 0f ? "a" : "d";
            float distance = Mathf.Abs(now.Gap);
            // He stops reeling without being let go of: something is coming.
            bool brokeOut = wasReeling && now.Enemy != "Stagger";
            wasReeling = now.Enemy == "Stagger";
            bool heavy = now.Enemy == "Windup" || now.Enemy == "Swing";

            if (style != "brawler") Block();
            bool heal = style != "brawler" && now.Health < 60f && now.Reserve >= 25f && !heavy;
            if (heal && distance < 1.6f && now.Me != "Heal") retreatUntil = time + 0.3f;
            if (style == "careful" && (now.Enemy == "Jab1" || brokeOut) && time > retreatUntil) retreatUntil = time + 0.7f;

            if (time < retreatUntil) { Hold(away); return; }
            if (heal && (distance >= 1.4f || now.Me == "Heal")) { Hold("c"); return; }
            if (style == "careful" && heavy && now.Prompt != "none") { Hold(null); return; }

            if (style == "mobile" && time >= nextJump && distance < 1.8f)
            {
                nextJump = time + 1.6f + (float)random.NextDouble();
                Tap("w", 0.25f);
                nextTap = time + 0.22f;
                diveAt = random.NextDouble() < 0.5 ? time + 0.35f : -1f;
            }
            if (diveAt > 0f && time >= diveAt)
            {
                diveAt = -1f;
                if (now.Me == "Rise" || now.Me == "Fall")
                {
                    Tap("s", 0.15f);
                    Tap("j", 0.05f);
                    nextTap = time + 0.3f;
                }
            }
            Hold(distance > 0.7f ? toward : null);
            if (distance > 1.15f || time < nextTap) return;
            nextTap = time + TapEvery * (0.8f + 0.5f * (float)random.NextDouble());
            Tap("j", 0.05f);
        }

        // Let go of everything, so the next step starts with clean hands.
        public void Stop()
        {
            Hold(null);
            foreach (string key in taps.Keys) input.Release(key);
            taps.Clear();
        }

        private void Look()
        {
            float At(string name) => Telemetry.Numbers[name]();
            string Say(string name) => Telemetry.Texts[name]();
            seen.Enqueue(new Sight
            {
                Time = time, Gap = At("enforcer.1.x") - At("ren.x"), Health = At("ren.hp"), Reserve = At("ren.reserve"),
                Enemy = Say("enforcer.1.move"), Me = Say("ren.move"), Prompt = Say("ren.prompt")
            });
            while (seen.Count > 0 && seen.Peek().Time <= time - ReactionTime) now = seen.Dequeue();
        }

        // The closing frame can be anticipated, so this press is quicker than a reaction, but not always right.
        private void Block()
        {
            bool open = Telemetry.Texts["ren.blockwindow"]() == "true";
            if (open && pressAt < 0f) pressAt = time + 0.02f + 0.22f * (float)random.NextDouble();
            if (pressAt >= 0f && time >= pressAt)
            {
                string key = Telemetry.Texts["ren.prompt"]();
                if (InputDriver.Knows(key)) Tap(key, 0.06f);
                pressAt = float.MaxValue;
            }
            if (Telemetry.Texts["ren.prompt"]() == "none") pressAt = -1f;
        }

        private void Hold(string key)
        {
            foreach (string other in new List<string>(held))
                if (other != key) { input.Release(other); held.Remove(other); }
            if (key != null && held.Add(key)) input.Press(key);
        }

        private void Tap(string key, float seconds)
        {
            if (taps.ContainsKey(key)) return;
            input.Press(key);
            taps[key] = time + seconds;
        }
    }
}
