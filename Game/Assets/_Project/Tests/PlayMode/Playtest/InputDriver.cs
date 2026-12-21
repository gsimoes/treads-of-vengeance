using System;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace ThreadsOfVengeance.Playtest
{
    // The scenario's hands: a keyboard and mouse that exist only for the run.
    // The real devices are set aside, so nobody touching the machine can disturb a playthrough.
    internal sealed class InputDriver : IDisposable
    {
        public const string Help =
            "Use an Input System key name (a, w, space, backspace, leftArrow, digit1) or lmb, rmb, mmb.";

        private static readonly string[] MouseButtons = { "lmb", "rmb", "mmb" };

        // Used only to isolate the input system and step it with the game; it sends nothing itself.
        // Its Press and Set build each event from the device's current state, so two keys sent in
        // one frame undo each other. Sending the whole state we hold avoids that.
        private readonly InputTestFixture fixture = new InputTestFixture();
        private Keyboard keyboard;
        private Mouse mouse;
        private KeyboardState keys;
        private MouseState pointer;
        private bool started;

        public static bool Knows(string name) =>
            MouseButtons.Contains(name.ToLowerInvariant()) || TryKey(name, out _);

        public void Begin()
        {
            fixture.Setup();
            started = true;
            keyboard = InputSystem.AddDevice<Keyboard>();
            mouse = InputSystem.AddDevice<Mouse>();
        }

        public void Press(string name) => Set(name, true);

        public void Release(string name) => Set(name, false);

        public void Aim(Vector2 screenPoint)
        {
            pointer.position = screenPoint;
            InputSystem.QueueStateEvent(mouse, pointer);
        }

        // Removes the run's devices, held keys included, and brings the real ones back.
        public void Dispose()
        {
            if (!started) return;
            started = false;
            fixture.TearDown();
        }

        private void Set(string name, bool down)
        {
            int button = Array.IndexOf(MouseButtons, name.ToLowerInvariant());
            if (button >= 0)
            {
                pointer = pointer.WithButton((MouseButton)button, down);
                InputSystem.QueueStateEvent(mouse, pointer);
            }
            else if (TryKey(name, out Key key))
            {
                keys.Set(key, down);
                InputSystem.QueueStateEvent(keyboard, keys);
            }
            else throw new ArgumentException($"'{name}' is not a key or mouse button. {Help}");
        }

        // Enum.TryParse would also accept "1" as the key numbered 1, which is not the 1 key.
        private static bool TryKey(string name, out Key key)
        {
            key = Key.None;
            return name.Length > 0 && !char.IsDigit(name[0]) && !name.Contains(",")
                && Enum.TryParse(name, true, out key) && key != Key.None && Enum.IsDefined(typeof(Key), key);
        }
    }
}
