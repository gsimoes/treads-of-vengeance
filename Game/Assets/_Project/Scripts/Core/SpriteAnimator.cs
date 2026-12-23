using UnityEngine;

namespace ThreadsOfVengeance.Core
{
    // Shows one clip at a time. Its character ticks it, so a move and its frames never disagree.
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SpriteAnimator : MonoBehaviour
    {
        [SerializeField] private SpriteClips clips;
        [SerializeField] private Color hitTint = new Color(1f, 0.66f, 0.6f);
        [SerializeField, Min(0), Tooltip("Seconds the hit tint stays.")] private float hitTintTime = 0.09f;

        private SpriteRenderer target;
        private float tinted;
        private SpriteClips.Clip clip;

        public int Frame { get; private set; }
        public float Elapsed { get; private set; }
        public float Length => clip.frames.Length / (float)clips.FramesPerSecond;
        public float FrameSeconds => 1f / clips.FramesPerSecond;
        public bool Finished => Elapsed >= Length;
        public int Facing => target.flipX ? -1 : 1;

        private void Awake() => target = GetComponent<SpriteRenderer>();

        public void Face(float direction)
        {
            if (direction != 0f) target.flipX = direction < 0f;
        }

        // A move that follows another can skip the frames that only get it ready.
        public void Play(string name, int fromFrame = 0)
        {
            clip = clips.Find(name);
            Elapsed = fromFrame * FrameSeconds;
            Show();
        }

        // A negative step plays a loop backwards.
        public void Tick(float dt)
        {
            Elapsed += dt;
            if (tinted > 0f)
            {
                tinted -= Mathf.Abs(dt);
                if (tinted <= 0f) target.color = Color.white;
            }
            Show();
        }

        // A blink of color, so a hit reads even when it does not interrupt.
        public void Tint()
        {
            tinted = hitTintTime;
            target.color = hitTint;
        }

        private void Show()
        {
            int tick = Mathf.FloorToInt(Elapsed * clips.FramesPerSecond);
            Frame = clip.loop ? (int)Mathf.Repeat(tick, clip.frames.Length) : Mathf.Min(tick, clip.frames.Length - 1);
            target.sprite = clip.frames[Frame];
        }
    }
}
