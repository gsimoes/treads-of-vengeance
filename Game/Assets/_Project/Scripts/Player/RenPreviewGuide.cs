using UnityEngine;
using Move = ThreadsOfVengeance.Player.RenPreview.Move;

namespace ThreadsOfVengeance.Player
{
    [RequireComponent(typeof(RenPreview))]
    public sealed class RenPreviewGuide : MonoBehaviour
    {
        private static readonly Color Ink = new Color32(10, 16, 31, 237);
        private static readonly Color Key = new Color32(48, 60, 82, 255);
        private static readonly Color Text = new Color32(235, 241, 250, 255);
        private static readonly Color Mist = new Color32(161, 184, 208, 255);
        private static readonly Color Lime = new Color32(192, 249, 99, 255);
        private static readonly Color Cyan = new Color32(104, 225, 246, 255);
        private static readonly Color Lilac = new Color32(207, 174, 254, 255);

        private static readonly string[] Labels =
        {
            "Idle", "Run", "Jab", "Jump", "Fall", "Land", "Cross", "High kick",
            "Air attack", "Reactive block", "Hit stagger", "Death", "Teleport out",
            "Teleport in", "Time freeze", "Connection strike", "Heal"
        };

        private RenPreview actor;
        private GUIStyle label, keycap, header, title;
        private void Awake() => actor = GetComponent<RenPreview>();

        private static void Fill(Rect r, Color color)
        {
            GUI.color = color;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        private static void Write(Rect r, string value, GUIStyle style, Color color)
        {
            style.normal.textColor = color;
            GUI.Label(r, value, style);
        }

        private static GUIStyle Font(int size, bool bold, bool centered = false)
        {
            return new GUIStyle(GUI.skin.label)
            {
                alignment = centered ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft,
                fontSize = size, fontStyle = bold ? FontStyle.Bold : FontStyle.Normal,
                padding = new RectOffset(), wordWrap = false
            };
        }

        private void Row(float x, float y, string binding, string description, bool active = false)
        {
            var rect = new Rect(x, y, 78, 23);
            Fill(rect, active ? Lime : Key);
            Write(rect, binding, keycap, active ? Ink : Text);
            Write(new Rect(x + 89, y, 230, 23), description, label, active ? Lime : Text);
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || !actor.ShowGuide) return;
            if (label == null)
            {
                label = Font(16, false);
                keycap = Font(14, true, true);
                header = Font(14, true);
                title = Font(22, true);
            }

            Matrix4x4 oldMatrix = GUI.matrix;
            Color oldColor = GUI.color;
            float scale = Mathf.Min(Screen.height / 810f, Screen.width / 1220f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float width = Screen.width / scale;
            float y = Screen.height / scale - 211f;
            float x = (width - 1160f) * 0.5f;
            Move move = actor.Current;

            Fill(new Rect(x, y, 1160, 191), Ink);
            Fill(new Rect(x, y, 4, 191), Lime);
            Write(new Rect(x + 24, y + 12, 210, 24), "REN    /    PREVIEW", header, Lime);
            Write(new Rect(x + 24, y + 41, 226, 32), Labels[(int)move], title, Text);
            Fill(new Rect(x + 24, y + 83, 190, 3), Key);
            Fill(new Rect(x + 24, y + 83, 190f * (actor.Frame + 1) / actor.FrameCount, 3), Lime);
            Write(new Rect(x + 24, y + 97, 190, 22), actor.SlowMotion ? "V    Speed   0.5×" : "V    Speed   1×", label, Mist);
            Write(new Rect(x + 24, y + 125, 200, 22), "Backspace    Reset", label, Mist);
            Write(new Rect(x + 24, y + 153, 200, 22), "H    Hide controls", label, Mist);

            float a = x + 253, b = x + 553, c = x + 854;
            Write(new Rect(a, y + 12, 220, 24), "MOVEMENT & HITS", header, Lime);
            Write(new Rect(b, y + 12, 220, 24), "COMBAT", header, Lilac);
            Write(new Rect(c, y + 12, 220, 24), "THREADS", header, Cyan);
            y += 43;
            Row(a, y, "A / D", "Run  ·  or arrow keys", move == Move.Run);
            Row(a, y + 28, "W / Up", "Jump", move == Move.Rise || move == Move.Fall || move == Move.Land);
            Row(a, y + 56, "J in air", "Air attack", move == Move.AirAttack);
            Row(a, y + 84, "X", "Hit stagger", move == Move.Stagger);
            Row(a, y + 112, "Z", "Death & respawn", move == Move.Death);
            Row(b, y, "J / Space", "Jab  ·  hold for combo", move == Move.Jab);
            Row(b, y + 28, "LMB", "Mouse attack");
            Row(b, y + 56, "K", "Cross", move == Move.Cross);
            Row(b, y + 84, "L", "High kick", move == Move.Kick);
            Row(b, y + 112, "F", "Reactive block", move == Move.Block);
            bool teleport = move == Move.TeleportOut || move == Move.TeleportIn;
            Row(c, y, "Q", "Teleport forward", teleport);
            Row(c, y + 28, "RMB", "Teleport to cursor", teleport);
            Row(c, y + 56, "E", "Time freeze", move == Move.Freeze);
            Row(c, y + 84, "R", "Connection strike", move == Move.Strike);
            Row(c, y + 112, "Hold C", "Heal", move == Move.Heal);
            GUI.matrix = oldMatrix;
            GUI.color = oldColor;
        }
    }
}
