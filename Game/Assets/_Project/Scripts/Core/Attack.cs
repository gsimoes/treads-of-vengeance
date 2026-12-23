using System;
using System.Collections.Generic;
using UnityEngine;

namespace ThreadsOfVengeance.Core
{
    // Where a hit lands, which decides how the body answers it.
    public enum HitZone { Head, Stomach, Body }

    // What one attack does and where it reaches. Frames count from 0, as Telemetry reports them.
    [Serializable]
    public sealed class Attack
    {
        [Min(0)] public float damage = 5f;
        [Min(0)] public int firstFrame = 4;
        [Min(0)] public int lastFrame = 5;
        [Min(0), Tooltip("From this frame the next move may cut in. Before it, the attack is committed.")] public int flowFrame = 7;
        [Min(0), Tooltip("Frame a follow-up starts on, past the part that only gets it ready.")] public int entryFrame;
        [Min(0), Tooltip("Fastest the attacker steps to the right distance from a target in front, until it lands.")] public float lunge = 2f;
        public HitZone zone;
        [Min(0.1f), Tooltip("How far in front of the attacker it reaches.")] public float reach = 0.85f;
        [Tooltip("Lowest and highest point it hits, above the attacker's feet.")] public Vector2 heights = new Vector2(0.4f, 1.3f);
        [Min(0), Tooltip("Speed the target is pushed back at.")] public float knockback = 1f;
        [Tooltip("The timed block can stop it.")] public bool blockable;
    }

    public enum HitResult { Ignored, Landed, Blocked }

    public readonly struct Hit
    {
        public readonly Attack Attack;
        public readonly float Damage;
        public readonly int Direction;
        public readonly object Source;

        public Hit(Attack attack, float damage, int direction, object source)
        {
            Attack = attack;
            Damage = damage;
            Direction = direction;
            Source = source;
        }
    }

    public interface IHittable
    {
        HitResult Take(Hit hit);
    }

    // Steps an attacker to the right distance from whoever is in front: closer to reach them, or back so
    // that the two do not stand inside each other.
    public static class Lunge
    {
        private static readonly List<Collider2D> Found = new List<Collider2D>();

        // Speed along facing that brings the target to the given distance by the time the attack lands.
        public static float Speed(Attack attack, float secondsToLand, Vector2 feet, int facing, LayerMask targets,
            float distance, float notice)
        {
            if (secondsToLand <= 0f) return 0f;
            float gap = Gap(feet, facing, targets, notice);
            return gap == float.MaxValue ? 0f : Mathf.Clamp((gap - distance) / secondsToLand, -attack.lunge, attack.lunge);
        }

        public static bool Near(Vector2 feet, int facing, LayerMask targets, float distance) =>
            Gap(feet, facing, targets, distance) <= distance;

        private static float Gap(Vector2 feet, int facing, LayerMask targets, float notice)
        {
            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(targets);
            Physics2D.OverlapBox(feet + new Vector2(facing * notice / 2f, 0.7f), new Vector2(notice, 1.4f), 0f, filter, Found);
            float gap = float.MaxValue;
            foreach (Collider2D body in Found)
                gap = Mathf.Min(gap, (body.attachedRigidbody.position.x - feet.x) * facing);
            return gap;
        }
    }

    // One swing of an attack. It hits each target at most once, however long it stays out.
    public sealed class Swing
    {
        private readonly List<Collider2D> found = new List<Collider2D>();
        private readonly HashSet<IHittable> done = new HashSet<IHittable>();

        public void Begin() => done.Clear();

        // Calls landed for each target that took notice of the hit.
        public void Check(Attack attack, int frame, float damage, Vector2 feet, int facing, LayerMask targets,
            object source, Action<HitResult> landed)
        {
            if (frame < attack.firstFrame || frame > attack.lastFrame) return;
            var size = new Vector2(attack.reach, attack.heights.y - attack.heights.x);
            var center = feet + new Vector2(facing * attack.reach / 2f, (attack.heights.x + attack.heights.y) / 2f);
            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(targets);
            Physics2D.OverlapBox(center, size, 0f, filter, found);
            foreach (Collider2D body in found)
            {
                var target = body.GetComponentInParent<IHittable>();
                if (target == null || done.Contains(target)) continue;
                HitResult result = target.Take(new Hit(attack, damage, facing, source));
                if (result == HitResult.Ignored) continue;
                done.Add(target);
                landed(result);
            }
        }
    }
}
