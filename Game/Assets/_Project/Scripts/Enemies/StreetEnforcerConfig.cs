using ThreadsOfVengeance.Core;
using UnityEngine;

namespace ThreadsOfVengeance.Enemies
{
    // The Street Enforcer's numbers. Design/Concepts/enemy-courage-enforcers.md leaves them to greybox playtesting.
    [CreateAssetMenu(menuName = "Threads of Vengeance/Street Enforcer Config")]
    public sealed class StreetEnforcerConfig : ScriptableObject
    {
        public enum Choice { Jabs, Heavy }

        [Min(1)] public float maxHealth = 90f;
        [Min(0), Tooltip("Matches the planted feet of the walk animation.")] public float walkSpeed = 1.1f;
        [Min(0), Tooltip("Distance at which he notices Ren.")] public float sight = 5f;
        [Min(0), Tooltip("Distance at which he stops walking and attacks.")] public float attackDistance = 0.8f;
        [Min(0), Tooltip("He waits instead of attacking when Ren is this far above or below.")] public float heightReach = 1f;
        [Min(0), Tooltip("Pause between attacks.")] public float rest = 0.7f;
        [Tooltip("The attacks in order, repeated.")] public Choice[] pattern = { Choice.Jabs, Choice.Heavy, Choice.Jabs, Choice.Jabs, Choice.Heavy };

        [Header("Two-hit jab")]
        public Attack jab1 = new Attack { damage = 7f, firstFrame = 8, lastFrame = 9, reach = 0.75f, knockback = 0.8f };
        public Attack jab2 = new Attack { damage = 9f, firstFrame = 5, lastFrame = 6, reach = 0.95f, knockback = 2f };
        [Min(0), Tooltip("Speed he steps forward at until each jab lands.")] public float jabAdvance = 0.3f;

        [Header("Heavy swing")]
        public Attack heavy = new Attack { damage = 25f, firstFrame = 4, lastFrame = 5, reach = 1f, heights = new Vector2(0f, 1.5f), knockback = 4f, blockable = true };
        [Min(0), Tooltip("Wind-up frame where the warning flash starts.")] public int warningFrame = 8;
        [Min(0), Tooltip("Extra seconds the raised baton is held, to lengthen the warning.")] public float warningHold = 0.35f;

        [Header("When hit")]
        [Min(0), Tooltip("Seconds he shrugs off hits after a stagger, so he cannot be held in one forever.")] public float steadyTime = 1f;
        [Min(0), Tooltip("Seconds he is left open after a blocked heavy swing.")] public float blockedStun = 1.1f;
    }
}
