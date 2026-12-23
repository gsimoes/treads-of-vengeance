using ThreadsOfVengeance.Core;
using UnityEngine;

namespace ThreadsOfVengeance.Player
{
    // Ren's two bars: health, and the reserve that landing hits fills and healing spends.
    [RequireComponent(typeof(Health))]
    public sealed class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private PlayerConfig config;

        private Health health;
        private float protection, channel;

        public Health Main => health;
        public float Reserve { get; private set; }
        public float ReserveFraction => Reserve / config.maxReserve;
        public bool Protected => protection > 0f;
        public bool CanHeal => !health.Dead && health.Current < health.Max && Reserve >= config.healCost;

        private void Awake()
        {
            health = GetComponent<Health>();
            Restore();
        }

        private void OnEnable()
        {
            Telemetry.Number("ren.hp", () => health.Current);
            Telemetry.Number("ren.reserve", () => Reserve);
        }

        public void Restore()
        {
            health.Fill(config.maxHealth);
            Reserve = protection = channel = 0f;
        }

        public void Tick(float dt) => protection -= dt;

        public void Hurt(float damage)
        {
            health.Damage(damage);
            protection = config.hurtProtection;
        }

        public void GainReserve(float damageDealt) =>
            Reserve = Mathf.Min(config.maxReserve, Reserve + damageDealt * config.reservePerDamage);

        public void BeginHeal() => channel = 0f;

        // Each full interval of holding still turns some reserve into health.
        public void Channel(float dt)
        {
            channel += dt;
            if (channel < config.healInterval || !CanHeal) return;
            channel -= config.healInterval;
            Reserve -= config.healCost;
            health.Heal(config.healAmount);
            Telemetry.Emit("ren.heal");
        }
    }
}
