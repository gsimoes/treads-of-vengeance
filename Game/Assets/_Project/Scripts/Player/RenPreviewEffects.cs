using ThreadsOfVengeance.Core;
using UnityEngine;

namespace ThreadsOfVengeance.Player
{
    // Room-scale effects. Ren's own trails, guard, stitches and dissolves are in the sprite sheets.
    public sealed class RenPreviewEffects : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer backdrop;
        [SerializeField, Min(0.2f)] private float freezeSeconds = 1.25f;
        [SerializeField, Min(1f)] private float waveReach = 8f;
        [SerializeField, Min(0.1f)] private float waveSeconds = 0.56f;

        private static readonly Color Cyan = new Color(0.17f, 0.93f, 1f);
        private static readonly Color Ice = new Color(0.83f, 0.68f, 1f);
        private static readonly Color Pearl = new Color(0.94f, 1f, 1f);
        private Material thread;
        private LineRenderer[] snap, wave, clock, dust;
        private float snapTime, snapHalf, waveTime, frozen, drift;
        private Vector3 origin, target, fist, center;
        private int facing;
        private Color sky;

        private void Awake()
        {
            thread = new Material(Shader.Find("Sprites/Default"));
            sky = backdrop.color;
            snap = Strands("Teleport", 5, 3);
            wave = Strands("Connection", 10, 6);
            clock = Strands("Freeze", 16, 1);
            dust = Strands("Mote", 24, -1);
            var crescent = new AnimationCurve(new Keyframe(0, 0, 0, 1.4f),
                new Keyframe(0.44f, 1f), new Keyframe(1, 0, -1f, 0));
            var trail = AnimationCurve.EaseInOut(0, 1, 1, 0);
            foreach (var line in snap) line.widthCurve = crescent;
            for (int i = 0; i < wave.Length; i++)
                wave[i].widthCurve = i < 4 ? crescent : trail;
            foreach (var line in dust) line.widthCurve = trail;
        }

        private LineRenderer[] Strands(string label, int count, int order)
        {
            var lines = new LineRenderer[count];
            for (int i = 0; i < count; i++)
            {
                var line = new GameObject(label + " " + i).AddComponent<LineRenderer>();
                line.transform.SetParent(transform, false);
                line.sharedMaterial = thread;
                line.sortingOrder = order;
                line.useWorldSpace = true;
                line.enabled = false;
                lines[i] = line;
            }
            return lines;
        }

        private static void Stroke(LineRenderer line, Color c, float opacity, float width, int vertices)
        {
            line.enabled = true;
            line.positionCount = vertices;
            c.a = Mathf.Clamp01(opacity);
            line.startColor = line.endColor = c;
            line.widthMultiplier = width;
        }

        private static void Hide(LineRenderer[] lines)
        {
            foreach (var line in lines) line.enabled = false;
        }

        public void Clear()
        {
            Hide(wave);
            Hide(snap);
            Hide(clock);
            snapTime = waveTime = frozen = 0f;
            backdrop.color = sky;
        }

        public void Snap(Vector3 from, float toX, float dissolveTime)
        {
            origin = from + Vector3.up * 0.82f;
            target = new Vector3(toX, origin.y, origin.z);
            snapHalf = dissolveTime;
            snapTime = snapHalf * 2f;
            Telemetry.Emit("fx.snap");
        }

        public void Strike(Vector3 from, int direction)
        {
            facing = direction;
            fist = from + Vector3.up * 0.99f + Vector3.right * (0.72f * facing);
            waveTime = waveSeconds;
            Telemetry.Emit("fx.strike");
        }

        public void Freeze(Vector3 from)
        {
            center = from + Vector3.up * 0.85f;
            frozen = freezeSeconds;
            Telemetry.Emit("fx.freeze");
        }

