using System;
using ThreadsOfVengeance.Core;
using UnityEngine;

namespace ThreadsOfVengeance.Player
{
    // Decides which move Ren is in. The components beside it carry the moves out.
    [DefaultExecutionOrder(-20)]
    [RequireComponent(typeof(SpriteAnimator), typeof(CharacterMotor), typeof(PlayerInput))]
    [RequireComponent(typeof(PlayerMovement), typeof(PlayerCombat), typeof(PlayerReactiveBlock))]
    [RequireComponent(typeof(PlayerHealth))]
    public sealed class PlayerController : MonoBehaviour, IHittable
    {
        // The names match RenPreview's, so scenarios read the same on both.
        public enum Move { Idle, Run, Rise, Fall, Land, Jab, Cross, Kick, Counter, AirAttack, AirHeel, Dive, Block, Parry, Stagger, Death, TeleportIn, Heal }

        private SpriteAnimator animator;
        private CharacterMotor motor;
        private PlayerInput input;
        private PlayerMovement movement;
        private PlayerCombat combat;
        private PlayerReactiveBlock block;
        private PlayerHealth health;
        private HitZone reaction;
        private Vector2 start;
        private bool airHitDone;
        private int airAttacks;
        private float attackBuffered, locked, stuck;

        public Move Current { get; private set; }
        public PlayerReactiveBlock Block => block;
        public PlayerHealth Health => health;
        public PlayerCombat Combat => combat;
        public Vector2 Feet => motor.Feet;
        public bool Dead => Current == Move.Death;
        public bool DeathFinished => Dead && animator.Finished;

        private bool Locomotion => Current == Move.Idle || Current == Move.Run;
        private bool Attacking => Current == Move.Jab || Current == Move.Cross || Current == Move.Kick || Current == Move.Counter;
        // Past the point where the move has done its work, so the next one may cut in.
        private bool Flowing => Attacking ? animator.Frame >= combat.Current.flowFrame : Current == Move.Stagger && locked <= 0f;
        private bool AirAttacking => Current == Move.AirAttack || Current == Move.AirHeel || Current == Move.Dive;
        private bool InAir => Current == Move.Rise || Current == Move.Fall || AirAttacking;

        private void Awake()
        {
            animator = GetComponent<SpriteAnimator>();
            motor = GetComponent<CharacterMotor>();
            input = GetComponent<PlayerInput>();
            movement = GetComponent<PlayerMovement>();
            combat = GetComponent<PlayerCombat>();
            block = GetComponent<PlayerReactiveBlock>();
            health = GetComponent<PlayerHealth>();
        }

        private void Start()
        {
            start = transform.position;
            Play(Move.Idle);
        }

        private void OnEnable()
        {
            Telemetry.Text("ren.move", () => Current.ToString());
            Telemetry.Number("ren.frame", () => animator.Frame);
            Telemetry.Number("ren.x", () => motor.Feet.x);
            Telemetry.Number("ren.height", () => motor.Feet.y - start.y);
            Telemetry.Number("ren.facing", () => animator.Facing);
            Telemetry.Flag("ren.grounded", () => motor.Grounded);
            Telemetry.Flag("ren.free", () => Locomotion || InAir || Flowing || Current == Move.Land || Current == Move.Heal);
            Telemetry.Text("ren.reaction", () => Current == Move.Stagger ? reaction.ToString() : "none");
        }

        // Every player component reports under this name, and they are switched off together.
        private void OnDisable() => Telemetry.Forget("ren.");

        // Back to the start of the fight, whole again.
        public void Respawn()
        {
            health.Restore();
            combat.ForgetCounter();
            movement.Stop();
            motor.PlaceAt(start);
            animator.Face(1f);
            Play(Move.TeleportIn);
        }

