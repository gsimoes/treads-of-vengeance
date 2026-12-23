using System;
using UnityEngine;

namespace ThreadsOfVengeance.Core
{
    // A character's animations: the frames of each sprite sheet, by name.
    [CreateAssetMenu(menuName = "Threads of Vengeance/Sprite Clips")]
    public sealed class SpriteClips : ScriptableObject
    {
        [Serializable]
        public sealed class Clip
        {
            public string name;
            public bool loop;
            public Sprite[] frames;
        }

        [SerializeField, Min(1)] private int framesPerSecond = 24;
        [SerializeField] private Clip[] clips = Array.Empty<Clip>();

        public int FramesPerSecond => framesPerSecond;

        public Clip Find(string clip) => Array.Find(clips, c => c.name == clip)
            ?? throw new ArgumentException($"{name} has no clip called '{clip}'");
    }
}