        public void Tick(float dt)
        {
            if (snapTime > 0)
            {
                snapTime = Mathf.Max(0, snapTime - dt);
                if (snapTime == 0) Hide(snap);
                else DrawSnap(1f - snapTime / (2f * snapHalf));
            }

            if (waveTime > 0)
            {
                waveTime = Mathf.Max(0, waveTime - dt);
                if (waveTime == 0) Hide(wave);
                else DrawWave(1f - waveTime / waveSeconds);
            }

            if (frozen > 0)
            {
                frozen = Mathf.Max(0, frozen - dt);
                DrawClock(1f - frozen / freezeSeconds);
                if (frozen == 0)
                {
                    Hide(clock);
                    backdrop.color = sky;
                }
            }
            else drift += dt;

            // The drifting flecks stop while the clock is active. Ren's time remains independent.
            for (int i = 0; i < dust.Length; i++)
            {
                float t = Mathf.Repeat(i * 0.618f + drift * (0.072f + 0.009f * (i % 4)), 1f);
                var p = new Vector3(-8f + (i * 7 % dust.Length) * 0.69f + t * 0.56f, -1.6f + t * 5.7f, 0);
                Stroke(dust[i], frozen > 0 ? Ice : Pearl, Mathf.Sin(t * Mathf.PI) * 0.68f, 0.018f, 2);
                dust[i].SetPosition(0, p);
                dust[i].SetPosition(1, p + new Vector3(0.022f, 0.045f, 0));
            }
        }

        private void DrawSnap(float t)
        {
            float alpha = Mathf.Sin(Mathf.PI * t);
            for (int i = 0; i < snap.Length; i++)
            {
                var line = snap[i];
                Stroke(line, i == 1 ? Pearl : Cyan, alpha * (i == 0 ? 0.22f : 1f),
                    i == 0 ? 0.12f : i == 1 ? 0.04f : 0.018f, 25);
                for (int j = 0; j <= 24; j++)
                {
                    float u = j / 24f;
                    float slack = (1.12f - alpha) * Mathf.Sin(u * Mathf.PI);
                    float y = i < 2 ? 0 : Mathf.Sin((u * 2f + i * 0.67f + t) * Mathf.PI) * slack * 0.55f;
                    line.SetPosition(j, Vector3.Lerp(origin, target, u) + Vector3.up * y);
                }
            }
        }

        private void DrawWave(float t)
        {
            Vector3 front = fist + Vector3.right * (facing * t * waveReach);
            float alpha = Mathf.Clamp01((1f - t) * 4f);
            float radius = 0.38f + 0.57f * Mathf.Sqrt(t);
            for (int i = 0; i < wave.Length; i++)
            {
                var line = wave[i];
                bool core = i == 2 || i == 4 || i == 8;
                float width = i == 0 ? 0.28f : i == 1 ? 0.12f : i == 2 ? 0.066f : 0.026f;
                Stroke(line, core ? Pearl : Cyan, alpha * (i == 0 ? 0.19f : 1f), width, 33);
                for (int j = 0; j <= 32; j++)
                {
                    float v = j / 32f;
                    float y = (2f * v - 1f) * radius * (i == 3 ? 0.81f : 1f);
                    float x = -y * y * 0.92f - (i == 3 ? 0.19f : 0f);
                    if (i >= 4)
                    {
                        // Separate the loose ends as the front travels away from the fist.
                        x = -v * Mathf.Min(t * waveReach, 2.5f + (i % 4) * 0.65f);
                        y = Mathf.Sin(v * 8f + i * 2.3f + t * 5f) * radius * 0.36f * v;
                        if (i >= 8)
                        {
                            x *= 0.52f;
                            y = (i == 8 ? 1f : -1f) * radius * (0.42f + v * 0.18f);
                            x -= 0.17f * radius * radius;
                        }
                    }
                    line.SetPosition(j, front + new Vector3(x * facing, y, 0));
                }
            }
        }

        private void DrawClock(float t)
        {
            float alpha = Mathf.Clamp01(Mathf.Min(t * 16f, (1f - t) * 5f));
            backdrop.color = Color.Lerp(sky, new Color(0.57f, 0.47f, 0.86f), alpha);
            float radius = 0.44f + 1.28f * (1f - Mathf.Pow(1f - t, 9f));
            for (int i = 0; i < clock.Length; i++)
            {
                var line = clock[i];
                bool arc = i < 4;
                int count = arc ? 16 : 2;
                Stroke(line, arc ? Ice : Pearl, alpha * (arc ? 0.65f : 0.91f), arc ? 0.017f : 0.025f, count);
                for (int j = 0; j < count; j++)
                {
                    float angle = arc ? i * Mathf.PI / 2f + j * 0.086f + t * 0.2f : (i - 4) * Mathf.PI / 6f;
                    float r = arc || j == 0 ? radius : radius * (i % 3 == 1 ? 0.87f : 0.94f);
                    line.SetPosition(j, center + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * r);
                }
            }
        }

        private void OnEnable() => Telemetry.Flag("fx.frozen", () => frozen > 0);

        private void OnDisable() => Telemetry.Forget("fx.");

        private void OnDestroy()
        {
            if (thread != null) Destroy(thread);
        }
    }
}