        public HitResult Take(Hit hit)
        {
            if (Dead || Current == Move.TeleportIn) return HitResult.Ignored;
            if (block.Stops(hit))
            {
                combat.ReadyCounter();
                motor.Push(hit.Direction * combat.Config.blockPush);
                animator.Face(-hit.Direction);
                Telemetry.Emit("ren.blocked");
                Play(Move.Parry);
                return HitResult.Blocked;
            }
            if (health.Protected) return HitResult.Ignored;

            health.Hurt(hit.Damage);
            motor.Push(hit.Direction * hit.Attack.knockback);
            animator.Face(-hit.Direction);
            animator.Tint();
            reaction = hit.Attack.zone;
            locked = combat.Config.hurtLock;
            Telemetry.Emit("ren.hurt", hit.Damage.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture));
            if (health.Main.Dead) Telemetry.Emit("ren.died");
            Play(health.Main.Dead ? Move.Death : Move.Stagger);
            return HitResult.Landed;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            animator.Tick(dt);
            health.Tick(dt);
            locked -= dt;
            attackBuffered = input.AttackPressed ? combat.Config.attackBuffer : attackBuffered - dt;

            bool canBlock = Current != Move.Stagger && Current != Move.TeleportIn && !Dead;
            // He throws his guard up even when the press was wrong. It only holds when it was right.
            if (block.Tick(dt, canBlock) && !movement.Airborne) Play(Move.Block);
            else Continue(dt);

            movement.CanRun = Current == Move.Run || (InAir && Current != Move.Dive);
            movement.CanJump = Locomotion || Current == Move.Land || Current == Move.Fall || Flowing;
            movement.Carry = Attacking
                ? combat.Carry(animator.Frame, animator.Elapsed, animator.FrameSeconds, animator.Facing, input.Direction)
                : Current == Move.Dive && !combat.Landed && animator.Frame >= combat.Config.dive.firstFrame ? animator.Facing * combat.Config.diveSpeed.x : 0f;
        }

        private void Continue(float dt)
        {
            if (movement.TakeJumpStarted() && !Dead)
            {
                airAttacks = 0;
                Play(Move.Rise);
                return;
            }

            switch (Current)
            {
                case Move.Idle:
                case Move.Run:
                    Ground();
                    break;
                case Move.Rise:
                case Move.Fall:
                case Move.AirAttack:
                case Move.AirHeel:
                case Move.Dive:
                    Air();
                    break;
                case Move.Jab:
                case Move.Cross:
                case Move.Kick:
                case Move.Counter:
                    combat.Tick(animator.Frame, animator.Facing);
                    if (Flowing) FlowOn();
                    break;
                case Move.Heal:
                    health.Channel(dt);
                    if (!input.HealHeld || !health.CanHeal) Settle();
                    break;
                case Move.Block:
                    // The guard stays up until the hit arrives. After a wrong press anything else takes over.
                    if (block.Current != PlayerReactiveBlock.State.Guarding && (animator.Finished || WantsAttack || input.Direction != 0)) Ground();
                    break;
                case Move.Parry:
                    if (WantsAttack && animator.Frame >= combat.Config.counterFrame) Hit(Move.Counter);
                    else if (animator.Finished) Settle();
                    break;
                case Move.Death:
                    break;
                case Move.Land:
                    // Landing never holds him: any input takes over from it.
                    if (WantsAttack || input.Direction != 0 || animator.Finished) Ground();
                    break;
                case Move.Stagger:
                    if (Flowing && !movement.Airborne && WantsAttack) Hit(Move.Jab);
                    else if (animator.Finished || (Flowing && input.Direction != 0)) Settle();
                    break;
                default:
                    if (animator.Finished) Settle();
                    break;
            }
        }

        private void Ground()
        {
            if (movement.Airborne)
            {
                airAttacks = 0;
                Play(Move.Fall);
                return;
            }
            animator.Face(input.Direction);
            if (WantsAttack) Hit(combat.CounterReady ? Move.Counter : Move.Jab);
            else if (input.HealHeld && health.CanHeal)
            {
                health.BeginHeal();
                Play(Move.Heal);
            }
            else Settle();
        }

