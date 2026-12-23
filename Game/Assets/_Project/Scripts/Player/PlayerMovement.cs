using ThreadsOfVengeance.Core;
using UnityEngine;

namespace ThreadsOfVengeance.Player
{
    // Ren's run and jump: variable height, coyote time and a jump buffer.
    [RequireComponent(typeof(CharacterMotor), typeof(PlayerInput))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        // Shorter than this without floor is a seam between blocks, not a fall.
        private const float Seam = 0.05f;

        [SerializeField] private PlayerConfig config;

        private CharacterMotor motor;
        private PlayerInput input;
        private float sinceFloor, buffered;
        private bool jumping, letGo, cut;

        // Set each frame by the current move.
        public bool CanRun { get; set; }
        public bool CanJump { get; set; }
        // Speed of a move that carries Ren by itself, such as the step into a punch.
        public float Carry { get; set; }

        public bool Airborne => !motor.Grounded && (jumping || sinceFloor > Seam);
        public bool WantsJump => buffered > 0f;
        public bool JumpStarted { get; private set; }

        private void Awake()
        {
            motor = GetComponent<CharacterMotor>();
            input = GetComponent<PlayerInput>();
        }

        private void Update()
        {
            // Pressed during an attack or a stagger, it waits for the move to let go.
            if (input.JumpPressed) buffered = CanRun || CanJump ? config.jumpBuffer : Mathf.Max(config.jumpBuffer, config.attackBuffer);
            // A tap shorter than a physics step still counts as letting go early.
            if (jumping && !input.JumpHeld) letGo = true;
        }

        // True once per jump, for whoever plays the animation.
        public bool TakeJumpStarted()
        {
            bool started = JumpStarted;
            JumpStarted = false;
            return started;
        }

        // Up again off whoever he hit. Letting go of the jump key no longer shortens it.
        public void Bounce(float speed)
        {
            motor.Launch(speed);
            jumping = cut = true;
        }

        public void Stop()
        {
            buffered = sinceFloor = 0f;
            jumping = letGo = cut = JumpStarted = false;
        }

        private void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            motor.Gravity = 8f * config.jumpHeight / (config.jumpDuration * config.jumpDuration);
            motor.MaxFall = config.maxFallSpeed;
            motor.Acceleration = config.runAcceleration;
            motor.Braking = config.runBraking;
            motor.Drive = CanRun ? input.Direction * config.runSpeed : Carry;

            if (motor.Grounded)
            {
                sinceFloor = 0f;
                jumping = false;
            }
            else sinceFloor += dt;

            if (CanJump && buffered > 0f && !jumping && sinceFloor <= config.coyoteTime)
            {
                motor.Launch(4f * config.jumpHeight / config.jumpDuration);
                buffered = 0f;
                jumping = JumpStarted = true;
                letGo = !input.JumpHeld;
                cut = false;
                Telemetry.Emit("ren.jump");
            }
            else if (jumping && letGo && !cut)
            {
                // Once per jump: cutting again every step would stop him dead in the air.
                motor.CutRise(config.jumpCut);
                cut = true;
            }
            buffered -= dt;
        }
    }
}
