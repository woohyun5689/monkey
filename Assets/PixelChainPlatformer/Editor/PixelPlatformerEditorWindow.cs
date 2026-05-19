using System.IO;
using PixelChainPlatformer;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class PixelPlatformerEditorWindow : EditorWindow
{
    private enum Brush
    {
        Ground,
        Hazard,
        Hook,
        Coin,
        Start,
        Goal,
        Erase
    }

    private const string LevelFolder = "Assets/PixelChainPlatformer/Levels";
    private const string SceneFolder = "Assets/Scenes";
    private const string SampleLevelPath = LevelFolder + "/SamplePixelLevel.asset";
    private const string SampleArtSetPath = LevelFolder + "/SampleTileArtSet.asset";
    private const string PrototypeScenePath = SceneFolder + "/PixelChainPrototype.unity";

    private PixelLevelData levelData;
    private PixelTileArtSet artSet;
    private Brush brush = Brush.Ground;
    private Vector2 scroll;

    [MenuItem("Tools/Pixel Chain Platformer/Open Level Editor")]
    public static void Open()
    {
        GetWindow<PixelPlatformerEditorWindow>("Pixel Level Editor");
    }

    [MenuItem("Tools/Pixel Chain Platformer/Apply Player Image")]
    public static void ApplyPlayerImage()
    {
        PixelTileArtSet tileArtSet = LoadOrCreateTileArtSet();
        AutoAssignImageFolderSprites(tileArtSet);
        BuildCurrentScene(null, tileArtSet);
        Selection.activeObject = tileArtSet;
        EditorGUIUtility.PingObject(tileArtSet);
        Debug.Log("Applied Assets/image/player.png as the player sprite when available.");
    }

    [MenuItem("Tools/Pixel Chain Platformer/Create Prototype Scene")]
    public static void CreatePrototypeScene()
    {
        PixelLevelData level = LoadOrCreateSampleLevel();
        PixelTileArtSet tileArtSet = LoadOrCreateTileArtSet();

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject cameraObject = new("Main Camera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.orthographic = true;
        camera.orthographicSize = 6.2f;
        camera.backgroundColor = new Color(0.08f, 0.10f, 0.12f);
        camera.clearFlags = CameraClearFlags.SolidColor;
        cameraObject.transform.position = new Vector3(6f, -9f, -10f);

        GameObject builderObject = new("Pixel Level Builder");
        PixelLevelBuilder builder = builderObject.AddComponent<PixelLevelBuilder>();
        builder.levelData = level;
        builder.artSet = tileArtSet;
        builder.BuildLevel();

        Directory.CreateDirectory(SceneFolder);
        EditorSceneManager.SaveScene(scene, PrototypeScenePath);
        Selection.activeObject = builderObject;
        EditorGUIUtility.PingObject(builderObject);
        Debug.Log("Pixel Chain prototype scene created: " + PrototypeScenePath);
    }

    private void OnEnable()
    {
        levelData = AssetDatabase.LoadAssetAtPath<PixelLevelData>(SampleLevelPath);
        artSet = AssetDatabase.LoadAssetAtPath<PixelTileArtSet>(SampleArtSetPath);
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Unity 2D 32px Platformer", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("타일 하나는 32px이고, 유니티 월드에서는 1 x 1 칸으로 배치됩니다. Sprite Pixels Per Unit은 32를 기준으로 맞추세요.", MessageType.Info);

        using (new EditorGUILayout.HorizontalScope())
        {
            levelData = (PixelLevelData)EditorGUILayout.ObjectField("Level Data", levelData, typeof(PixelLevelData), false);
            if (GUILayout.Button("샘플 생성", GUILayout.Width(90)))
            {
                levelData = LoadOrCreateSampleLevel();
                artSet = LoadOrCreateTileArtSet();
            }
        }

        using (new EditorGUILayout.HorizontalScope())
        {
            artSet = (PixelTileArtSet)EditorGUILayout.ObjectField("Tile Art Set", artSet, typeof(PixelTileArtSet), false);
            if (GUILayout.Button("그림 자동 연결", GUILayout.Width(110)))
            {
                artSet = LoadOrCreateTileArtSet();
                AutoAssignImageFolderSprites(artSet);
            }
        }

        if (levelData == null)
        {
            EditorGUILayout.HelpBox("레벨 데이터가 없습니다. 샘플 생성을 누르면 바로 시작할 수 있습니다.", MessageType.Warning);
            return;
        }

        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("샘플 씬 만들기"))
            {
                CreatePrototypeScene();
            }

            if (GUILayout.Button("현재 씬 빌드"))
            {
                BuildCurrentScene();
            }

            if (GUILayout.Button(EditorApplication.isPlaying ? "플레이 중지" : "플레이 시작"))
            {
                EditorApplication.isPlaying = !EditorApplication.isPlaying;
            }
        }

        brush = (Brush)EditorGUILayout.EnumPopup("Brush", brush);
        EditorGUILayout.LabelField($"Grid: {levelData.width} x {levelData.height}, Tile: {levelData.tileSizePixels}px, PPU: {levelData.pixelsPerUnit}");
        DrawTileArtEditor();

        scroll = EditorGUILayout.BeginScrollView(scroll);
        DrawGrid();
        EditorGUILayout.EndScrollView();

        if (GUI.changed)
        {
            EditorUtility.SetDirty(levelData);
            if (artSet != null)
            {
                EditorUtility.SetDirty(artSet);
            }
        }
    }

    private void DrawTileArtEditor()
    {
        if (artSet == null)
        {
            EditorGUILayout.HelpBox("타일 그림 설정이 없습니다. '그림 자동 연결'을 누르면 Assets/image 폴더의 그림을 연결합니다.", MessageType.Warning);
            return;
        }

        EditorGUILayout.Space(8f);
        EditorGUILayout.LabelField("Tile Image Edit", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("내가 그린 PNG를 Project 창에서 Sprite 칸으로 드래그하세요. ground, wall, hock 이미지는 자동 연결 버튼으로 바로 들어갑니다.", MessageType.None);

        Undo.RecordObject(artSet, "Edit Tile Art Set");
        artSet.groundSprite = (Sprite)EditorGUILayout.ObjectField("Ground Sprite", artSet.groundSprite, typeof(Sprite), false);
        artSet.hazardSprite = (Sprite)EditorGUILayout.ObjectField("Hazard Sprite", artSet.hazardSprite, typeof(Sprite), false);
        artSet.wallSprite = (Sprite)EditorGUILayout.ObjectField("Wall/Fallback Sprite", artSet.wallSprite, typeof(Sprite), false);
        artSet.hookSprite = (Sprite)EditorGUILayout.ObjectField("Hook Sprite", artSet.hookSprite, typeof(Sprite), false);
        artSet.coinSprite = (Sprite)EditorGUILayout.ObjectField("Coin Sprite", artSet.coinSprite, typeof(Sprite), false);
        artSet.startSprite = (Sprite)EditorGUILayout.ObjectField("Start Sprite", artSet.startSprite, typeof(Sprite), false);
        artSet.goalSprite = (Sprite)EditorGUILayout.ObjectField("Goal Sprite", artSet.goalSprite, typeof(Sprite), false);
        artSet.playerSprite = (Sprite)EditorGUILayout.ObjectField("Player Sprite", artSet.playerSprite, typeof(Sprite), false);
        artSet.playerVisualSize = EditorGUILayout.Vector2Field("Player Image Size", artSet.playerVisualSize);
        artSet.playerColliderSize = EditorGUILayout.Vector2Field("Player Collider Size", artSet.playerColliderSize);

        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("현재 씬에 그림 다시 적용"))
            {
                BuildCurrentScene(levelData, artSet);
            }

            if (GUILayout.Button("이미지 폴더 다시 읽기"))
            {
                AutoAssignImageFolderSprites(artSet);
            }
        }
    }

    private void DrawGrid()
    {
        const float cellSize = 19f;
        GUIStyle cellStyle = new(GUI.skin.button)
        {
            fixedWidth = cellSize,
            fixedHeight = cellSize,
            margin = new RectOffset(1, 1, 1, 1),
            padding = new RectOffset(0, 0, 0, 0),
            fontSize = 9,
            alignment = TextAnchor.MiddleCenter
        };

        for (int y = 0; y < levelData.height; y++)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                for (int x = 0; x < levelData.width; x++)
                {
                    Vector2Int cell = new(x, y);
                    Color previous = GUI.backgroundColor;
                    GUI.backgroundColor = CellColor(cell);

                    if (GUILayout.Button(CellLabel(cell), cellStyle))
                    {
                        Paint(cell);
                    }

                    GUI.backgroundColor = previous;
                }
            }
        }
    }

    private void Paint(Vector2Int cell)
    {
        Undo.RecordObject(levelData, "Paint Pixel Level Cell");

        switch (brush)
        {
            case Brush.Ground:
                levelData.SetTile(cell, PixelTileType.Ground);
                break;
            case Brush.Hazard:
                levelData.SetTile(cell, PixelTileType.Hazard);
                break;
            case Brush.Hook:
                levelData.SetObject(cell, PixelObjectType.Hook);
                break;
            case Brush.Coin:
                levelData.SetObject(cell, PixelObjectType.Coin);
                break;
            case Brush.Start:
                levelData.SetObject(cell, PixelObjectType.Start);
                break;
            case Brush.Goal:
                levelData.SetObject(cell, PixelObjectType.Goal);
                break;
            case Brush.Erase:
                levelData.RemoveAt(cell);
                break;
        }

        EditorUtility.SetDirty(levelData);
    }

    private string CellLabel(Vector2Int cell)
    {
        foreach (PixelObjectEntry item in levelData.objects)
        {
            if (item.x != cell.x || item.y != cell.y)
            {
                continue;
            }

            return item.type switch
            {
                PixelObjectType.Start => "S",
                PixelObjectType.Goal => "G",
                PixelObjectType.Hook => "H",
                PixelObjectType.Coin => "C",
                _ => ""
            };
        }

        foreach (PixelTileEntry item in levelData.tiles)
        {
            if (item.x == cell.x && item.y == cell.y)
            {
                return item.type == PixelTileType.Ground ? "■" : "!";
            }
        }

        return "";
    }

    private Color CellColor(Vector2Int cell)
    {
        foreach (PixelObjectEntry item in levelData.objects)
        {
            if (item.x != cell.x || item.y != cell.y)
            {
                continue;
            }

            return item.type switch
            {
                PixelObjectType.Start => new Color(0.54f, 0.70f, 1f),
                PixelObjectType.Goal => new Color(0.33f, 0.75f, 0.44f),
                PixelObjectType.Hook => new Color(0.25f, 0.72f, 0.65f),
                PixelObjectType.Coin => new Color(0.90f, 0.71f, 0.30f),
                _ => Color.white
            };
        }

        foreach (PixelTileEntry item in levelData.tiles)
        {
            if (item.x == cell.x && item.y == cell.y)
            {
                return item.type == PixelTileType.Ground
                    ? new Color(0.45f, 0.31f, 0.24f)
                    : new Color(0.84f, 0.18f, 0.29f);
            }
        }

        return new Color(0.24f, 0.24f, 0.24f);
    }

    private static PixelLevelData LoadOrCreateSampleLevel()
    {
        Directory.CreateDirectory(LevelFolder);
        PixelLevelData level = AssetDatabase.LoadAssetAtPath<PixelLevelData>(SampleLevelPath);
        if (level == null)
        {
            level = CreateInstance<PixelLevelData>();
            level.ResetToSample();
            AssetDatabase.CreateAsset(level, SampleLevelPath);
        }
        else if (level.tiles.Count == 0 && level.objects.Count == 0)
        {
            level.ResetToSample();
            EditorUtility.SetDirty(level);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        return level;
    }

    private static void BuildCurrentScene()
    {
        BuildCurrentScene(null, null);
    }

    private static void BuildCurrentScene(PixelLevelData levelDataOverride, PixelTileArtSet artSetOverride)
    {
        PixelLevelBuilder builder = FindFirstObjectByType<PixelLevelBuilder>();
        if (builder == null)
        {
            GameObject builderObject = new("Pixel Level Builder");
            builder = builderObject.AddComponent<PixelLevelBuilder>();
        }

        if (builder.levelData == null)
        {
            builder.levelData = levelDataOverride != null ? levelDataOverride : LoadOrCreateSampleLevel();
        }

        if (levelDataOverride != null)
        {
            builder.levelData = levelDataOverride;
        }

        if (builder.artSet == null)
        {
            builder.artSet = artSetOverride != null ? artSetOverride : LoadOrCreateTileArtSet();
        }

        if (artSetOverride != null)
        {
            builder.artSet = artSetOverride;
        }

        builder.BuildLevel();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Selection.activeObject = builder.gameObject;
    }

    private static PixelTileArtSet LoadOrCreateTileArtSet()
    {
        ReimportImageFolderTextures();
        Directory.CreateDirectory(LevelFolder);
        PixelTileArtSet tileArtSet = AssetDatabase.LoadAssetAtPath<PixelTileArtSet>(SampleArtSetPath);
        if (tileArtSet == null)
        {
            tileArtSet = CreateInstance<PixelTileArtSet>();
            AssetDatabase.CreateAsset(tileArtSet, SampleArtSetPath);
        }

        AutoAssignImageFolderSprites(tileArtSet);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        return tileArtSet;
    }

    private static void AutoAssignImageFolderSprites(PixelTileArtSet tileArtSet)
    {
        if (tileArtSet == null)
        {
            return;
        }

        ReimportImageFolderTextures();
        Undo.RecordObject(tileArtSet, "Auto Assign Image Folder Sprites");
        tileArtSet.groundSprite = FindSpriteByNames("ground", "tile", "floor") ?? tileArtSet.groundSprite;
        tileArtSet.hazardSprite = FindSpriteByNames("hazard", "spike", "danger") ?? tileArtSet.hazardSprite;
        tileArtSet.wallSprite = FindSpriteByNames("wall") ?? tileArtSet.wallSprite;
        tileArtSet.hookSprite = FindSpriteByNames("hock", "hook") ?? tileArtSet.hookSprite;
        tileArtSet.playerSprite = FindSpriteByNames("player", "character", "hero", "캐릭터", "주인공") ?? tileArtSet.playerSprite;
        EditorUtility.SetDirty(tileArtSet);
        AssetDatabase.SaveAssets();
    }

    private static void ReimportImageFolderTextures()
    {
        if (!Directory.Exists("Assets/image"))
        {
            return;
        }

        string[] imageFiles = Directory.GetFiles("Assets/image", "*.*", SearchOption.AllDirectories);
        foreach (string imageFile in imageFiles)
        {
            string normalized = imageFile.Replace('\\', '/');
            if (normalized.EndsWith(".png", System.StringComparison.OrdinalIgnoreCase)
                || normalized.EndsWith(".jpg", System.StringComparison.OrdinalIgnoreCase)
                || normalized.EndsWith(".jpeg", System.StringComparison.OrdinalIgnoreCase))
            {
                AssetDatabase.ImportAsset(normalized, ImportAssetOptions.ForceUpdate);
            }
        }
    }

    private static Sprite FindSpriteByNames(params string[] names)
    {
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/image" });
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            string filename = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
            foreach (string name in names)
            {
                if (filename.Contains(name.ToLowerInvariant()))
                {
                    Sprite sprite = LoadSpriteAtPath(path);
                    if (sprite != null)
                    {
                        return sprite;
                    }
                }
            }
        }

        return null;
    }

    private static Sprite LoadSpriteAtPath(string path)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite != null)
        {
            return sprite;
        }

        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);
        foreach (Object asset in assets)
        {
            if (asset is Sprite nestedSprite)
            {
                return nestedSprite;
            }
        }

        return null;
    }
}
