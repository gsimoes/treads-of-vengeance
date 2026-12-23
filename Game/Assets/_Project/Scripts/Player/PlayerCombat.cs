using ThreadsOfVengeance.Core;
using UnityEngine;

namespace ThreadsOfVengeance.Player
{
    // Ren's hits: which attack is out, what follows it, and the boost a block gives the next one.
    [RequireComponent(typeof(CharacterMotor), typeof(PlayerHealth))]
    public sealed class PlayerCombat : MonoBehaviour
    {
        [SerializeField] private PlayerConfig config;
        [SerializeField] private LayerMask targets;

        private readonly Swing swing = new Swing();
        private CharacterMotor motor;
        private PlayerHealth health;
        private Attack attack;
        private float damage;

        public PlayerConfig Config => config;
        public Attack Current => attack;
        public bool CounterReady { get; private set; }

        private void Awake()
        {
            motor = GetComponent<CharacterMotor>();
            health = GetComponent<PlayerHealth>();
        }

        private void OnEnable() => Telemetry.Flag("ren.counter", () => CounterReady);

        public void ReadyCounter() => CounterReady = true;

        public void ForgetCounter() => CounterReady = false;

        // The first attack after a block gets the boost, whether or not it lands.
        public void Begin(PlayerController.Move move)
        {
            attack = move switch
            {
                PlayerController.Move.Jab => config.jab,
                PlayerController.Move.Cross => config.cross,
                PlayerController.Move.Kick => config.kick,
                PlayerController.Move.AirAttack => config.airAttack,
                _ => throw new System.ArgumentOutOfRangeException(nameof(move))
            };
            damage = attack.damage * (CounterReady ? config.counterMultiplier : 1f);
            CounterReady = false;
            swing.Begin();
        }

        // How fast the attack carries Ren: towards a target in front, or on with the run he came in with.
        public float Carry(int frame, float elapsed, float frameSeconds, int facing, int direction)
        {
            float left = (attack.firstFrame + 1) * frameSeconds - elapsed;
            float step = Lunge.Speed(attack, left, motor.Feet, facing, targets, config.fightDistance, config.lungeNotice);
            if (step != 0f) return facing * step;
            bool someoneThere = Lunge.Near(motor.Feet, facing, targets, config.fightDistance);
            // He can press on or give ground as he swings, but not walk through whoever he is hitting.
            return direction == facing && someoneThere ? 0f : direction * config.runSpeed * config.attackDrift;
        }

        public void Tick(int frame, int facing) =>
            swing.Check(attack, frame, damage, motor.Feet, facing, targets, this, _ =>
            {
                health.GainReserve(damage);
                Telemetry.Emit("ren.hit", damage.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture));
            });
    }
}
