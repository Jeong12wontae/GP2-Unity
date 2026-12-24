using UnityEngine;
using UnityEditor;
using System.IO;

public class BirdDodgeGameBuilderEditor : EditorWindow
{
    private const float TILE_HEIGHT = 16f;
    private const float PLAYER_FIXED_Y = -3.39f;
    private const string ASSET_DIR = "Assets/GeneratedAssets";
    private const string PREFAB_DIR = "Assets/Prefabs";

    [MenuItem("Tools/Create Bird Dodge 2D Game (With Prefabs)")]
    public static void BuildBirdDodgeGame()
    {
        if (!AssetDatabase.IsValidFolder(ASSET_DIR))
            AssetDatabase.CreateFolder("Assets", "GeneratedAssets");
        if (!AssetDatabase.IsValidFolder(PREFAB_DIR))
            AssetDatabase.CreateFolder("Assets", "Prefabs");

        string[] layerNames = new string[]
        {
            "Far Background",
            "Background",
            "Midground",
            "Playfield",
            "Foreground"
        };
        EnsureSortingLayers(layerNames);

        Sprite squareSprite   = GetOrCreateSavedSprite("Square");
        Sprite triangleSprite = GetOrCreateSavedSprite("Triangle");
        Sprite capsuleSprite  = GetOrCreateSavedSprite("Capsule");
        Sprite circleSprite   = GetOrCreateSavedSprite("Circle");

        // Player_Plane 프리팹 생성 (기본 Y 위치 -3.39f 적용)
        GameObject tempPlane = BuildPlayerPlaneObject(squareSprite, triangleSprite, capsuleSprite, "Playfield");
        string planePrefabPath = PREFAB_DIR + "/Player_Plane.prefab";
        GameObject playerPrefabAsset = PrefabUtility.SaveAsPrefabAsset(tempPlane, planePrefabPath);
        DestroyImmediate(tempPlane);

        // Bird 프리팹 생성
        GameObject tempBird = BuildBirdObject(triangleSprite, circleSprite, capsuleSprite, "Playfield");
        string birdPrefabPath = PREFAB_DIR + "/Bird.prefab";
        GameObject birdPrefabAsset = PrefabUtility.SaveAsPrefabAsset(tempBird, birdPrefabPath);
        DestroyImmediate(tempBird);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // 씬 오브젝트 구성
        GameObject gameRoot = new GameObject("BirdDodgeGame_Root");

        GameObject gmObj = new GameObject("GameManager");
        gmObj.transform.SetParent(gameRoot.transform);
        GameManager gm = gmObj.AddComponent<GameManager>();
        gm.playerPrefab = playerPrefabAsset;
        gm.spawnPosition = new Vector3(0f, PLAYER_FIXED_Y, 0f);
        gm.respawnDelay = 3f;

        GameObject spawnerObj = new GameObject("BirdSpawner");
        spawnerObj.transform.SetParent(gameRoot.transform);
        BirdSpawner spawner = spawnerObj.AddComponent<BirdSpawner>();
        spawner.birdPrefab = birdPrefabAsset;
        spawner.spawnInterval = 1.2f;
        spawner.minX = -7.0f;
        spawner.maxX = 7.0f;
        spawner.spawnY = 7.5f;

        BuildInfiniteSky(gameRoot.transform, squareSprite, triangleSprite, capsuleSprite, circleSprite);

        // 초기 플레이어 비행기를 Y = -3.39 위치에 배치
        GameObject playGroup = CreateGroup("04_Playfield_Player", gameRoot.transform);
        GameObject initialPlayer = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefabAsset, playGroup.transform);
        initialPlayer.transform.position = new Vector3(0f, PLAYER_FIXED_Y, 0f);

