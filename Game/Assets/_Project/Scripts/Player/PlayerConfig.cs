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
        [Tooltip("The spinning kick after a block. The counter multiplier applies on top.")]
        public Attack counter = new Attack { damage = 10f, firstFrame = 4, lastFrame = 6, flowFrame = 9, zone = HitZone.Body, reach = 1.05f, lunge = 3f, knockback = 6f };

        [Range(0, 1), Tooltip("Share of run speed kept when attacking on the move.")] public float attackDrift = 0.45f;
        [Min(0), Tooltip("How far ahead an attack looks for someone to step towards.")] public float lungeNotice = 1.6f;
        [Min(0), Tooltip("Distance an attack tries to land from.")] public float fightDistance = 0.62f;
        [Min(0), Tooltip("Seconds before a move can be cut short in which an attack press is remembered.")] public float attackBuffer = 0.25f;

        [Header("Jump attacks")]
        [Tooltip("First press in the air: a kick angled down.")]
        public Attack airAttack = new Attack { damage = 8f, firstFrame = 4, lastFrame = 6, flowFrame = 6, zone = HitZone.Head, lunge = 0f, reach = 0.9f, heights = new Vector2(0.12f, 1.1f), knockback = 1.2f };
        [Tooltip("Second press in the air: a somersault into a dropping heel.")]
        public Attack airHeel = new Attack { damage = 12f, firstFrame = 5, lastFrame = 9, flowFrame = 10, zone = HitZone.Body, lunge = 0f, reach = 0.95f, heights = new Vector2(0.05f, 1.3f), knockback = 4f };
        [Tooltip("Down and attack in the air: a dive, heel first.")]
        public Attack dive = new Attack { damage = 9f, firstFrame = 2, lastFrame = 99, zone = HitZone.Head, lunge = 0f, reach = 0.6f, heights = new Vector2(-0.05f, 0.7f), knockback = 1.5f };
        [Min(0), Tooltip("Fastest he can still be rising as an air kick starts, so it does not sail over its target.")] public float airKickRise = 2f;
        [Min(0), Tooltip("Upward speed a landed air hit gives, so he hangs there for the next one.")] public float airHitLift = 1.5f;
        [Min(0), Tooltip("Slowest rise as the somersault starts, so there is room for it.")] public float heelLift = 1.2f;
        [Min(0), Tooltip("Fall speed the heel comes down with.")] public float heelDrop = 8f;
        [Tooltip("Speed of the dive, ahead and down.")] public Vector2 diveSpeed = new Vector2(4.2f, 7f);
        [Min(0), Tooltip("Upward speed of the bounce off whoever the dive hits.")] public float diveBounce = 4.8f;
        [Min(0), Tooltip("Seconds the dive sticks to whoever it hits before the bounce.")] public float diveStick = 0.09f;

        [Header("Timed block")]
        [Tooltip("The prompt asks for one of these, picked at random.")] public UnityEngine.InputSystem.Key[] blockKeys =
        {
            UnityEngine.InputSystem.Key.Q, UnityEngine.InputSystem.Key.E,
            UnityEngine.InputSystem.Key.R, UnityEngine.InputSystem.Key.F
        };
        [Min(0.02f), Tooltip("Seconds before impact in which the press counts.")] public float blockWindow = 0.25f;
        [Min(0), Tooltip("Speed a stopped hit pushes Ren back at.")] public float blockPush = 1.6f;
        [Min(0), Tooltip("Parry frame from which the counter can start.")] public int counterFrame = 3;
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
