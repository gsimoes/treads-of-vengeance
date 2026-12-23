using System;
using System.IO;
using ThreadsOfVengeance.Core;
using ThreadsOfVengeance.Enemies;
using ThreadsOfVengeance.Player;
using ThreadsOfVengeance.UI;
using ThreadsOfVengeance.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace ThreadsOfVengeance.Editor
{
    // Builds the greybox fight scene from nothing, so an agent can make it without an open editor:
    //     python Tools/playtest.py edit ThreadsOfVengeance.Editor.GreyboxFightBuilder.Build
    // It replaces the scene. Tuned numbers are safe: configs are only created when missing.
    public static class GreyboxFightBuilder
    {
        private const string Root = "Assets/_Project/";
        private const string Scene = Root + "Scenes/AbandonedSector_Greybox.unity";
        private const string LitMaterial = "a97c105638bdf8b4a8650670310a4cd3";
        private const int Ground = 6, PlayerLayer = 7, EnemyLayer = 8;

        private static readonly Color Slate = new Color(0.12f, 0.145f, 0.18f);
        private static readonly Color SlateEdge = new Color(0.45f, 0.53f, 0.6f);
        private static readonly Color Rust = new Color(0.33f, 0.22f, 0.19f);
        private static readonly Color Far = new Color(0.25f, 0.305f, 0.37f);
        private static readonly Color Mid = new Color(0.205f, 0.25f, 0.31f);
        private static readonly Color Amber = new Color(1f, 0.62f, 0.15f);
        private static readonly Color Cyan = new Color(0.17f, 0.93f, 1f);
        private static readonly Color Crimson = new Color(0.86f, 0.2f, 0.27f);
        private static readonly Color Ink = new Color(0.04f, 0.06f, 0.1f, 0.88f);

        private static Sprite square, shadow;
        private static Material lit;
        private static Font font;

        [MenuItem("Threads of Vengeance/Rebuild greybox fight scene")]
        private static void BuildFromMenu()
        {
            if (EditorUtility.DisplayDialog("Rebuild the greybox fight?",
                    "This replaces " + Scene + ", including any changes made to it by hand.", "Rebuild", "Cancel")
                && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) Build();
        }

        public static void Build()
        {
            foreach (string folder in new[] { "Animations", "ScriptableObjects", "Art/Greybox", "Settings" })
                Directory.CreateDirectory(Root + folder);
            AssetDatabase.Refresh();
            NameLayers();

            // First, because opening a scene unloads every asset nothing refers to yet.
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            (SpriteClips renClips, SpriteClips enforcerClips) = GatherSprites();
            var renConfig = Config<PlayerConfig>("Ren");
            var enforcerConfig = Config<StreetEnforcerConfig>("StreetEnforcer");

            square = Square();
            shadow = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "Art/Preview/FootShadow.png");
            lit = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(LitMaterial));
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            Room();
            Lights();

            PlayerController ren = Ren(renClips, renConfig);
            StreetEnforcer enforcer = Enforcer(enforcerClips, enforcerConfig, ren);
            var room = new GameObject("Fight room").AddComponent<FightRoom>();
            Set(room, ("player", ren), ("enforcer", enforcer));
            Camera camera = View(ren.transform);
            Hud(camera, ren, enforcer, room);
            Prompt(ren);

            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), Scene);
            AssetDatabase.SaveAssets();
        }

        // Slices new or changed sheets and updates both characters' clips. Leaves the scene alone:
        //     python Tools/playtest.py edit ThreadsOfVengeance.Editor.GreyboxFightBuilder.UpdateSprites
        public static void UpdateSprites()
        {
            GatherSprites();
            AssetDatabase.SaveAssets();
        }

        // Puts both configs back to the numbers in PlayerConfig.cs and StreetEnforcerConfig.cs.
        public static void ResetTuning()
        {
            Reset(Config<PlayerConfig>("Ren"));
            Reset(Config<StreetEnforcerConfig>("StreetEnforcer"));
            AssetDatabase.SaveAssets();
        }

        private static void Reset<T>(T config) where T : ScriptableObject
        {
            var fresh = ScriptableObject.CreateInstance<T>();
            fresh.name = config.name;
            EditorUtility.CopySerialized(fresh, config);
            EditorUtility.SetDirty(config);
            Object.DestroyImmediate(fresh);
        }

        private static (SpriteClips ren, SpriteClips enforcer) GatherSprites()
        {
            const string art = Root + "Art/Characters/";
            CharacterSheets.Slice(art + "Enforcer", "enforcer");
            // Ren's older sheets were sliced by hand and other scenes point at those frames, so only add to them.
            CharacterSheets.Slice(art + "Ren", "ren", onlyNew: true);
            return (CharacterSheets.Gather(art + "Ren", "ren", Root + "Animations/Ren.asset", "idle", "run", "jump_fall", "heal_channel"),
                CharacterSheets.Gather(art + "Enforcer", "enforcer", Root + "Animations/StreetEnforcer.asset", "idle", "walk"));
        }

        private static void Room()
        {
            var room = new GameObject("Abandoned Sector (greybox)").transform;
            // Solid. The enforcer cannot jump, so the middle of the floor is clear.
            Block(room, "Floor", -11f, -2f, 22f, 2f, Slate, true);
            Block(room, "Left wall", -11f, 0f, 2f, 7f, Slate, true);
            Block(room, "Right wall", 9f, 0f, 2f, 7f, Slate, true);
            Block(room, "Loading dock", -9f, 0f, 2.6f, 1.1f, Rust, true);
            Block(room, "Fallen overpass slab", 4.6f, 1.65f, 3f, 0.3f, Rust, true);

            // Scenery.
            float[] towers = { -9.5f, 2.6f, 5.2f, -6.2f, 1.9f, 3.7f, -3.4f, 3.1f, 6.1f, 0.5f, 2.2f, 4.4f, 3.4f, 2.9f, 5.6f, 7f, 2.4f, 3.9f };
            for (int i = 0; i < towers.Length; i += 3)
                Block(room, "Far block", towers[i], 0f, towers[i + 1], towers[i + 2], Far, false, -20);
            Block(room, "Broken overpass", -9f, 4.1f, 8.2f, 0.45f, Mid, false, -15);
            Block(room, "Overpass pillar", -5.6f, 0f, 0.7f, 4.1f, Mid, false, -15);
            Block(room, "Shuttered shop", 0.4f, 0f, 3.4f, 2.5f, Mid, false, -15);
            for (int i = 0; i < 6; i++) Block(room, "Shutter", 0.7f, 0.25f + i * 0.3f, 2.8f, 0.04f, Slate, false, -14);
            Block(room, "Dying neon sign", 0.9f, 2.7f, 1.5f, 0.32f, new Color(0.95f, 0.45f, 0.25f), false, -14);
            Block(room, "Pipe", 7.9f, 0f, 0.22f, 7f, Mid, false, -15);
        }

        private static void Block(Transform parent, string name, float x, float y, float width, float height, Color color, bool solid, int order = -5)
        {
            var block = new GameObject(name);
            block.transform.SetParent(parent, false);
            block.transform.position = new Vector3(x + width / 2f, y + height / 2f);
            Paint(block, new Vector2(width, height), color, order);
            if (!solid) return;
            block.layer = Ground;
            block.AddComponent<BoxCollider2D>().size = new Vector2(width, height);
            var edge = new GameObject("Top edge");
            edge.transform.SetParent(block.transform, false);
            edge.transform.localPosition = new Vector3(0f, height / 2f - 0.03f);
            Paint(edge, new Vector2(width, 0.06f), SlateEdge, order + 1);
        }

        private static void Paint(GameObject target, Vector2 size, Color color, int order)
        {
            var paint = target.AddComponent<SpriteRenderer>();
            paint.sprite = square;
            paint.sharedMaterial = lit;
            paint.drawMode = SpriteDrawMode.Sliced;
            paint.size = size;
            paint.color = color;
            paint.sortingOrder = order;
        }

        private static void Lights()
        {
            Light("Overcast sky", Light2D.LightType.Global, Vector3.zero, new Color(0.82f, 0.9f, 1f), 0.95f, 0f);
            Light("Neon glow", Light2D.LightType.Point, new Vector3(1.65f, 2.6f), new Color(1f, 0.55f, 0.3f), 0.9f, 4.5f);
            Light("Street shaft", Light2D.LightType.Point, new Vector3(-4f, 4f), new Color(0.55f, 0.8f, 1f), 0.6f, 6f);
        }

        private static void Light(string name, Light2D.LightType type, Vector3 at, Color color, float intensity, float radius)
        {
            var light = new GameObject(name).AddComponent<Light2D>();
            light.transform.position = at;
            light.lightType = type;
            light.color = color;
            light.intensity = intensity;
            if (type == Light2D.LightType.Point)
            {
                light.pointLightInnerRadius = 0.3f;
                light.pointLightOuterRadius = radius;
            }
            var data = new SerializedObject(light);
            SerializedProperty layers = data.FindProperty("m_ApplyToSortingLayers");
            layers.arraySize = 1;
            layers.GetArrayElementAtIndex(0).intValue = 0;
            if (type == Light2D.LightType.Point)
                data.FindProperty("m_NormalMapQuality").intValue = (int)Light2D.NormalMapQuality.Accurate;
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        private static PlayerController Ren(SpriteClips clips, PlayerConfig config)
        {
            GameObject body = Character("Ren", PlayerLayer, -3f, clips, 5);
            var ren = body.AddComponent<PlayerController>();
            Set(body.GetComponent<PlayerMovement>(), ("config", config));
            Set(body.GetComponent<PlayerHealth>(), ("config", config));
            Set(body.GetComponent<PlayerReactiveBlock>(), ("config", config));
            Set(body.GetComponent<PlayerCombat>(), ("config", config), ("targets", 1 << EnemyLayer));
            return ren;
        }

        private static StreetEnforcer Enforcer(SpriteClips clips, StreetEnforcerConfig config, PlayerController ren)
        {
            GameObject body = Character("Street Enforcer", EnemyLayer, 3f, clips, 4);
            body.GetComponent<SpriteRenderer>().flipX = true;
            var enforcer = body.AddComponent<StreetEnforcer>();
            Set(enforcer, ("config", config), ("target", ren), ("targets", 1 << PlayerLayer));
            return enforcer;
        }

        private static GameObject Character(string name, int layer, float x, SpriteClips clips, int order)
        {
            var body = new GameObject(name) { layer = layer };
            body.transform.position = new Vector3(x, 0f);
            var sprite = body.AddComponent<SpriteRenderer>();
            sprite.sprite = clips.Find("idle").frames[0];
            sprite.sharedMaterial = lit;
            sprite.sortingOrder = order;
            Set(body.AddComponent<SpriteAnimator>(), ("clips", clips));

            var physics = body.AddComponent<Rigidbody2D>();
            physics.gravityScale = 0f;
            physics.freezeRotation = true;
            physics.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            physics.interpolation = RigidbodyInterpolation2D.Interpolate;
            physics.sleepMode = RigidbodySleepMode2D.NeverSleep;
            // Fighters pass through each other: touching an enemy neither hurts nor blocks.
            physics.excludeLayers = 1 << PlayerLayer | 1 << EnemyLayer;
            var shape = body.AddComponent<BoxCollider2D>();
            shape.size = new Vector2(0.38f, 1.38f);
            shape.offset = new Vector2(0f, 0.69f);
            shape.sharedMaterial = Slippery();
            Set(body.AddComponent<CharacterMotor>(), ("ground", 1 << Ground));

            var foot = new GameObject("Foot shadow");
            foot.transform.SetParent(body.transform, false);
            foot.transform.localScale = new Vector3(0.76f, 1f, 1f);
            var shade = foot.AddComponent<SpriteRenderer>();
            shade.sprite = shadow;
            shade.sharedMaterial = lit;
            Set(foot.AddComponent<FootShadow>(), ("ground", 1 << Ground));
            return body;
        }

        private static Camera View(Transform target)
        {
            var holder = new GameObject("Main Camera") { tag = "MainCamera" };
            holder.transform.position = new Vector3(-3f, 1.5f, -10f);
            var camera = holder.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 2.8f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.31f, 0.37f, 0.44f);
            holder.AddComponent<AudioListener>();
            holder.AddComponent<UniversalAdditionalCameraData>();
            Set(holder.AddComponent<RoomCamera>(), ("target", target), ("room", new Rect(-10f, -1.2f, 20f, 7.6f)));
            return camera;
        }

        private static void Hud(Camera camera, PlayerController ren, StreetEnforcer enforcer, FightRoom room)
        {
            var holder = new GameObject("HUD");
            var canvas = holder.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 5f;
            canvas.sortingOrder = 100;
            var scaler = holder.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f;

            Vector2 left = new Vector2(0f, 1f), right = new Vector2(1f, 1f), low = new Vector2(0.5f, 0f);
            Label(holder.transform, "REN", left, new Vector2(48f, -32f), new Vector2(400f, 36f), 26, TextAnchor.MiddleLeft);
            RectTransform health = Bar(holder.transform, "Health", left, new Vector2(48f, -74f), new Vector2(480f, 28f), Crimson);
            RectTransform reserve = Bar(holder.transform, "Reserve", left, new Vector2(48f, -110f), new Vector2(360f, 16f), Cyan);
            Label(holder.transform, "STREET ENFORCER", right, new Vector2(-48f, -32f), new Vector2(400f, 36f), 26, TextAnchor.MiddleRight);
            RectTransform enemy = Bar(holder.transform, "Enforcer health", right, new Vector2(-48f, -74f), new Vector2(480f, 28f), Amber);
            Text message = Label(holder.transform, "", new Vector2(0.5f, 1f), new Vector2(0f, -170f), new Vector2(900f, 130f), 44, TextAnchor.MiddleCenter);
            message.name = "Message";
            Label(holder.transform, "A/D run    W jump    J, Space or click attack    S + attack in the air dive    hold C heal    Q/E/R/F block when asked    Backspace restart",
                low, new Vector2(0f, 26f), new Vector2(1700f, 40f), 24, TextAnchor.MiddleCenter);
            Set(holder.AddComponent<FightHud>(), ("player", ren), ("enforcer", enforcer), ("room", room),
                ("health", health), ("reserve", reserve), ("enemyHealth", enemy), ("message", message));
        }

        private static void Prompt(PlayerController ren)
        {
            var holder = new GameObject("Block prompt");
            var canvas = holder.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 50;
            // 100 canvas pixels to a world unit.
            var area = (RectTransform)holder.transform;
            area.sizeDelta = new Vector2(100f, 100f);
            area.localScale = Vector3.one * 0.01f;
            area.position = new Vector3(-3f, 1.95f);

            Vector2 middle = new Vector2(0.5f, 0.5f);
            RectTransform content = Rect(new GameObject("Content"), holder.transform, middle, Vector2.zero, new Vector2(100f, 100f));
            Image frame = Panel(content, "Closing frame", middle, Vector2.zero, new Vector2(48f, 48f), Amber);
            Panel(content, "Key", middle, Vector2.zero, new Vector2(40f, 40f), new Color(Ink.r, Ink.g, Ink.b, 1f));
            Text key = Label(content, "F", middle, Vector2.zero, new Vector2(40f, 40f), 28, TextAnchor.MiddleCenter);
            content.gameObject.SetActive(false);
            Set(holder.AddComponent<BlockPromptView>(), ("player", ren), ("content", content.gameObject),
                ("frame", frame.rectTransform), ("frameImage", frame), ("key", key));
        }

        private static RectTransform Bar(Transform parent, string name, Vector2 corner, Vector2 at, Vector2 size, Color color)
        {
            Image back = Panel(parent, name, corner, at, size, Ink);
            var fill = new GameObject("Fill").AddComponent<Image>();
            fill.color = color;
            var area = fill.rectTransform;
            area.SetParent(back.transform, false);
            area.anchorMin = Vector2.zero;
            area.anchorMax = Vector2.one;
            area.offsetMin = area.offsetMax = Vector2.zero;
            return area;
        }

        private static Image Panel(Transform parent, string name, Vector2 anchor, Vector2 at, Vector2 size, Color color)
        {
            var image = new GameObject(name).AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            Rect(image.gameObject, parent, anchor, at, size);
            return image;
        }

        private static Text Label(Transform parent, string words, Vector2 anchor, Vector2 at, Vector2 size, int points, TextAnchor align)
        {
            var text = new GameObject(words.Length > 0 ? words.Split(' ')[0] + " label" : "Label").AddComponent<Text>();
            text.font = font;
            text.fontSize = points;
            text.fontStyle = FontStyle.Bold;
            text.alignment = align;
            text.color = new Color(0.92f, 0.95f, 0.98f);
            text.text = words;
            text.raycastTarget = false;
            Rect(text.gameObject, parent, anchor, at, size);
            return text;
        }

        private static RectTransform Rect(GameObject target, Transform parent, Vector2 anchor, Vector2 at, Vector2 size)
        {
            RectTransform area = target.TryGetComponent(out RectTransform has) ? has : target.AddComponent<RectTransform>();
            area.SetParent(parent, false);
            area.anchorMin = area.anchorMax = area.pivot = anchor;
            area.anchoredPosition = at;
            area.sizeDelta = size;
            return area;
        }

        private static T Config<T>(string name) where T : ScriptableObject
        {
            string path = Root + "ScriptableObjects/" + name + "Config.asset";
            var config = AssetDatabase.LoadAssetAtPath<T>(path);
            if (config != null) return config;
            config = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(config, path);
            return config;
        }

        private static PhysicsMaterial2D Slippery()
        {
            const string path = Root + "Settings/Slippery.physicsMaterial2D";
            var material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
            if (material != null) return material;
            material = new PhysicsMaterial2D { friction = 0f, bounciness = 0f };
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static Sprite Square()
        {
            const string path = Root + "Art/Greybox/Square.png";
            if (!File.Exists(path))
            {
                var white = new Texture2D(4, 4, TextureFormat.RGBA32, false);
                var pixels = new Color32[16];
                Array.Fill(pixels, new Color32(255, 255, 255, 255));
                white.SetPixels32(pixels);
                File.WriteAllBytes(path, white.EncodeToPNG());
                Object.DestroyImmediate(white);
                AssetDatabase.ImportAsset(path);
            }
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 4f;
            importer.mipmapEnabled = false;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static void NameLayers()
        {
            var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty layers = tags.FindProperty("layers");
            foreach ((int index, string name) in new[] { (Ground, "Ground"), (PlayerLayer, "Player"), (EnemyLayer, "Enemy") })
            {
                SerializedProperty layer = layers.GetArrayElementAtIndex(index);
                if (layer.stringValue != "" && layer.stringValue != name)
                    throw new InvalidOperationException($"layer {index} is already '{layer.stringValue}'");
                layer.stringValue = name;
            }
            tags.ApplyModifiedPropertiesWithoutUndo();
        }

        // Fills private [SerializeField] fields, and fails loudly when one has been renamed.
        private static void Set(Object target, params (string field, object value)[] values)
        {
            var data = new SerializedObject(target);
            foreach ((string field, object value) in values)
            {
                SerializedProperty property = data.FindProperty(field)
                    ?? throw new InvalidOperationException($"{target.GetType().Name} has no field '{field}'");
                if (value is int number) property.intValue = number;
                else if (value is Rect rect) property.rectValue = rect;
                else
                {
                    property.objectReferenceValue = (Object)value;
                    if (property.objectReferenceValue == null)
                        throw new InvalidOperationException($"{target.GetType().Name}.{field} was given nothing, or the wrong type");
                }
            }
            data.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
