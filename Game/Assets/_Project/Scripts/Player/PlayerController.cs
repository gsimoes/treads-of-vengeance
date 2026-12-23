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
        public enum Move { Idle, Run, Rise, Fall, Land, Jab, Cross, Kick, AirAttack, Block, Stagger, Death, TeleportIn, Heal }

        private SpriteAnimator animator;
        private CharacterMotor motor;
        private PlayerInput input;
        private PlayerMovement movement;
        private PlayerCombat combat;
        private PlayerReactiveBlock block;
        private PlayerHealth health;
        private HitZone reaction;
        private Vector2 start;
        private bool usedAirAttack;
        private float attackBuffered, locked;

        public Move Current { get; private set; }
        public PlayerReactiveBlock Block => block;
        public PlayerHealth Health => health;
        public PlayerCombat Combat => combat;
        public Vector2 Feet => motor.Feet;
        public bool Dead => Current == Move.Death;
        public bool DeathFinished => Dead && animator.Finished;

        private bool Locomotion => Current == Move.Idle || Current == Move.Run;
        private bool Attacking => Current == Move.Jab || Current == Move.Cross || Current == Move.Kick;
        // Past the point where the move has done its work, so the next one may cut in.
        private bool Flowing => Attacking ? animator.Frame >= combat.Current.flowFrame : Current == Move.Stagger && locked <= 0f;
        private bool InAir => Current == Move.Rise || Current == Move.Fall || Current == Move.AirAttack;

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
                Telemetry.Emit("ren.blocked");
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
            if (block.Tick(dt, canBlock)) Play(Move.Block);
            else Continue(dt);

            movement.CanRun = Current == Move.Run || InAir;
            movement.CanJump = Locomotion || Current == Move.Land || Current == Move.Fall || Flowing;
            movement.Carry = Attacking
                ? combat.Carry(animator.Frame, animator.Elapsed, animator.FrameSeconds, animator.Facing, input.Direction) : 0f;
        }

        private void Continue(float dt)
        {
            if (movement.TakeJumpStarted() && !Dead)
            {
                usedAirAttack = false;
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
                    Air();
                    break;
                case Move.Jab:
                case Move.Cross:
                case Move.Kick:
                    combat.Tick(animator.Frame, animator.Facing);
                    if (Flowing) FlowOn();
                    break;
                case Move.Heal:
                    health.Channel(dt);
                    if (!input.HealHeld || !health.CanHeal) Settle();
                    break;
                case Move.Block:
                    // A block that worked can go straight into its counter-kick.
                    if (combat.CounterReady && WantsAttack) Hit(Move.Kick);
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
                usedAirAttack = false;
                Play(Move.Fall);
                return;
            }
            animator.Face(input.Direction);
            if (WantsAttack) Hit(combat.CounterReady ? Move.Kick : Move.Jab);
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
            if (Current == Move.AirAttack) combat.Tick(animator.Frame, animator.Facing);
            else animator.Face(input.Direction);

            if (input.AttackPressed && !usedAirAttack)
            {
                usedAirAttack = true;
                animator.Face(input.Direction);
                Hit(Move.AirAttack);
            }
            else if (Current != Move.Fall && animator.Finished) Play(Move.Fall);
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
                Move.AirAttack => "air_attack", Move.Block => "reactive_block", Move.Stagger => Reaction(reaction),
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
