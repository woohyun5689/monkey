using UnityEngine;

namespace PixelChainPlatformer
{
    [ExecuteAlways]
    public sealed class PixelLevelBuilder : MonoBehaviour
    {
        [Header("Level")]
        public PixelLevelData levelData;
        public PixelTileArtSet artSet;
        public bool buildOnStart = true;

        [Header("Colors")]
        public Color groundColor = new(0.45f, 0.31f, 0.24f);
        public Color hazardColor = new(0.84f, 0.18f, 0.29f);
        public Color hookColor = new(0.25f, 0.72f, 0.65f);
        public Color coinColor = new(0.90f, 0.71f, 0.30f);
        public Color startColor = new(0.54f, 0.70f, 1f);
        public Color goalColor = new(0.33f, 0.75f, 0.44f);

        private Transform generatedRoot;

        private void Start()
        {
            if (Application.isPlaying && buildOnStart)
            {
                BuildLevel();
            }
        }

        public void BuildLevel()
        {
            if (levelData == null)
            {
                levelData = ScriptableObject.CreateInstance<PixelLevelData>();
                levelData.ResetToSample();
            }

            ClearGenerated();
            generatedRoot = new GameObject("Generated Level").transform;
            generatedRoot.SetParent(transform, false);

            foreach (PixelTileEntry tile in levelData.tiles)
            {
                CreateTile(tile);
            }

            foreach (PixelObjectEntry levelObject in levelData.objects)
            {
                CreateObject(levelObject);
            }

            PixelPlatformerPlayer player = FindFirstObjectByType<PixelPlatformerPlayer>();
            if (player == null)
            {
                player = CreatePlayer();
            }

            player.levelBuilder = this;
            ApplyPlayerArt(player);
            player.ResetToStart();

            PixelCameraFollow follow = FindFirstObjectByType<PixelCameraFollow>();
            if (follow == null && Camera.main != null)
            {
                follow = Camera.main.gameObject.AddComponent<PixelCameraFollow>();
            }

            if (follow != null)
            {
                follow.target = player.transform;
            }
        }

