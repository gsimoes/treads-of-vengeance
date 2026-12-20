using System.IO;
using UnityEngine;

namespace ThreadsOfVengeance.Playtest
{
    // A still of what the main camera sees, for an agent to look at. Works with no window open.
    // IMGUI overlays such as the preview's control guide are not part of a camera's picture.
    internal static class Snapshot
    {
        private const int Width = 960, Height = 540;

        // Returns what went wrong, or null.
        public static string Take(string file)
        {
            Camera camera = Camera.main;
            if (camera == null) return "no camera is tagged MainCamera";

            RenderTexture target = RenderTexture.GetTemporary(Width, Height, 24, RenderTextureFormat.ARGB32);
            RenderTexture screen = camera.targetTexture, active = RenderTexture.active;
            var image = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            try
            {
                camera.targetTexture = target;
                camera.Render();
                RenderTexture.active = target;
                image.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
                image.Apply();
                Directory.CreateDirectory(Path.GetDirectoryName(file));
                File.WriteAllBytes(file, image.EncodeToPNG());
                return null;
            }
            finally
            {
                camera.targetTexture = screen;
                RenderTexture.active = active;
                RenderTexture.ReleaseTemporary(target);
                Object.Destroy(image);
            }
        }
    }
}