        Undo.RegisterCreatedObjectUndo(gameRoot, "Create Bird Dodge 2D Game");
        Selection.activeGameObject = initialPlayer;
        Debug.Log("새 피하기 게임 세팅 완료! 비행기 소환 위치가 Y = -3.39로 고정되었습니다.");
    }

    private static GameObject BuildPlayerPlaneObject(Sprite square, Sprite triangle, Sprite capsule, string sortingLayer)
    {
        GameObject root = new GameObject("Player_Plane");
        root.tag = "Player";
        root.transform.position = new Vector3(0f, PLAYER_FIXED_Y, 0f);

        Rigidbody2D rb = root.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezePositionY | RigidbodyConstraints2D.FreezeRotation;

        BoxCollider2D col = root.AddComponent<BoxCollider2D>();
        col.size = new Vector2(2.4f, 2.8f);

        PlaneController pc = root.AddComponent<PlaneController>();
        pc.fixedYPosition = PLAYER_FIXED_Y;

        PartData[] parts = new PartData[]
        {
            new PartData("01_Fuselage_Main",   "Capsule",  new Vector2(0f, 0f),       0f,   new Vector2(0.6f, 2.5f),  new Color(0.6f, 0.6f, 0.65f), 2),
            new PartData("02_Nose_Cone",       "Triangle", new Vector2(0f, 1.4f),     0f,   new Vector2(0.55f, 0.8f), new Color(0.85f, 0.2f, 0.2f), 1),
            new PartData("03_Cockpit_Glass",   "Capsule",  new Vector2(0f, 0.3f),     0f,   new Vector2(0.35f, 0.9f), new Color(0.2f, 0.75f, 0.95f), 3),
            new PartData("04_Cockpit_Frame",   "Capsule",  new Vector2(0f, 0.3f),     0f,   new Vector2(0.42f, 1.0f), new Color(0.25f, 0.25f, 0.3f), 2),
            new PartData("05_Wing_Left_Main",  "Triangle", new Vector2(-1.1f, -0.1f), 75f,  new Vector2(0.8f, 2.2f),  new Color(0.55f, 0.55f, 0.6f), 0),
            new PartData("06_Wing_Right_Main", "Triangle", new Vector2(1.1f, -0.1f),  -75f, new Vector2(0.8f, 2.2f),  new Color(0.55f, 0.55f, 0.6f), 0),
            new PartData("07_Wing_Left_Flap",  "Square",   new Vector2(-1.1f, -0.55f),15f,  new Vector2(1.2f, 0.15f), new Color(0.85f, 0.2f, 0.2f), 1),
            new PartData("08_Wing_Right_Flap", "Square",   new Vector2(1.1f, -0.55f), -15f, new Vector2(1.2f, 0.15f), new Color(0.85f, 0.2f, 0.2f), 1),
            new PartData("09_Wingtip_Left",    "Capsule",  new Vector2(-2.0f, -0.3f), 0f,   new Vector2(0.15f, 0.7f), new Color(0.95f, 0.8f, 0.1f), 1),
            new PartData("10_Wingtip_Right",   "Capsule",  new Vector2(2.0f, -0.3f),  0f,   new Vector2(0.15f, 0.7f), new Color(0.95f, 0.8f, 0.1f), 1),
            new PartData("11_Tail_Left",       "Triangle", new Vector2(-0.55f, -1.1f),65f,  new Vector2(0.4f, 0.9f),  new Color(0.35f, 0.35f, 0.4f), 0),
            new PartData("12_Tail_Right",      "Triangle", new Vector2(0.55f, -1.1f), -65f, new Vector2(0.4f, 0.9f),  new Color(0.35f, 0.35f, 0.4f), 0),
            new PartData("13_Tail_Fin_Center", "Square",   new Vector2(0f, -1.0f),    0f,   new Vector2(0.1f, 0.7f),  new Color(0.85f, 0.2f, 0.2f), 3),
            new PartData("14_Engine_Left",     "Square",   new Vector2(-0.22f, -1.35f),0f,  new Vector2(0.25f, 0.3f), new Color(0.15f, 0.15f, 0.15f), 1),
            new PartData("15_Engine_Right",    "Square",   new Vector2(0.22f, -1.35f),0f,   new Vector2(0.25f, 0.3f), new Color(0.15f, 0.15f, 0.15f), 1),
            new PartData("16_Flame_Left",      "Triangle", new Vector2(-0.22f, -1.65f),180f,new Vector2(0.22f, 0.5f), new Color(1.0f, 0.5f, 0.0f), 0),
            new PartData("17_Flame_Right",     "Triangle", new Vector2(0.22f, -1.65f),180f, new Vector2(0.22f, 0.5f), new Color(1.0f, 0.5f, 0.0f), 0),
            new PartData("18_Gun_Left",        "Square",   new Vector2(-0.7f, 0.4f),  0f,   new Vector2(0.08f, 0.4f), new Color(0.15f, 0.15f, 0.15f), 1),
            new PartData("19_Gun_Right",       "Square",   new Vector2(0.7f, 0.4f),   0f,   new Vector2(0.08f, 0.4f), new Color(0.15f, 0.15f, 0.15f), 1),
            new PartData("20_Stripe_Decal",    "Square",   new Vector2(0f, -0.4f),    0f,   new Vector2(0.58f, 0.15f),new Color(0.85f, 0.2f, 0.2f), 2)
        };

        foreach (PartData p in parts)
        {
            Sprite sp = square;
            if (p.shape == "Triangle") sp = triangle;
            else if (p.shape == "Capsule") sp = capsule;

            CreateSpriteObj(p.name, root.transform, sp, p.pos, p.rotZ, p.scale, p.color, sortingLayer, p.orderInLayer);
        }

        return root;
    }

    private static GameObject BuildBirdObject(Sprite triangle, Sprite circle, Sprite capsule, string sortingLayer)
    {
        GameObject bird = new GameObject("Bird");

        CircleCollider2D col = bird.AddComponent<CircleCollider2D>();
        col.radius = 0.55f;
        col.isTrigger = true;

        Rigidbody2D rb = bird.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        BirdObstacle birdScript = bird.AddComponent<BirdObstacle>();

        CreateSpriteObj("Bird_Body",   bird.transform, capsule,  new Vector2(0f, 0f),     0f,   new Vector2(0.45f, 0.9f),  new Color(0.35f, 0.22f, 0.15f), sortingLayer, 2);
        CreateSpriteObj("Bird_Head",   bird.transform, circle,   new Vector2(0f, -0.4f),  0f,   new Vector2(0.42f, 0.42f), new Color(0.45f, 0.28f, 0.18f), sortingLayer, 3);
        CreateSpriteObj("Bird_Beak",   bird.transform, triangle, new Vector2(0f, -0.68f), 180f, new Vector2(0.22f, 0.3f),  new Color(1.0f, 0.75f, 0.0f),   sortingLayer, 1);
        CreateSpriteObj("Bird_Tail",   bird.transform, triangle, new Vector2(0f, 0.55f),  0f,   new Vector2(0.35f, 0.4f),  new Color(0.25f, 0.15f, 0.10f), sortingLayer, 1);

        GameObject wingL = CreateSpriteObj("Bird_Wing_L", bird.transform, triangle, new Vector2(-0.55f, 0.05f), 20f,  new Vector2(0.9f, 0.35f), new Color(0.55f, 0.35f, 0.22f), sortingLayer, 1);
        GameObject wingR = CreateSpriteObj("Bird_Wing_R", bird.transform, triangle, new Vector2(0.55f, 0.05f),  -20f, new Vector2(0.9f, 0.35f), new Color(0.55f, 0.35f, 0.22f), sortingLayer, 1);

        birdScript.leftWing = wingL.transform;
        birdScript.rightWing = wingR.transform;

        return bird;
    }

    private static void BuildInfiniteSky(Transform root, Sprite squareSprite, Sprite triangleSprite, Sprite capsuleSprite, Sprite circleSprite)
    {
        GameObject farBgStatic = CreateGroup("01_FarBackground_SkyBase", root);
        CreateSpriteObj("Sky_Deep",    farBgStatic.transform, squareSprite, new Vector2(0f, 3.5f),  0f, new Vector2(35f, 8f), new Color(0.10f, 0.30f, 0.62f), "Far Background", 0);
        CreateSpriteObj("Sky_Mid",     farBgStatic.transform, squareSprite, new Vector2(0f, -1.5f), 0f, new Vector2(35f, 6f), new Color(0.24f, 0.54f, 0.85f), "Far Background", 1);
        CreateSpriteObj("Sky_Horizon", farBgStatic.transform, squareSprite, new Vector2(0f, -5.0f), 0f, new Vector2(35f, 4f), new Color(0.58f, 0.82f, 0.96f), "Far Background", 2);
        CreateSpriteObj("Sun_Halo",    farBgStatic.transform, circleSprite, new Vector2(5.2f, 3.2f),0f, new Vector2(4.0f, 4.0f), new Color(1.0f, 0.92f, 0.65f, 0.35f), "Far Background", 3);
        CreateSpriteObj("Sun_Core",    farBgStatic.transform, circleSprite, new Vector2(5.2f, 3.2f),0f, new Vector2(2.0f, 2.0f), new Color(1.0f, 0.96f, 0.80f, 1.0f),  "Far Background", 4);

        CreateInfiniteLayerPair("01_FarStars", root, -0.5f, 0.05f, (parent, idx) =>
        {
            CreateSpriteObj("Star_1", parent, circleSprite, new Vector2(-6.0f, -5.0f), 0f, new Vector2(0.12f, 0.12f), new Color(1f, 1f, 1f, 0.6f), "Far Background", 5);
            CreateSpriteObj("Star_2", parent, circleSprite, new Vector2(-2.2f, 1.5f),  0f, new Vector2(0.15f, 0.15f), new Color(1f, 1f, 1f, 0.5f), "Far Background", 5);
            CreateSpriteObj("Star_3", parent, circleSprite, new Vector2(2.8f, -2.0f),  0f, new Vector2(0.10f, 0.10f), new Color(1f, 1f, 1f, 0.7f), "Far Background", 5);
            CreateSpriteObj("Star_4", parent, circleSprite, new Vector2(6.2f, 5.5f),   0f, new Vector2(0.13f, 0.13f), new Color(1f, 1f, 1f, 0.6f), "Far Background", 5);
        });

        CreateInfiniteLayerPair("02_Background_HighClouds", root, -1.8f, 0.15f, (parent, idx) =>
        {
            CreateSpriteObj("Cirrus_1", parent, capsuleSprite, new Vector2(-4.5f, -4.5f), 90f, new Vector2(0.25f, 5.0f), new Color(1f, 1f, 1f, 0.35f), "Background", 0);
            CreateSpriteObj("Cirrus_2", parent, capsuleSprite, new Vector2(3.8f,  0.5f),  90f, new Vector2(0.22f, 4.2f), new Color(1f, 1f, 1f, 0.30f), "Background", 1);
            CreateSpriteObj("Cirrus_3", parent, capsuleSprite, new Vector2(-1.5f, 5.5f),  90f, new Vector2(0.28f, 5.5f), new Color(1f, 1f, 1f, 0.35f), "Background", 2);
        });

        CreateInfiniteLayerPair("03_Midground_Clouds", root, -4.5f, 0.35f, (parent, idx) =>
        {
            CreateCloudCluster("MidCloud_A", parent, circleSprite, capsuleSprite, new Vector2(-5.0f, -5.0f), 1.05f, new Color(0.92f, 0.96f, 1.0f, 0.85f), "Midground", 0);
            CreateCloudCluster("MidCloud_B", parent, circleSprite, capsuleSprite, new Vector2(4.5f,  -1.0f), 1.15f, new Color(0.90f, 0.94f, 0.99f, 0.85f), "Midground", 4);
            CreateCloudCluster("MidCloud_C", parent, circleSprite, capsuleSprite, new Vector2(-1.2f,  4.5f), 0.95f, new Color(0.94f, 0.97f, 1.0f, 0.80f), "Midground", 8);
            CreateSpriteObj("Contrail",      parent, squareSprite,  new Vector2(2.2f,  6.5f), -20f, new Vector2(0.06f, 4.5f), new Color(1f, 1f, 1f, 0.45f), "Midground", 12);
        });

        CreateInfiniteLayerPair("05_Foreground_WindAndMist", root, -11.0f, 0.65f, (parent, idx) =>
        {
            CreateCloudCluster("ForeMist_1", parent, circleSprite, capsuleSprite, new Vector2(-6.5f, -4.0f), 1.7f, new Color(1f, 1f, 1f, 0.25f), "Foreground", 0);
            CreateCloudCluster("ForeMist_2", parent, circleSprite, capsuleSprite, new Vector2(6.5f,  3.5f),  1.6f, new Color(1f, 1f, 1f, 0.22f), "Foreground", 4);
            CreateSpriteObj("WindStreak_1",  parent, capsuleSprite, new Vector2(-3.8f, -6.0f), 0f, new Vector2(0.05f, 2.8f), new Color(1f, 1f, 1f, 0.35f), "Foreground", 8);
            CreateSpriteObj("WindStreak_2",  parent, capsuleSprite, new Vector2(3.5f,  -1.0f), 0f, new Vector2(0.05f, 3.2f), new Color(1f, 1f, 1f, 0.35f), "Foreground", 8);
            CreateSpriteObj("WindStreak_3",  parent, capsuleSprite, new Vector2(0.0f,   5.0f), 0f, new Vector2(0.04f, 2.5f), new Color(1f, 1f, 1f, 0.30f), "Foreground", 8);
        });
    }

    private static void CreateInfiniteLayerPair(string baseName, Transform root, float scrollSpeedY, float parallaxX, System.Action<Transform, int> populateAction)
    {
        GameObject layerHolder = CreateGroup(baseName + "_Holder", root);

        for (int i = 0; i < 2; i++)
        {
            GameObject tile = CreateGroup(baseName + "_Tile_" + (i == 0 ? "A" : "B"), layerHolder.transform);
            tile.transform.localPosition = new Vector3(0f, i * TILE_HEIGHT, 0f);

            InfiniteSkyScroller scroller = tile.AddComponent<InfiniteSkyScroller>();
            scroller.scrollSpeed = new Vector2(0f, scrollSpeedY);
            scroller.tileHeight = TILE_HEIGHT;
            scroller.horizontalParallaxRatio = parallaxX;

            populateAction?.Invoke(tile.transform, i);
        }
    }

    private static GameObject CreateCloudCluster(string name, Transform parent, Sprite circle, Sprite capsule, Vector2 centerPos, float scaleMult, Color color, string layerName, int baseOrder)
    {
        GameObject cluster = CreateGroup(name, parent);
        cluster.transform.localPosition = new Vector3(centerPos.x, centerPos.y, 0f);
        cluster.transform.localScale = new Vector3(scaleMult, scaleMult, 1f);

        CreateSpriteObj("Cloud_Base",   cluster.transform, capsule, new Vector2(0f, -0.2f),   90f, new Vector2(0.9f, 2.6f),  color, layerName, baseOrder);
        CreateSpriteObj("Cloud_Puff_L", cluster.transform, circle,  new Vector2(-0.75f, 0.05f),0f, new Vector2(1.2f, 1.2f),  color, layerName, baseOrder + 1);
        CreateSpriteObj("Cloud_Puff_C", cluster.transform, circle,  new Vector2(0.0f, 0.3f),   0f, new Vector2(1.55f, 1.55f),color, layerName, baseOrder + 2);
        CreateSpriteObj("Cloud_Puff_R", cluster.transform, circle,  new Vector2(0.8f, 0.0f),   0f, new Vector2(1.15f, 1.15f),color, layerName, baseOrder + 1);

        return cluster;
    }

    private static GameObject CreateGroup(string name, Transform parent)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.localPosition = Vector3.zero;
        return go;
    }

    private static GameObject CreateSpriteObj(string name, Transform parent, Sprite sprite, Vector2 pos, float rotZ, Vector2 scale, Color color, string sortingLayerName, int orderInLayer)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent);
        obj.transform.localPosition = new Vector3(pos.x, pos.y, 0f);
        obj.transform.localRotation = Quaternion.Euler(0f, 0f, rotZ);
        obj.transform.localScale = new Vector3(scale.x, scale.y, 1f);

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingLayerName = sortingLayerName;
        sr.sortingOrder = orderInLayer;

        return obj;
    }

    private static void EnsureSortingLayers(string[] layerNames)
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty sortingLayers = tagManager.FindProperty("m_SortingLayers");

        foreach (string layerName in layerNames)
        {
            bool exists = false;
            for (int i = 0; i < sortingLayers.arraySize; i++)
            {
                SerializedProperty t = sortingLayers.GetArrayElementAtIndex(i);
                if (t.FindPropertyRelative("name").stringValue.Equals(layerName))
                {
                    exists = true;
                    break;
                }
            }

            if (!exists)
            {
                sortingLayers.InsertArrayElementAtIndex(sortingLayers.arraySize);
                SerializedProperty newLayer = sortingLayers.GetArrayElementAtIndex(sortingLayers.arraySize - 1);
                newLayer.FindPropertyRelative("name").stringValue = layerName;
                newLayer.FindPropertyRelative("uniqueID").intValue = Mathf.Abs(layerName.GetHashCode());
            }
        }
        tagManager.ApplyModifiedProperties();
    }

    private static Sprite GetOrCreateSavedSprite(string shape)
    {
        string pngPath = ASSET_DIR + "/" + shape + "_Sprite.png";

        if (!File.Exists(pngPath))
        {
            int size = 128;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color[] colors = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (float)x / (size - 1);
                    float v = (float)y / (size - 1);
                    bool inside = false;

                    if (shape == "Square")
                    {
                        inside = true;
                    }
                    else if (shape == "Triangle")
                    {
                        float halfWidth = (1f - v) * 0.5f;
                        inside = Mathf.Abs(u - 0.5f) <= halfWidth;
                    }
                    else if (shape == "Capsule")
                    {
                        if (v > 0.75f)
                            inside = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.75f)) <= 0.25f;
                        else if (v < 0.25f)
                            inside = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.25f)) <= 0.25f;
                        else
                            inside = Mathf.Abs(u - 0.5f) <= 0.25f;
                    }
                    else if (shape == "Circle")
                    {
                        inside = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.5f)) <= 0.5f;
                    }

                    colors[y * size + x] = inside ? Color.white : Color.clear;
                }
            }

            tex.SetPixels(colors);
            tex.Apply();

            byte[] pngBytes = tex.EncodeToPNG();
            File.WriteAllBytes(pngPath, pngBytes);
            AssetDatabase.ImportAsset(pngPath, ImportAssetOptions.ForceUpdate);

            TextureImporter importer = AssetImporter.GetAtPath(pngPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = size;
                importer.SaveAndReimport();
            }
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(pngPath);
    }

    private struct PartData
    {
        public string name;
        public string shape;
        public Vector2 pos;
        public float rotZ;
        public Vector2 scale;
        public Color color;
        public int orderInLayer;

        public PartData(string name, string shape, Vector2 pos, float rotZ, Vector2 scale, Color color, int order)
        {
            this.name = name;
            this.shape = shape;
            this.pos = pos;
            this.rotZ = rotZ;
            this.scale = scale;
            this.color = color;
            this.orderInLayer = order;
        }
    }
}
