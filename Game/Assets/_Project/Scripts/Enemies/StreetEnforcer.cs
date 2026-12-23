using System;
using ThreadsOfVengeance.Core;
using ThreadsOfVengeance.Player;
using UnityEngine;

namespace ThreadsOfVengeance.Enemies
{
    // Walks up to Ren and swings. Touching him never hurts: only his attacks do.
    [RequireComponent(typeof(SpriteAnimator), typeof(CharacterMotor), typeof(Health))]
    public sealed class StreetEnforcer : MonoBehaviour, IHittable
    {
        public enum Move { Idle, Walk, Jab1, Jab2, Windup, Swing, Stagger, Death }

        [SerializeField] private StreetEnforcerConfig config;
        [SerializeField] private PlayerController target;
        [SerializeField] private LayerMask targets;
        [SerializeField, Min(1), Tooltip("Tells several of them apart in playtests: enforcer.1, enforcer.2.")] private int number = 1;

        private readonly Swing swing = new Swing();
        private SpriteAnimator animator;
        private CharacterMotor motor;
        private Health health;
        private Vector2 start;
        private float rest, steady, held, pace = 1f;
        private HitZone reaction;
        private int turn, stepping;
        private bool warned;

        public Move Current { get; private set; }
        public Health Health => health;
        public bool Dead => Current == Move.Death;
        private string Id => "enforcer." + number;
        private Vector2 ToTarget => target.Feet - motor.Feet;

        private void Awake()
        {
            animator = GetComponent<SpriteAnimator>();
            motor = GetComponent<CharacterMotor>();
            health = GetComponent<Health>();
            health.Fill(config.maxHealth);
        }

        private void Start()
        {
            start = transform.position;
            Restore();
        }

        private void OnEnable()
        {
            Telemetry.Text(Id + ".move", () => Current.ToString());
            Telemetry.Text(Id + ".reaction", () => Current == Move.Stagger ? reaction.ToString() : "none");
            Telemetry.Number(Id + ".frame", () => animator.Frame);
            Telemetry.Number(Id + ".x", () => motor.Feet.x);
            Telemetry.Number(Id + ".facing", () => animator.Facing);
            Telemetry.Number(Id + ".hp", () => health.Current);
            Telemetry.Number(Id + ".distance", () => Mathf.Abs(ToTarget.x));
        }

        private void OnDisable() => Telemetry.Forget(Id + ".");

        public void Restore()
        {
            EndWarning();
            health.Fill(config.maxHealth);
            motor.PlaceAt(start);
            animator.Face(-1f);
            rest = steady = held = 0f;
            turn = 0;
            Play(Move.Idle);
        }

        public HitResult Take(Hit hit)
        {
            if (Dead) return HitResult.Ignored;
            health.Damage(hit.Damage);
            animator.Tint();
            Telemetry.Emit(Id + ".hurt", hit.Damage.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture));
            if (health.Dead)
            {
                EndWarning();
                animator.Face(-hit.Direction);
                motor.Push(hit.Direction * hit.Attack.knockback);
                Play(Move.Death);
                Telemetry.Emit(Id + ".defeated");
                return HitResult.Landed;
            }

            // Nothing short of a block interrupts the heavy swing once it is coming.
            bool committed = Current == Move.Windup || Current == Move.Swing;
            if (!committed && steady <= 0f && held < config.mostHeld)
                Stagger(hit.Attack.zone, hit.Direction, hit.Attack.knockback, 0f);
            else motor.Push(hit.Direction * hit.Attack.knockback * (committed ? 0.3f : 0.6f));
            return HitResult.Landed;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            animator.Tick(dt * pace);
            rest -= dt;
            steady -= dt;
            motor.Drive = 0f;
            held = Current == Move.Stagger ? held + dt : Mathf.Max(0f, held - dt);

