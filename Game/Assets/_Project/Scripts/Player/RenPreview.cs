using ThreadsOfVengeance.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ThreadsOfVengeance.Player
{
    // A free practice stage. The sprites own the local effects and the stage owns travel.
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class RenPreview : MonoBehaviour
    {
        public enum Move
        {
            Idle, Run, Jab, Rise, Fall, Land, Cross, Kick, AirAttack, Block,
            Stagger, Death, TeleportOut, TeleportIn, Freeze, Strike, Heal
        }

        [Header("Movement")]
        [SerializeField] private Sprite[] idle, run, rise, fall, land;
        [Header("Combat")]
        [SerializeField] private Sprite[] punch, cross, kick, airAttack, block, stagger, death;
        [Header("Threads")]
        [SerializeField] private Sprite[] teleportOut, teleportIn, freeze, strike, heal;
        [Header("Stage")]
        [SerializeField] private Camera stageCamera;
        [SerializeField] private SpriteRenderer backdrop;
        [SerializeField] private SpriteRenderer shadow;
        [SerializeField] private RenPreviewEffects effects;
        [SerializeField, Min(1)] private int framesPerSecond = 24;
        [SerializeField, Min(0)] private float runSpeed = 2.5f;
        [SerializeField, Min(0)] private float walkLimit = 6.5f;
        [SerializeField, Min(0.1f)] private float jumpHeight = 1.9f;
        [SerializeField, Min(0.5f)] private float jumpDuration = 0.88f;
        [SerializeField, Min(0.5f)] private float teleportRange = 4f;
        [SerializeField, Min(0f)] private float respawnDelay = 0.45f;

        public Move Current { get; private set; }
        public int Frame { get; private set; }
        public int FrameCount => frames.Length;
        public bool SlowMotion { get; private set; }
        public bool ShowGuide { get; private set; } = true;

        private SpriteRenderer actor;
        private Sprite[] frames;
        private Vector3 start;
        private float elapsed, jumpTime, jumpPace, destination;
        private bool airborne, usedAirAttack, comboQueued;
        private int direction;
        private float Rate => SlowMotion ? 0.5f : 1f;
        private float Limit => Mathf.Clamp(stageCamera.orthographicSize * stageCamera.aspect - 1f, 0f, walkLimit);
        private int Facing => actor.flipX ? -1 : 1;
        // A kick that ends as Ren lands holds its last frame: a fall shorter than one of its own
        // frames would only flash between the kick and the landing.
        private bool RoomToFall => (jumpDuration - jumpTime) / jumpPace >= 1f / framesPerSecond;

        private void Awake()
        {
            actor = GetComponent<SpriteRenderer>();
            start = transform.position;
            Play(Move.Idle);
        }

        private void OnEnable()
        {
            Telemetry.Text("ren.move", () => Current.ToString());
            Telemetry.Number("ren.frame", () => Frame);
            Telemetry.Number("ren.x", () => transform.position.x);
            Telemetry.Number("ren.height", () => transform.position.y - start.y);
            Telemetry.Number("ren.facing", () => Facing);
            Telemetry.Flag("ren.slowmo", () => SlowMotion);
            Telemetry.Flag("ren.guide", () => ShowGuide);
        }

        private void OnDisable() => Telemetry.Forget("ren.");

        private void Update()
        {
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            if (kb != null && kb.hKey.wasPressedThisFrame) ShowGuide = !ShowGuide;
            if (kb != null && kb.vKey.wasPressedThisFrame) SlowMotion = !SlowMotion;
            if (kb != null && kb.backspaceKey.wasPressedThisFrame)
            {
                ResetStage();
                return;
            }

            float dt = Time.deltaTime * Rate;
            elapsed += dt;
            effects.Tick(dt);
            bool left = kb != null && (kb.aKey.isPressed || kb.leftArrowKey.isPressed);
            bool right = kb != null && (kb.dKey.isPressed || kb.rightArrowKey.isPressed);
            direction = (right ? 1 : 0) - (left ? 1 : 0);
            bool attack = (kb != null && (kb.jKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame))
                || (mouse != null && mouse.leftButton.wasPressedThisFrame);
            bool held = (kb != null && (kb.jKey.isPressed || kb.spaceKey.isPressed))
                || (mouse != null && mouse.leftButton.isPressed);
            bool channel = kb != null && kb.cKey.isPressed;
            bool finished = elapsed * framesPerSecond >= frames.Length;

            if (airborne)
            {
                UpdateJump(dt, attack || (kb != null && (kb.kKey.wasPressedThisFrame || kb.lKey.wasPressedThisFrame)), finished);
            }
            else if (Current == Move.Idle || Current == Move.Run)
            {
                GroundInput(kb, mouse, attack || held, channel);
            }
            else if (Current == Move.Heal)
            {
                if (!channel && finished) Locomotion();
            }
            else
            {
                if (attack && (Current == Move.Jab || Current == Move.Cross)) comboQueued = true;
                if (finished) FinishAction(held);
            }

            int tick = Mathf.FloorToInt(elapsed * framesPerSecond);
            bool loop = Current == Move.Idle || Current == Move.Run || Current == Move.Fall || Current == Move.Heal;
            int next = loop ? tick % frames.Length : Mathf.Min(tick, frames.Length - 1);
            // Effects fire once even if the editor skips over a contact frame.
            if (Current == Move.Freeze && Frame < 5 && next >= 5) effects.Freeze(transform.position);
            if (Current == Move.Strike && Frame < 8 && next >= 8) effects.Strike(transform.position, Facing);
            Frame = next;
            actor.sprite = frames[Frame];
            FitStage();
        }

        private void GroundInput(Keyboard kb, Mouse mouse, bool attack, bool channel)
        {
            if (direction != 0) actor.flipX = direction < 0;
            if (kb != null && (kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame))
            {
                jumpTime = 0;
                jumpPace = 1f;
                airborne = true;
                usedAirAttack = attack;
                Play(attack ? Move.AirAttack : Move.Rise);
            }
            else if (mouse != null && mouse.rightButton.wasPressedThisFrame)
            {
                Teleport(stageCamera.ScreenToWorldPoint(mouse.position.ReadValue()).x);
            }
            else if (kb != null && kb.qKey.wasPressedThisFrame)
            {
                float target = transform.position.x + Facing * teleportRange;
                if (Mathf.Abs(Mathf.Clamp(target, -Limit, Limit) - transform.position.x) < 0.1f)
                    target = transform.position.x - Facing * teleportRange;
                Teleport(target);
            }
            else if (kb != null && kb.eKey.wasPressedThisFrame) Play(Move.Freeze);
            else if (kb != null && kb.rKey.wasPressedThisFrame) Play(Move.Strike);
            else if (kb != null && kb.fKey.wasPressedThisFrame) Play(Move.Block);
            else if (kb != null && kb.xKey.wasPressedThisFrame) Play(Move.Stagger);
            else if (kb != null && kb.zKey.wasPressedThisFrame) Play(Move.Death);
            else if (kb != null && kb.kKey.wasPressedThisFrame) Play(Move.Cross);
            else if (kb != null && kb.lKey.wasPressedThisFrame) Play(Move.Kick);
            else if (channel) Play(Move.Heal);
            else if (attack) Play(Move.Jab);
            else Locomotion();
        }

        private void FinishAction(bool held)
        {
            switch (Current)
            {
                case Move.Jab when held || comboQueued: Play(Move.Cross); break;
                case Move.Cross when held || comboQueued: Play(Move.Kick); break;
                case Move.TeleportOut:
                    transform.position = new Vector3(destination, start.y, start.z);
                    Play(Move.TeleportIn);
                    break;
                case Move.Death:
                    if (elapsed >= frames.Length / (float)framesPerSecond + respawnDelay)
                    {
                        transform.position = start;
                        Play(Move.TeleportIn);
                    }
                    break;
                default: Locomotion(); break;
            }
        }

        private void UpdateJump(float dt, bool attack, bool finished)
        {
            jumpTime += dt * jumpPace;
            float t = Mathf.Clamp01(jumpTime / jumpDuration);
            bool canKick = attack && !usedAirAttack && t < 1f;
            if (canKick)
            {
                if (direction != 0) actor.flipX = direction < 0;
                // Spread a late kick over the remaining descent and land after its last frame.
                jumpPace = Mathf.Min(1f, (jumpDuration - jumpTime) * framesPerSecond / airAttack.Length);
                usedAirAttack = true;
                Play(Move.AirAttack);
            }
            else if (finished && (Current == Move.Rise || (Current == Move.AirAttack && RoomToFall)))
                Play(Move.Fall);

            if (direction != 0 && Current != Move.AirAttack) actor.flipX = direction < 0;
            float height = 4f * jumpHeight * t * (1f - t);
            var point = transform.position;
            point.y = start.y + height;
            transform.position = point;
            if (t >= 1f)
            {
                airborne = false;
                Play(Move.Land);
            }
        }

        private void FixedUpdate()
        {
            float speed = airborne || Current == Move.Run ? direction * runSpeed : 0f;
            var p = transform.position;
            p.x = Mathf.Clamp(p.x + speed * Time.fixedDeltaTime * Rate, -Limit, Limit);
            transform.position = p;
        }

        private void FitStage()
        {
            float width = stageCamera.orthographicSize * stageCamera.aspect;
            float stretch = Mathf.Max(1f, width / backdrop.sprite.bounds.extents.x);
            backdrop.transform.localScale = new Vector3(stretch, 1f, 1f);
            float a = 1f - 0.7f * Mathf.Clamp01((transform.position.y - start.y) / jumpHeight);
            float progress = (Frame + 1f) / frames.Length;
            if (Current == Move.TeleportOut || Current == Move.Death) a *= 1f - progress;
            if (Current == Move.TeleportIn) a *= progress;
            shadow.transform.position = new Vector3(transform.position.x, start.y, start.z);
            shadow.color = new Color(1f, 1f, 1f, a);
        }

        private void Teleport(float target)
        {
            destination = Mathf.Clamp(target, -Limit, Limit);
            actor.flipX = destination < transform.position.x;
            effects.Snap(transform.position, destination, teleportOut.Length / (float)framesPerSecond);
            Play(Move.TeleportOut);
        }

        private void Locomotion()
        {
            Move next = direction == 0 ? Move.Idle : Move.Run;
            if (Current != next) Play(next);
        }

        private void ResetStage()
        {
            direction = 0;
            airborne = false;
            actor.flipX = false;
            transform.position = start;
            effects.Clear();
            Play(Move.Idle);
            FitStage();
        }

        private void Play(Move move)
        {
            Current = move;
            elapsed = 0f;
            comboQueued = false;
            Frame = 0;
            frames = move switch
            {
                Move.Idle => idle, Move.Run => run, Move.Jab => punch, Move.Cross => cross,
                Move.Kick => kick, Move.Rise => rise, Move.Fall => fall, Move.Land => land,
                Move.AirAttack => airAttack, Move.Block => block, Move.Stagger => stagger,
                Move.Death => death, Move.TeleportOut => teleportOut, Move.TeleportIn => teleportIn,
                Move.Freeze => freeze, Move.Strike => strike, Move.Heal => heal,
                _ => throw new System.ArgumentOutOfRangeException(nameof(move))
            };
            actor.sprite = frames[0];
        }
    }
}
