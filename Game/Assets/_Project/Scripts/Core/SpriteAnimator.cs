using UnityEngine;

namespace ThreadsOfVengeance.Core
{
    // Shows one clip at a time. Its character ticks it, so a move and its frames never disagree.
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SpriteAnimator : MonoBehaviour
    {
        [SerializeField] private SpriteClips clips;

        private SpriteRenderer target;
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

        public void Play(string name)
        {
            clip = clips.Find(name);
            Elapsed = 0f;
            Show();
        }

        public void Tick(float dt)
        {
            Elapsed += dt;
            Show();
        }

        private void Show()
        {
            int tick = Mathf.FloorToInt(Elapsed * clips.FramesPerSecond);
            Frame = clip.loop ? tick % clip.frames.Length : Mathf.Min(tick, clip.frames.Length - 1);
            target.sprite = clip.frames[Frame];
        }
    }
}
