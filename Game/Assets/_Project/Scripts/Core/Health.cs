using System;
using UnityEngine;

namespace ThreadsOfVengeance.Core
{
    // Hit points, for anyone who can be hurt.
    public sealed class Health : MonoBehaviour
    {
        public float Max { get; private set; } = 1f;
        public float Current { get; private set; } = 1f;
        public float Fraction => Current / Max;
        public bool Dead => Current <= 0f;

        public void Fill(float max)
        {
            if (max <= 0f) throw new ArgumentOutOfRangeException(nameof(max));
            Max = Current = max;
        }

        // Both return how much the health really changed.
        public float Damage(float amount) => Change(-Mathf.Max(0f, amount));

        public float Heal(float amount) => Dead ? 0f : Change(Mathf.Max(0f, amount));

        private float Change(float by)
        {
            float before = Current;
            Current = Mathf.Clamp(Current + by, 0f, Max);
            return Mathf.Abs(Current - before);
        }
    }
}
