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
        private Vector2 start;
        private bool comboQueued, usedAirAttack;

        public Move Current { get; private set; }
        public PlayerReactiveBlock Block => block;
        public PlayerHealth Health => health;
        public PlayerCombat Combat => combat;
        public Vector2 Feet => motor.Feet;
        public bool Dead => Current == Move.Death;
        public bool DeathFinished => Dead && animator.Finished;

        private bool Locomotion => Current == Move.Idle || Current == Move.Run;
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

            bool canBlock = Current != Move.Stagger && Current != Move.TeleportIn && !Dead;
            if (block.Tick(dt, canBlock)) Play(Move.Block);
            else Continue(dt);

            movement.CanRun = Current == Move.Run || InAir;
            movement.CanJump = Locomotion || Current == Move.Land || Current == Move.Fall;
        }

        private void Continue(float dt)
        {
            if (movement.TakeJumpStarted() && !Dead && Current != Move.Stagger)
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
                    if (input.AttackPressed) comboQueued = true;
                    combat.Tick(animator.Frame, animator.Facing);
                    if (animator.Finished) FinishHit();
                    break;
                case Move.Heal:
                    health.Channel(dt);
                    if (!input.HealHeld || !health.CanHeal) Settle();
                    break;
                case Move.Block:
                    // A block that worked can go straight into its counter-kick.
                    if (combat.CounterReady && input.AttackPressed) Hit(Move.Kick);
                    else if (animator.Finished) Settle();
                    break;
                case Move.Death:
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
            if (input.AttackPressed || input.AttackHeld) Hit(combat.CounterReady ? Move.Kick : Move.Jab);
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

        private void FinishHit()
        {
            bool more = comboQueued || input.AttackHeld;
            if (Current == Move.Jab && more) Hit(Move.Cross);
            else if (Current == Move.Cross && more) Hit(Move.Kick);
            else Settle();
        }

        private void Hit(Move move)
        {
            combat.Begin(move);
            Play(move);
        }

        private void Settle()
        {
            Move next = movement.Airborne ? Move.Fall : input.Direction == 0 ? Move.Idle : Move.Run;
            if (Current != next) Play(next);
        }

        private void Play(Move move)
        {
            Current = move;
            comboQueued = false;
            animator.Play(move switch
            {
                Move.Idle => "idle", Move.Run => "run", Move.Rise => "jump_rise", Move.Fall => "jump_fall",
                Move.Land => "land", Move.Jab => "punch_1", Move.Cross => "punch_2", Move.Kick => "kick_3",
                Move.AirAttack => "air_attack", Move.Block => "reactive_block", Move.Stagger => "hit_stagger",
                Move.Death => "death", Move.TeleportIn => "teleport_in", Move.Heal => "heal_channel",
                _ => throw new ArgumentOutOfRangeException(nameof(move))
            });
        }
    }
}
