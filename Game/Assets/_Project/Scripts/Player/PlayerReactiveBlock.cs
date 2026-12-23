using ThreadsOfVengeance.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ThreadsOfVengeance.Player
{
    // The timed block: a heavy attack asks for a random key, and pressing it just before impact stops the hit.
    // One press per warning. The wrong key, or the right one too soon, uses it up.
    [RequireComponent(typeof(PlayerInput))]
    public sealed class PlayerReactiveBlock : MonoBehaviour
    {
        public enum State { None, Waiting, Guarding, Missed }

        [SerializeField] private PlayerConfig config;

        private PlayerInput input;
        private object source;

        public State Current { get; private set; }
        public Key Prompt { get; private set; }
        // Seconds until the hit arrives, and how long the whole warning is.
        public float Remaining { get; private set; }
        public float Warning { get; private set; }
        public bool InWindow => Current == State.Waiting && Remaining <= config.blockWindow;

        private void Awake() => input = GetComponent<PlayerInput>();

        private void OnEnable()
        {
            Telemetry.Text("ren.block", () => Current.ToString());
            Telemetry.Text("ren.prompt", () => Current == State.None ? "none" : Prompt.ToString().ToLowerInvariant());
            Telemetry.Flag("ren.blockwindow", () => InWindow);
        }

        public void Warn(object attacker, float secondsToImpact)
        {
            source = attacker;
            Remaining = Warning = secondsToImpact;
            Prompt = config.blockKeys[GameRandom.Below(config.blockKeys.Length)];
            Current = State.Waiting;
        }

        // The attack landed, missed or was interrupted: its warning is over.
        public void Clear(object attacker)
        {
            if (source != attacker) return;
            source = null;
            Current = State.None;
        }

        public bool Stops(Hit hit) => hit.Attack.blockable && Current == State.Guarding && source == hit.Source;

        // Returns true on the frame Ren tries to block. Current says whether it was right.
        public bool Tick(float dt, bool canAct)
        {
            Remaining -= dt;
            if (Current != State.Waiting || !canAct) return false;
            foreach (Key key in config.blockKeys)
            {
                if (!input.Pressed(key)) continue;
                Current = key == Prompt && InWindow ? State.Guarding : State.Missed;
                return true;
            }
            return false;
        }
    }
}
