using ThreadsOfVengeance.Core;
using UnityEngine;

namespace ThreadsOfVengeance.Enemies
{
    // The Street Enforcer's numbers. Design/Concepts/enemy-courage-enforcers.md leaves them to greybox playtesting.
    [CreateAssetMenu(menuName = "Threads of Vengeance/Street Enforcer Config")]
    public sealed class StreetEnforcerConfig : ScriptableObject
    {
        public enum Choice { Jabs, Heavy }

        [Min(1)] public float maxHealth = 160f;
        [Min(0), Tooltip("Matches the planted feet of the walk animation.")] public float walkSpeed = 1.1f;
        [Min(0), Tooltip("Distance at which he notices Ren.")] public float sight = 5f;
        [Min(0), Tooltip("Distance at which he stops walking and attacks.")] public float attackDistance = 0.8f;
        [Min(0), Tooltip("He waits instead of attacking when Ren is this far above or below.")] public float heightReach = 1f;
        [Min(0), Tooltip("Pause between attacks.")] public float rest = 0.45f;
        [Min(0), Tooltip("Closer than this between attacks, he backs off to make room.")] public float crowded = 0.6f;
        [Min(0), Tooltip("Once walking he goes this much further than he has to, so he does not start and stop.")] public float settle = 0.12f;
        [Min(0), Tooltip("Distance his attacks try to land from.")] public float fightDistance = 0.65f;
        [Min(0), Tooltip("How far ahead an attack looks for Ren to step towards.")] public float lungeNotice = 1.4f;
        [Tooltip("The attacks in order, repeated.")] public Choice[] pattern = { Choice.Jabs, Choice.Heavy, Choice.Jabs, Choice.Jabs, Choice.Heavy };

        [Header("Two-hit jab")]
        public Attack jab1 = new Attack { damage = 7f, firstFrame = 8, lastFrame = 9, flowFrame = 11, reach = 0.8f, zone = HitZone.Head, lunge = 1.6f, knockback = 1.4f };
        public Attack jab2 = new Attack { damage = 9f, firstFrame = 5, lastFrame = 6, flowFrame = 11, reach = 0.95f, zone = HitZone.Stomach, lunge = 2f, knockback = 2.4f };

        [Header("Heavy swing")]
        public Attack heavy = new Attack { damage = 25f, firstFrame = 4, lastFrame = 5, flowFrame = 13, zone = HitZone.Body, lunge = 1.2f, reach = 1f, heights = new Vector2(0f, 1.5f), knockback = 4f, blockable = true };
        [Min(0), Tooltip("Wind-up frame where the warning flash starts.")] public int warningFrame = 8;
        [Min(0), Tooltip("Extra seconds the raised baton is held, to lengthen the warning.")] public float warningHold = 0.35f;

        [Header("When hit")]
        [Min(0), Tooltip("Seconds he can be kept staggering before he fights through the hits.")] public float mostHeld = 0.8f;
        [Min(0), Tooltip("Seconds he fights through hits for, once he does.")] public float steadyTime = 1.2f;
        [Min(0), Tooltip("Speed he shoves himself clear at as he starts fighting through.")] public float breakSpeed = 2.6f;
        [Min(0), Tooltip("Seconds between shoving clear and swinging back, so it can be seen coming.")] public float breakPause = 0.3f;
        [Min(0), Tooltip("Seconds he is left open after a blocked heavy swing.")] public float blockedStun = 1.1f;
    }
}
