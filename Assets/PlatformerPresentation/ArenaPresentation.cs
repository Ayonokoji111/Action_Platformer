using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ActionPlatformer.Presentation
{
    public sealed class ArenaPresentation : MonoBehaviour
    {
        private const string ScenePath = "Assets/Assetszs.unity";
        private static readonly FieldInfo Current = typeof(Entity).GetField("currentHealth", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo Maximum = typeof(Entity).GetField("maxHealth", BindingFlags.Instance | BindingFlags.NonPublic);
        private Entity player;
        private Enemy skeleton;
        private Camera sceneCamera;
        private Sprite forest;
        private Transform backdrop;
        private GUIStyle label;
        private GUIStyle resultStyle;
        private string result;
        private float previousTimeScale;
        private Sprite groundSprite;
        private Collider2D playerBody;
        private Collider2D skeletonBody;
        private static readonly Color PlayerColor = new Color32(103, 228, 181, 255);
        private static readonly Color EnemyColor = new Color32(250, 154, 114, 255);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Listen()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.path != ScenePath && scene.path != "Assets/AssetsF.unity") return;
            var host = new GameObject("Arena presentation");
            SceneManager.MoveGameObjectToScene(host, scene);
            var presentation = host.AddComponent<ArenaPresentation>();
            foreach (var root in scene.GetRootGameObjects())
            {
                if (root.name == "Player") presentation.player = root.GetComponent<Entity>();
                if (root.name == "Enemy") presentation.skeleton = root.GetComponent<Enemy>();
                if (root.name == "Platform") presentation.DressGround(root);
                if (root.CompareTag("MainCamera")) presentation.sceneCamera = root.GetComponent<Camera>();
            }
            if (presentation.player) presentation.playerBody = presentation.player.GetComponent<Collider2D>();
            if (presentation.skeleton) presentation.skeletonBody = presentation.skeleton.GetComponent<Collider2D>();
            presentation.CreateBackdrop();
        }

        private void DressGround(GameObject platform)
        {
            var box = platform.GetComponent<BoxCollider2D>();
            var original = platform.GetComponent<SpriteRenderer>();
            var texture = Resources.Load<Texture2D>("PlatformerPresentation/ForestFloor");
            if (!box || !original || !texture) return;
            groundSprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 1), 32, 0, SpriteMeshType.FullRect);
            var surface = new GameObject("Mossy forest floor");
            surface.transform.SetParent(platform.transform, false);
            surface.transform.localPosition = new Vector3(box.offset.x, box.offset.y + box.size.y / 2, 0);
            float width = box.bounds.size.x;
            float height = width * texture.height / texture.width;
            surface.transform.localScale = new Vector3(box.size.x / groundSprite.bounds.size.x,
                height / (groundSprite.bounds.size.y * Mathf.Abs(platform.transform.lossyScale.y)), 1);
            var renderer = surface.AddComponent<SpriteRenderer>();
            renderer.sprite = groundSprite;
            renderer.sortingLayerID = original.sortingLayerID;
            renderer.sortingOrder = original.sortingOrder;
            original.forceRenderingOff = true;
        }

        private void CreateBackdrop()
        {
            var texture = Resources.Load<Texture2D>("PlatformerPresentation/Forest");
            if (!texture || !sceneCamera) return;
            forest = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect);
            var layer = new GameObject("Forest backdrop");
            backdrop = layer.transform;
            backdrop.SetParent(transform, false);
            var renderer = layer.AddComponent<SpriteRenderer>();
            renderer.sprite = forest;
            renderer.sortingOrder = -30000;
            LateUpdate();
        }

        private void LateUpdate()
        {
            if (result == null && player && skeleton)
            {
                bool playerLost = (int)Current.GetValue(player) <= 0;
                bool skeletonLost = (int)Current.GetValue(skeleton) <= 0;
                if (playerLost || skeletonLost)
                {
                    result = playerLost && skeletonLost ? "Draw" : playerLost ? "Skeleton wins!" : "Player wins!";
                    player.enabled = false;
                    skeleton.enabled = false;
                    previousTimeScale = Time.timeScale;
                    Time.timeScale = 0f;
                }
            }
            if (!backdrop || !sceneCamera) return;
            var cam = sceneCamera.transform;
            float height = sceneCamera.orthographicSize * 2;
            float scale = Mathf.Max(height / forest.bounds.size.y, height * sceneCamera.aspect / forest.bounds.size.x);
            backdrop.rotation = cam.rotation;
            float extraHeight = forest.bounds.size.y * scale - height;
            backdrop.position = cam.position + cam.forward * 20 + cam.up * extraHeight * 0.35f;
            backdrop.localScale = Vector3.one * scale;
        }

        private void OnDestroy()
        {
            if (result != null) Time.timeScale = previousTimeScale;
            if (forest) Destroy(forest);
            if (groundSprite) Destroy(groundSprite);
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || !sceneCamera || Current == null || Maximum == null) return;
            if (label == null)
            {
                label = new GUIStyle(GUI.skin.label) { fontSize = 10, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
                label.normal.textColor = Color.white;
            }
            float scale = Mathf.Min(Screen.width / 720f, Screen.height / 450f);
            if (scale <= 0) return;
            Rect playerBar = HeadBar(playerBody, scale);
            Rect skeletonBar = HeadBar(skeletonBody, scale);
            if (playerBar.Overlaps(skeletonBar))
                skeletonBar.y = Mathf.Min(playerBar.y, skeletonBar.y) - skeletonBar.height - 2;
            var previous = GUI.matrix;
            var color = GUI.color;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
            DrawHealth(player, playerBar, PlayerColor);
            DrawHealth(skeleton, skeletonBar, EnemyColor);
            if (result != null)
            {
                resultStyle ??= new GUIStyle(label) { fontSize = 24 };
                float x = (Screen.width / scale - 208) / 2;
                float y = Screen.height / scale * 0.19f;
                Fill(x, y, 208, 44, new Color32(16, 25, 33, 245));
                Fill(x, y + 42, 208, 2, new Color32(195, 172, 111, 255));
                GUI.color = Color.white;
                GUI.Label(new Rect(x, y, 208, 42), result, resultStyle);
            }
            GUI.color = color;
            GUI.matrix = previous;
        }

        private Rect HeadBar(Collider2D body, float scale)
        {
            if (!body || !body.enabled) return Rect.zero;
            Bounds b = body.bounds;
            Vector3 head = sceneCamera.WorldToScreenPoint(new Vector3(b.center.x, b.max.y + 0.16f, b.center.z));
            if (head.z <= 0) return Rect.zero;
            return new Rect(Mathf.Round(head.x / scale - 28),
                Mathf.Round((Screen.height - head.y) / scale - 19), 56, 19);
        }

        private void DrawHealth(Entity actor, Rect rect, Color accent)
        {
            if (!actor || rect.width <= 0) return;
            int max = (int)Maximum.GetValue(actor);
            if (max <= 0) return;
            int hp = Mathf.Clamp((int)Current.GetValue(actor), 0, max);
            float x = rect.x, y = rect.y;
            Fill(x, y, rect.width, rect.height, new Color32(16, 25, 33, 230));
            Fill(x + 3, y + 13, 50, 4, new Color32(61, 68, 70, 255));
            Fill(x + 3, y + 13, 50f * hp / max, 4, accent);
            GUI.color = Color.white;
            GUI.Label(new Rect(x, y, rect.width, 13), hp + " / " + max, label);
        }

        private static void Fill(float x, float y, float w, float h, Color color)
        {
            if (w <= 0) return;
            GUI.color = color;
            GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture);
        }
    }
}
