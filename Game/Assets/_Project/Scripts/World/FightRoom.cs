using ThreadsOfVengeance.Core;
using ThreadsOfVengeance.Enemies;
using ThreadsOfVengeance.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ThreadsOfVengeance.World
{
    // One fight in one room. When Ren falls, time rewinds and it starts over, as the story has it.
    public sealed class FightRoom : MonoBehaviour
    {
        public enum State { Fighting, Won, Lost }

        [SerializeField] private PlayerController player;
        [SerializeField] private StreetEnforcer enforcer;
        [SerializeField, Min(0), Tooltip("Pause after Ren's death before time rewinds.")] private float respawnDelay = 0.45f;

        private float waited;

        public State Current { get; private set; }

        private void OnEnable() => Telemetry.Text("fight.state", () => Current.ToString());

        private void OnDisable() => Telemetry.Forget("fight.");

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.backspaceKey.wasPressedThisFrame)
            {
                Rewind();
                return;
            }

            Current = player.Dead ? State.Lost : enforcer.Dead ? State.Won : State.Fighting;
            waited = player.DeathFinished ? waited + Time.deltaTime : 0f;
            if (waited > respawnDelay) Rewind();
        }

        private void Rewind()
        {
            waited = 0f;
            enforcer.Restore();
            player.Respawn();
            Current = State.Fighting;
            Telemetry.Emit("fight.rewind");
        }
    }
}