        private void Air()
        {
            if (motor.Grounded)
            {
                Play(Move.Land);
                return;
            }
            if (AirAttacking && AirHit()) return;
            if (!AirAttacking) animator.Face(input.Direction);

            bool ready = !AirAttacking || (Current == Move.AirAttack && animator.Frame >= combat.Current.flowFrame);
            if (attackBuffered > 0f && ready && (input.DownHeld || airAttacks < 2))
            {
                animator.Face(input.Direction);
                if (input.DownHeld) Hit(Move.Dive);
                else Hit(airAttacks++ == 0 ? Move.AirAttack : Move.AirHeel);
                airHitDone = false;
                if (Current == Move.AirAttack) motor.SetRise(Mathf.Min(motor.Rising, combat.Config.airKickRise));
                if (Current == Move.AirHeel) motor.SetRise(Mathf.Max(motor.Rising, combat.Config.heelLift));
            }
            else if (Current != Move.Fall && Current != Move.Dive && animator.Finished) Play(Move.Fall);
        }

        // Plays out the attack he is in. True when it ended in something else.
        private bool AirHit()
        {
            PlayerConfig config = combat.Config;
            combat.Tick(animator.Frame, animator.Facing);
            bool justHit = combat.Landed && !airHitDone;
            airHitDone = combat.Landed;

            if (Current == Move.Dive)
            {
                if (justHit) stuck = config.diveStick;
                if (combat.Landed && (stuck -= Time.deltaTime) > 0f)
                {
                    motor.SetRise(0f);
                    return false;
                }
                if (combat.Landed)
                {
                    // Off his target and up again, with every air attack back.
                    movement.Bounce(config.diveBounce);
                    airAttacks = 0;
                    Telemetry.Emit("ren.bounce");
                    Play(Move.Rise);
                    return true;
                }
                bool diving = animator.Frame >= config.dive.firstFrame;
                motor.SetRise(diving ? -config.diveSpeed.y : 0f);
            }
            else if (Current == Move.AirHeel)
            {
                if (animator.Frame >= config.airHeel.firstFrame && animator.Frame <= config.airHeel.lastFrame)
                    motor.SetRise(-config.heelDrop);
            }
            else if (justHit) motor.SetRise(Mathf.Max(motor.Rising, config.airHitLift));
            return false;
        }

        private bool WantsAttack => attackBuffered > 0f || input.AttackHeld;

        // Jab, cross, kick and round again, each cutting into the end of the last. Running cuts in too.
        private void FlowOn()
        {
            // A jump press beats a queued punch, or mashing attack would swallow it.
            if (movement.WantsJump) return;
            if (WantsAttack)
            {
                animator.Face(input.Direction);
                Hit(Current == Move.Jab ? Move.Cross : Current == Move.Cross ? Move.Kick : Move.Jab, true);
            }
            else if (input.Direction != 0 || animator.Finished) Settle();
        }

        private void Hit(Move move, bool following = false)
        {
            attackBuffered = 0f;
            combat.Begin(move);
            Play(move, following ? combat.Current.entryFrame : 0);
        }

        private void Settle()
        {
            Move next = movement.Airborne ? Move.Fall : input.Direction == 0 ? Move.Idle : Move.Run;
            if (Current != next) Play(next);
        }

        private void Play(Move move, int fromFrame = 0)
        {
            Current = move;
            animator.Play(move switch
            {
                Move.Idle => "idle", Move.Run => "run", Move.Rise => "jump_rise", Move.Fall => "jump_fall",
                Move.Land => "land", Move.Jab => "punch_1", Move.Cross => "punch_2", Move.Kick => "kick_3",
                Move.AirAttack => "air_attack", Move.AirHeel => "air_heel",
                Move.Dive => "dive_kick", Move.Counter => "counter", Move.Block => "block_guard", Move.Parry => "block_parry", Move.Stagger => Reaction(reaction),
                Move.Death => "death", Move.TeleportIn => "teleport_in", Move.Heal => "heal_channel",
                _ => throw new ArgumentOutOfRangeException(nameof(move))
            }, fromFrame);
        }

        // Both fighters name these clips alike.
        public static string Reaction(HitZone zone) => zone switch
        {
            HitZone.Head => "hit_head", HitZone.Stomach => "hit_stomach", _ => "hit_stagger"
        };
    }
}
