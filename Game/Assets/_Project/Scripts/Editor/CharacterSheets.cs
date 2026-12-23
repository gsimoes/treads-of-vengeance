using System.Collections.Generic;
using System.IO;
using System.Linq;
using ThreadsOfVengeance.Core;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace ThreadsOfVengeance.Editor
{
    // Turns the sheets Tools/render_sprites.py exports into sliced sprites, with the settings in
    // Design/Concepts/art-sprite-pipeline.md, and gathers them into a character's SpriteClips.
    public static class CharacterSheets
    {
        private const int Cell = 512;
        private const float PixelsPerUnit = 256f;
        private const int WidestSheet = 16384;
        private static readonly Vector2 Feet = new Vector2(0.5f, 24f / Cell);

        // Slices every sheet named prefix_clip.png in the folder and binds its prefix_clip_n.png normal map.
        public static void Slice(string folder, string prefix, bool onlyNew = false)
        {
            foreach (string sheet in Sheets(folder, prefix))
            {
                if (onlyNew && ((TextureImporter)AssetImporter.GetAtPath(sheet)).spritePixelsPerUnit == PixelsPerUnit) continue;
                string normals = sheet.Replace(".png", "_n.png");
                ImportNormals(normals);
                ImportSheet(sheet, AssetDatabase.LoadAssetAtPath<Texture2D>(normals));
            }
        }

        public static SpriteClips Gather(string folder, string prefix, string asset, params string[] looping)
        {
            var clips = AssetDatabase.LoadAssetAtPath<SpriteClips>(asset);
            if (clips == null)
            {
                clips = ScriptableObject.CreateInstance<SpriteClips>();
                AssetDatabase.CreateAsset(clips, asset);
            }

            string[] sheets = Sheets(folder, prefix).ToArray();
            var data = new SerializedObject(clips);
            SerializedProperty list = data.FindProperty("clips");
            list.arraySize = sheets.Length;
            for (int i = 0; i < sheets.Length; i++)
            {
                string name = Path.GetFileNameWithoutExtension(sheets[i]).Substring(prefix.Length + 1);
                // Frames are numbered, so sort them as numbers: 10 comes after 9.
                Sprite[] frames = AssetDatabase.LoadAllAssetsAtPath(sheets[i]).OfType<Sprite>()
                    .OrderBy(s => int.Parse(s.name.Substring(s.name.LastIndexOf('_') + 1))).ToArray();
                if (frames.Length == 0) throw new InvalidDataException($"{sheets[i]} has no sprites");
                SerializedProperty clip = list.GetArrayElementAtIndex(i);
                clip.FindPropertyRelative("name").stringValue = name;
                clip.FindPropertyRelative("loop").boolValue = looping.Contains(name);
                SerializedProperty slots = clip.FindPropertyRelative("frames");
                slots.arraySize = frames.Length;
                for (int f = 0; f < frames.Length; f++) slots.GetArrayElementAtIndex(f).objectReferenceValue = frames[f];
            }
            data.ApplyModifiedPropertiesWithoutUndo();
            return clips;
        }

        private static IEnumerable<string> Sheets(string folder, string prefix) =>
            Directory.GetFiles(folder, prefix + "_*.png").Select(f => f.Replace('\\', '/'))
                .Where(f => !f.EndsWith("_n.png")).OrderBy(f => f, System.StringComparer.Ordinal);

        private static void ImportNormals(string path)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = false;
            importer.alphaIsTransparency = false;
            Common(importer);
            importer.SaveAndReimport();
        }

        private static void ImportSheet(string path, Texture2D normals)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            Common(importer);
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.secondarySpriteTextures = new[] { new SecondarySpriteTexture { name = "_NormalMap", texture = normals } };

            importer.GetSourceTextureWidthAndHeight(out int width, out int height);
            if (height != Cell || width % Cell != 0) throw new InvalidDataException($"{path} is {width}x{height}, not a strip of {Cell} px cells");

            var factory = new SpriteDataProviderFactories();
            factory.Init();
            ISpriteEditorDataProvider provider = factory.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();
            // Keep the ids of frames already sliced, so nothing that points at them breaks.
            Dictionary<string, GUID> known = provider.GetSpriteRects().ToDictionary(r => r.name, r => r.spriteID);
            string sheet = Path.GetFileNameWithoutExtension(path);
            SpriteRect[] cells = Enumerable.Range(0, width / Cell).Select(i => new SpriteRect
            {
                name = $"{sheet}_{i}",
                rect = new Rect(i * Cell, 0, Cell, Cell),
                alignment = SpriteAlignment.Custom,
                pivot = Feet,
                spriteID = known.TryGetValue($"{sheet}_{i}", out GUID id) ? id : GUID.Generate()
            }).ToArray();
            provider.SetSpriteRects(cells);
            provider.GetDataProvider<ISpriteNameFileIdDataProvider>()
                .SetNameFileIdPairs(cells.Select(c => new SpriteNameFileIdPair(c.name, c.spriteID)));
            provider.Apply();
            importer.SaveAndReimport();
        }

        private static void Common(TextureImporter importer)
        {
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            TextureImporterPlatformSettings platform = importer.GetDefaultPlatformTextureSettings();
            platform.maxTextureSize = WidestSheet;
            platform.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SetPlatformTextureSettings(platform);
        }
    }
}
