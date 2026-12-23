#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class Racing2DPlayerSceneBuilder : EditorWindow
{
    [MenuItem("Tools/Build 2D Player Racing (New Input + Random Car)")]
    public static void BuildScene()
    {
        string folderPath = "Assets/CarStats";
        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            AssetDatabase.CreateFolder("Assets", "CarStats");
        }

        CarStatsData speedsterSO = CreateOrUpdateStatsAsset(
            folderPath + "/SpeedsterStats.asset",
            "Speedster (Red)", Color.red,
            0f, 90f, 10f, 150f, 0.72f, 16f,
            1.5f, 0f, 0f
        );

        CarStatsData driftMasterSO = CreateOrUpdateStatsAsset(
            folderPath + "/DriftMasterStats.asset",
            "DriftMaster (Cyan)", Color.cyan,
            1.5f, 110f, 8.5f, 240f, 0.95f, 13f,
            0f, 0.98f, 0f
        );

        CarStatsData enduranceSO = CreateOrUpdateStatsAsset(
            folderPath + "/EnduranceStats.asset",
            "Endurance (Yellow)", Color.yellow,
            3.0f, 160f, 7.5f, 180f, 0.85f, 14f,
            0f, 0f, 0.5f
        );

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            cam = camObj.AddComponent<Camera>();
            camObj.tag = "MainCamera";
        }
        cam.orthographic = true;
        cam.orthographicSize = 11f;
        cam.transform.position = new Vector3(0f, 0f, -10f);
        cam.backgroundColor = new Color(0.14f, 0.16f, 0.19f);

        GameObject trackParent = new GameObject("TrackOutline");
        Vector2[] points = new Vector2[]
        {
            new Vector2(-12f, 5f),
            new Vector2(-10f, 8f),
            new Vector2(10f, 8f),
            new Vector2(12f, 5f),
            new Vector2(12f, -5f),
            new Vector2(10f, -8f),
            new Vector2(-10f, -8f),
            new Vector2(-12f, -5f)
        };

        Sprite squareSprite = CreateSquareSprite();

        LineRenderer trackLine = trackParent.AddComponent<LineRenderer>();
        trackLine.positionCount = points.Length;
        trackLine.loop = true;
        trackLine.startWidth = 3.2f;
        trackLine.endWidth = 3.2f;
        trackLine.material = new Material(Shader.Find("Sprites/Default"));
        trackLine.startColor = new Color(0.28f, 0.30f, 0.34f);
        trackLine.endColor = new Color(0.28f, 0.30f, 0.34f);
        trackLine.sortingOrder = 0;

        for (int i = 0; i < points.Length; i++)
        {
            trackLine.SetPosition(i, new Vector3(points[i].x, points[i].y, 1f));
        }

        GameObject startLine = new GameObject("StartLine");
        startLine.transform.position = new Vector3(-12f, -1f, 0.5f);
        startLine.transform.localScale = new Vector3(3.2f, 0.25f, 1f);
        SpriteRenderer startSr = startLine.AddComponent<SpriteRenderer>();
        startSr.sprite = squareSprite;
        startSr.color = Color.white;
        startSr.sortingOrder = 1;

        GameObject existingPlayer = GameObject.Find("PlayerCar");
        if (existingPlayer != null)
        {
            DestroyImmediate(existingPlayer);
        }

        GameObject playerObj = new GameObject("PlayerCar");
        playerObj.transform.position = new Vector2(-12f, -1f);
        playerObj.transform.localScale = new Vector3(0.65f, 1.15f, 1f);

        SpriteRenderer playerSr = playerObj.AddComponent<SpriteRenderer>();
        playerSr.sprite = squareSprite;
        playerSr.color = Color.white;
        playerSr.sortingOrder = 3;

        GameObject frontIndicator = new GameObject("Windshield");
        frontIndicator.transform.SetParent(playerObj.transform);
        frontIndicator.transform.localPosition = new Vector3(0f, 0.28f, 0f);
        frontIndicator.transform.localScale = new Vector3(0.75f, 0.25f, 1f);
        SpriteRenderer frontSr = frontIndicator.AddComponent<SpriteRenderer>();
        frontSr.sprite = squareSprite;
        frontSr.color = new Color(0.1f, 0.1f, 0.1f, 0.85f);
        frontSr.sortingOrder = 4;

        PlayerRacingCar2D playerScript = playerObj.AddComponent<PlayerRacingCar2D>();
        playerScript.availableCarPool = new CarStatsData[] { speedsterSO, driftMasterSO, enduranceSO };

        Selection.activeGameObject = playerObj;
        Debug.Log("뉴 인풋 시스템 + 랜덤 차량 배정 2D 레이싱 씬 구성이 완료되었습니다! Play 버튼을 눌러 실행하세요.");
    }

    private static CarStatsData CreateOrUpdateStatsAsset(
        string assetPath, string carName, Color color,
        float gridOffset, float fuel, float accel, float turn, float drift, float maxSpd,
        float straightBoost, float driftRetention, float fuelRegen)
    {
        CarStatsData asset = AssetDatabase.LoadAssetAtPath<CarStatsData>(assetPath);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<CarStatsData>();
            AssetDatabase.CreateAsset(asset, assetPath);
        }

        asset.carName = carName;
        asset.carColor = color;
        asset.startingGridOffset = gridOffset;
        asset.initialFuel = fuel;
        asset.acceleration = accel;
        asset.turnSpeed = turn;
        asset.driftAbility = drift;
        asset.maxSpeed = maxSpd;
        asset.straightBoostPerSec = straightBoost;
        asset.driftSpeedRetention = driftRetention;
        asset.fuelRegenPerSec = fuelRegen;

        EditorUtility.SetDirty(asset);
        return asset;
    }

    private static Sprite CreateSquareSprite()
    {
        Texture2D tex = new Texture2D(32, 32);
        Color[] cols = new Color[32 * 32];
        for (int i = 0; i < cols.Length; i++) cols[i] = Color.white;
        tex.SetPixels(cols);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32f);
    }
}
#endif