            switch (Current)
            {
                case Move.Idle:
                case Move.Walk:
                    Approach();
                    break;
                case Move.Jab1:
                    Strike(config.jab1);
                    if (Current == Move.Jab1 && animator.Frame >= config.jab1.flowFrame) Begin(Move.Jab2);
                    break;
                case Move.Jab2:
                    Strike(config.jab2);
                    if (Current == Move.Jab2 && animator.Frame >= config.jab2.flowFrame) Rest();
                    break;
                case Move.Windup:
                    Windup();
                    break;
                case Move.Swing:
                    Strike(config.heavy);
                    if (animator.Frame > config.heavy.lastFrame) EndWarning();
                    if (Current == Move.Swing && animator.Frame >= config.heavy.flowFrame) Rest();
                    break;
                case Move.Stagger:
                    if (animator.Finished || (held >= config.mostHeld && animator.Frame >= 5))
                    {
                        rest = 0f;
                        if (held >= config.mostHeld)
                        {
                            // Held for too long, he stops flinching, shoves clear and swings back.
                            steady = config.steadyTime;
                            rest = config.breakPause;
                            motor.Push(-animator.Facing * config.breakSpeed);
                            Telemetry.Emit(Id + ".breakout");
                        }
                        held = 0f;
                        Play(Move.Idle);
                    }
                    break;
            }
        }

        private void Approach()
        {
            Vector2 gap = ToTarget;
            float distance = Mathf.Abs(gap.x);
            bool sees = !target.Dead && distance <= config.sight;
            if (sees) animator.Face(gap.x);

            bool near = distance <= config.attackDistance;
            if (sees && near && rest <= 0f && Mathf.Abs(gap.y) <= config.heightReach)
            {
                StreetEnforcerConfig.Choice choice = config.pattern[turn++ % config.pattern.Length];
                Begin(choice == StreetEnforcerConfig.Choice.Heavy ? Move.Windup : Move.Jab1);
                return;
            }

            // Between attacks he gives ground instead of standing in Ren's fists.
            bool back = sees && rest > 0f && distance < config.crowded + (stepping < 0 ? config.settle : 0f);
            bool walk = sees && !back && distance > config.attackDistance - (stepping > 0 ? config.settle : 0f);
            stepping = back ? -1 : walk ? 1 : 0;
            if (walk || back) motor.Drive = animator.Facing * config.walkSpeed * (back ? -1f : 1f);
            Move next = walk || back ? Move.Walk : Move.Idle;
            if (Current != next) Play(next);
            pace = back ? -1f : 1f;
        }

        private void Windup()
        {
            if (!warned && animator.Frame >= config.warningFrame)
            {
                warned = true;
                float left = animator.Length + config.warningHold - animator.Elapsed;
                target.Block.Warn(this, left + config.heavy.firstFrame * animator.FrameSeconds);
                Telemetry.Emit(Id + ".warning");
            }
            if (animator.Elapsed >= animator.Length + config.warningHold) Begin(Move.Swing);
        }

        private void Strike(Attack attack)
        {
            float left = (attack.firstFrame + 1) * animator.FrameSeconds - animator.Elapsed;
            motor.Drive = animator.Facing * Lunge.Speed(attack, left, motor.Feet, animator.Facing, targets,
                config.fightDistance, config.lungeNotice);
            swing.Check(attack, animator.Frame, attack.damage, motor.Feet, animator.Facing, targets, this, result =>
            {
                if (result != HitResult.Blocked) return;
                EndWarning();
                Stagger(HitZone.Body, -animator.Facing, attack.knockback / 2f, config.blockedStun);
            });
        }

        private void Stagger(HitZone zone, int direction, float knockback, float seconds)
        {
            motor.Push(direction * knockback);
            animator.Face(-direction);
            reaction = zone;
            Play(Move.Stagger);
            // A longer stagger plays the same frames slower, so it reads as one.
            if (seconds <= 0f) return;
            pace = animator.Length / seconds;
            // Time earned by a block does not count towards how long he can be held.
            held = -seconds;
        }

        private void Rest()
        {
            rest = config.rest;
            Play(Move.Idle);
        }

        private void EndWarning() => target.Block.Clear(this);

        private void Begin(Move move)
        {
            swing.Begin();
            warned = false;
            Play(move);
        }

        private void Play(Move move)
        {
            Current = move;
            if (move != Move.Walk) stepping = 0;
            pace = 1f;
            animator.Play(move switch
            {
                Move.Idle => "idle", Move.Walk => "walk", Move.Jab1 => "jab_1", Move.Jab2 => "jab_2",
                Move.Windup => "heavy_windup", Move.Swing => "heavy_swing", Move.Stagger => PlayerController.Reaction(reaction),
                Move.Death => "death", _ => throw new ArgumentOutOfRangeException(nameof(move))
            });
        }
    }
}
