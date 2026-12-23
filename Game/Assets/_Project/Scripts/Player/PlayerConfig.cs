using ThreadsOfVengeance.Core;
using UnityEngine;

namespace ThreadsOfVengeance.Player
{
    // Every number that shapes how Ren moves and fights. Design/Feel/ren.md says where they come from.
    [CreateAssetMenu(menuName = "Threads of Vengeance/Player Config")]
    public sealed class PlayerConfig : ScriptableObject
    {
        [Header("Run and jump")]
        [Min(0)] public float runSpeed = 2.5f;
        [Min(1), Tooltip("Units per second gained each second.")] public float runAcceleration = 45f;
        [Min(1), Tooltip("Units per second lost each second after letting go. Lower slides further.")] public float runBraking = 22f;
        [Min(0.1f), Tooltip("Peak of a jump with the key held.")] public float jumpHeight = 1.9f;
        [Min(0.1f), Tooltip("Seconds from leaving the floor to landing back on it, key held.")] public float jumpDuration = 0.88f;
        [Range(0, 1), Tooltip("Share of the upward speed kept when the jump key is let go early.")] public float jumpCut = 0.5f;
        [Min(0), Tooltip("Seconds after leaving a ledge in which a jump still works.")] public float coyoteTime = 0.1f;
        [Min(0), Tooltip("Seconds before landing in which a jump press is remembered.")] public float jumpBuffer = 0.12f;
        [Min(1)] public float maxFallSpeed = 12f;

        [Header("Attacks")]
        public Attack jab = new Attack { damage = 5f, zone = HitZone.Stomach, flowFrame = 6, entryFrame = 1, knockback = 1.4f };
        public Attack cross = new Attack { damage = 6f, zone = HitZone.Head, flowFrame = 6, entryFrame = 1, knockback = 1.8f };
        public Attack kick = new Attack { damage = 10f, firstFrame = 5, lastFrame = 7, flowFrame = 8, entryFrame = 1, zone = HitZone.Body, knockback = 3.6f };
        public Attack airAttack = new Attack { damage = 8f, firstFrame = 4, lastFrame = 6, zone = HitZone.Head, lunge = 0f, heights = new Vector2(-0.1f, 1.2f), knockback = 2f };

        [Range(0, 1), Tooltip("Share of run speed kept when attacking on the move.")] public float attackDrift = 0.45f;
        [Min(0), Tooltip("How far ahead an attack looks for someone to step towards.")] public float lungeNotice = 1.6f;
        [Min(0), Tooltip("Distance an attack tries to land from.")] public float fightDistance = 0.62f;
        [Min(0), Tooltip("Seconds before a move can be cut short in which an attack press is remembered.")] public float attackBuffer = 0.25f;

        [Header("Timed block")]
        [Tooltip("The prompt asks for one of these, picked at random.")] public UnityEngine.InputSystem.Key[] blockKeys =
        {
            UnityEngine.InputSystem.Key.Q, UnityEngine.InputSystem.Key.E,
            UnityEngine.InputSystem.Key.R, UnityEngine.InputSystem.Key.F
        };
        [Min(0.02f), Tooltip("Seconds before impact in which the press counts.")] public float blockWindow = 0.25f;
        [Min(1), Tooltip("Damage of the counter-kick after a block, compared with a normal kick.")] public float counterMultiplier = 2.5f;

        [Header("Health")]
        [Min(1)] public float maxHealth = 100f;
        [Min(1)] public float maxReserve = 100f;
        [Min(0), Tooltip("Reserve gained per point of damage dealt.")] public float reservePerDamage = 1f;
        [Min(1), Tooltip("Reserve spent by one pulse of healing.")] public float healCost = 25f;
        [Min(1)] public float healAmount = 20f;
        [Min(0.1f), Tooltip("Seconds of holding still per pulse of healing.")] public float healInterval = 0.5f;
        [Min(0), Tooltip("Seconds after a hit until Ren answers the controls again.")] public float hurtLock = 0.22f;
        [Min(0), Tooltip("Seconds after a hit in which nothing else can hurt Ren.")] public float hurtProtection = 0.3f;
    }
}
