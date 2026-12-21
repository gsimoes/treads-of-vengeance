using System.Globalization;
using System.Text;

namespace ThreadsOfVengeance.Playtest
{
    // One line of a timeline. JsonUtility cannot write keys that are only known while playing.
    internal sealed class JsonLine
    {
        private readonly StringBuilder text = new StringBuilder("{");

        public JsonLine Add(string key, string value)
        {
            Key(key);
            Quote(value ?? "");
            return this;
        }

        public JsonLine Add(string key, float value)
        {
            Key(key);
            text.Append(value.ToString("0.####", CultureInfo.InvariantCulture));
            return this;
        }

        public JsonLine Add(string key, bool value)
        {
            Key(key);
            text.Append(value ? "true" : "false");
            return this;
        }

        public override string ToString() => text.ToString() + "}";

        private void Key(string key)
        {
            if (text.Length > 1) text.Append(',');
            Quote(key);
            text.Append(':');
        }

        private void Quote(string value)
        {
            text.Append('"');
            foreach (char c in value)
            {
                switch (c)
                {
                    case '"': text.Append("\\\""); break;
                    case '\\': text.Append("\\\\"); break;
                    case '\n': text.Append("\\n"); break;
                    case '\r': text.Append("\\r"); break;
                    case '\t': text.Append("\\t"); break;
                    default:
                        if (c < ' ') text.Append("\\u").Append(((int)c).ToString("x4"));
                        else text.Append(c);
                        break;
                }
            }
            text.Append('"');
        }
    }
}