        public void ClearGenerated()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Transform child = transform.GetChild(i);
                if (Application.isPlaying)
                {
                    Destroy(child.gameObject);
                }
                else
                {
                    DestroyImmediate(child.gameObject);
                }
            }
        }

        public Vector3 GetStartWorldPosition()
        {
            if (levelData == null)
            {
                return Vector3.zero;
            }

            PixelObjectEntry start = levelData.GetStart();
            return levelData.CellToWorldCenter(start.x, start.y) + Vector3.up * 0.12f;
        }

        private void CreateTile(PixelTileEntry tile)
        {
            Sprite sprite = tile.type == PixelTileType.Ground ? artSet != null ? artSet.Ground : null : artSet != null ? artSet.Hazard : null;
            GameObject tileObject = CreateSquare(tile.type.ToString(), levelData.CellToWorldCenter(tile.x, tile.y), Vector2.one, sprite);
            tileObject.transform.SetParent(generatedRoot, true);
            SpriteRenderer renderer = tileObject.GetComponent<SpriteRenderer>();
            renderer.color = sprite != null ? Color.white : tile.type == PixelTileType.Ground ? ResolveGroundColor() : ResolveHazardColor();

            BoxCollider2D collider = tileObject.AddComponent<BoxCollider2D>();
            collider.size = Vector2.one;

            if (tile.type == PixelTileType.Hazard)
            {
                collider.isTrigger = true;
                tileObject.AddComponent<PixelHazard>();
            }
        }

        private void CreateObject(PixelObjectEntry levelObject)
        {
            Vector3 position = levelData.CellToWorldCenter(levelObject.x, levelObject.y);
            switch (levelObject.type)
            {
                case PixelObjectType.Start:
                    CreateMarker("Start", position, ResolveStartColor(), new Vector2(0.34f, 0.84f), null, false, artSet != null ? artSet.Start : null);
                    break;
                case PixelObjectType.Goal:
                    CreateMarker("Goal", position, ResolveGoalColor(), new Vector2(0.48f, 0.9f), typeof(PixelGoal), false, artSet != null ? artSet.Goal : null);
                    break;
                case PixelObjectType.Hook:
                    GameObject hook = CreateMarker("Hook", position, ResolveHookColor(), Vector2.one, typeof(PixelHook), true, artSet != null ? artSet.Hook : null);
                    PixelHook pixelHook = hook.GetComponent<PixelHook>();
                    if (pixelHook != null)
                    {
                        pixelHook.climbable = HasVerticalHookNeighbor(levelObject);
                    }
                    break;
                case PixelObjectType.Coin:
                    CreateMarker("Coin", position, ResolveCoinColor(), new Vector2(0.34f, 0.34f), typeof(PixelCoin), false, artSet != null ? artSet.Coin : null);
                    break;
            }
        }

        private GameObject CreateMarker(string objectName, Vector3 position, Color color, Vector2 scale, System.Type markerType, bool solid = false, Sprite sprite = null)
        {
            GameObject marker = CreateSquare(objectName, position, scale, sprite);
            marker.transform.SetParent(generatedRoot, true);
            marker.GetComponent<SpriteRenderer>().color = sprite != null ? Color.white : color;

            if (markerType != null)
            {
                if (solid)
                {
                    BoxCollider2D collider = marker.AddComponent<BoxCollider2D>();
                    collider.isTrigger = false;
                    collider.size = Vector2.one;
                }
                else
                {
                    CircleCollider2D collider = marker.AddComponent<CircleCollider2D>();
                    collider.isTrigger = true;
                    collider.radius = 0.5f;
                }

                marker.AddComponent(markerType);
            }

            return marker;
        }

        private bool HasVerticalHookNeighbor(PixelObjectEntry hook)
        {
            foreach (PixelObjectEntry item in levelData.objects)
            {
                if (item.type != PixelObjectType.Hook || item.x != hook.x)
                {
                    continue;
                }

                if (Mathf.Abs(item.y - hook.y) == 1)
                {
                    return true;
                }
            }

            return false;
        }

        private PixelPlatformerPlayer CreatePlayer()
        {
            GameObject playerObject = new("Player");
            playerObject.AddComponent<Rigidbody2D>();
            playerObject.AddComponent<BoxCollider2D>();
            return playerObject.AddComponent<PixelPlatformerPlayer>();
        }

        private void ApplyPlayerArt(PixelPlatformerPlayer player)
        {
            if (player == null)
            {
                return;
            }

            player.transform.localScale = Vector3.one;

            SpriteRenderer renderer = player.GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                renderer.enabled = false;
            }

            Transform visual = player.transform.Find("Player Visual");
            if (visual == null)
            {
                visual = new GameObject("Player Visual").transform;
                visual.SetParent(player.transform, false);
            }

            SpriteRenderer visualRenderer = visual.GetComponent<SpriteRenderer>();
            if (visualRenderer == null)
            {
                visualRenderer = visual.gameObject.AddComponent<SpriteRenderer>();
            }

            Sprite sprite = artSet != null ? artSet.Player : null;
            visualRenderer.sprite = sprite != null ? sprite : PixelSpriteFactory.WhiteTileSprite;
            visualRenderer.color = sprite != null ? Color.white : ResolvePlayerColor();
            visualRenderer.sortingOrder = PixelImageFolderForeground.ForegroundSortingOrder;
            visual.localPosition = Vector3.zero;
            ApplySpriteWorldSize(visualRenderer, ResolvePlayerVisualSize());
            player.ConfigureCollider(ResolvePlayerColliderSize());
        }

        private static GameObject CreateSquare(string objectName, Vector3 position, Vector2 scale, Sprite sprite = null)
        {
            GameObject item = new(objectName);
            item.transform.position = position;
            item.transform.localScale = new Vector3(scale.x, scale.y, 1f);
            SpriteRenderer renderer = item.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite != null ? sprite : PixelSpriteFactory.WhiteTileSprite;
            return item;
        }

        private Color ResolveGroundColor() => artSet != null ? artSet.groundColor : groundColor;
        private Color ResolveHazardColor() => artSet != null ? artSet.hazardColor : hazardColor;
        private Color ResolveHookColor() => artSet != null ? artSet.hookColor : hookColor;
        private Color ResolveCoinColor() => artSet != null ? artSet.coinColor : coinColor;
        private Color ResolveStartColor() => artSet != null ? artSet.startColor : startColor;
        private Color ResolveGoalColor() => artSet != null ? artSet.goalColor : goalColor;
        private Color ResolvePlayerColor() => artSet != null ? artSet.playerColor : Color.white;
        private Vector2 ResolvePlayerVisualSize() => artSet != null ? artSet.playerVisualSize : new Vector2(0.8f, 1.0f);
        private Vector2 ResolvePlayerColliderSize() => artSet != null ? artSet.playerColliderSize : new Vector2(0.56f, 0.92f);

        private static void ApplySpriteWorldSize(SpriteRenderer renderer, Vector2 targetSize)
        {
            if (renderer == null || renderer.sprite == null)
            {
                return;
            }

            Vector2 spriteSize = renderer.sprite.bounds.size;
            float x = spriteSize.x > 0f ? targetSize.x / spriteSize.x : 1f;
            float y = spriteSize.y > 0f ? targetSize.y / spriteSize.y : 1f;
            renderer.transform.localScale = new Vector3(Mathf.Max(0.01f, x), Mathf.Max(0.01f, y), 1f);
        }
    }

    public sealed class PixelHook : MonoBehaviour
    {
        public bool climbable;
    }

    public sealed class PixelCoin : MonoBehaviour
    {
    }

    public sealed class PixelGoal : MonoBehaviour
    {
    }

    public sealed class PixelHazard : MonoBehaviour
    {
    }
}
