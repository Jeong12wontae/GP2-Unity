#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using MiningClicker;

public static class MultiSceneGameBuilder
{
    private const string ScenesFolder = "Assets/Scenes";
    private const string PrefabsFolder = "Assets/Prefabs";

    [MenuItem("Tools/MiningClicker/Build All 4 Scenes (Title, Game, Result, Shop)")]
    public static void BuildAllScenes()
    {
        Directory.CreateDirectory(ScenesFolder);
        Directory.CreateDirectory(PrefabsFolder);

        Sprite circleSprite = CreateCircleSprite();
        GameObject orePrefab = CreateOrePrefab(circleSprite);

        string titlePath = BuildTitleScene();
        string gamePath = BuildGameScene(circleSprite, orePrefab);
        string resultPath = BuildResultScene();
        string shopPath = BuildShopScene();

        RegisterScenesInBuildSettings(new[] { titlePath, gamePath, resultPath, shopPath });

        EditorSceneManager.OpenScene(titlePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[MiningClicker] Built TitleScene, GameScene, ResultScene, ShopScene with Game Juice!");
    }

    private static string BuildTitleScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        ConfigureCamera(new Color(0.10f, 0.11f, 0.15f));
        CreateNewInputEventSystem();

        GameObject sessionObj = new GameObject("GameSessionManager");
        sessionObj.AddComponent<GameSessionManager>();

        Canvas canvas = CreateCanvas();
        GameObject controllerObj = new GameObject("TitleSceneController");
        var controller = controllerObj.AddComponent<TitleSceneController>();

        GameObject bg = CreatePanel(canvas.transform, "TitlePanel", new Color(0.10f, 0.11f, 0.15f, 1f));
        CreateTMPText(bg.transform, "TitleText", "MINING CLICKER", 76, new Vector2(0, 200), new Vector2(850, 120));
        controller.startButton = CreateTMPButton(bg.transform, "StartButton", "START GAME", new Vector2(0, 10), new Vector2(360, 80), new Color(0.20f, 0.65f, 0.30f));
        controller.openSettingsButton = CreateTMPButton(bg.transform, "SettingsButton", "SETTINGS", new Vector2(0, -100), new Vector2(360, 80), new Color(0.30f, 0.35f, 0.45f));

        GameObject popup = CreatePanel(canvas.transform, "SettingsPopup", new Color(0.16f, 0.18f, 0.24f, 0.98f));
        var popupRect = popup.GetComponent<RectTransform>();
        popupRect.anchorMin = popupRect.anchorMax = new Vector2(0.5f, 0.5f);
        popupRect.sizeDelta = new Vector2(620, 460);

        CreateTMPText(popup.transform, "SettingsTitle", "SETTINGS", 44, new Vector2(0, 165), new Vector2(400, 60));
        CreateTMPText(popup.transform, "VolLabel", "MASTER VOLUME", 28, new Vector2(-140, 50), new Vector2(260, 50));
        controller.volumeSlider = CreateSlider(popup.transform, "VolumeSlider", new Vector2(120, 50), new Vector2(240, 30));
        controller.shakeToggle = CreateToggle(popup.transform, "ShakeToggle", "SCREEN SHAKE", new Vector2(0, -30), new Vector2(300, 50));
        controller.closeSettingsButton = CreateTMPButton(popup.transform, "CloseSettingsBtn", "CLOSE", new Vector2(0, -145), new Vector2(240, 65), new Color(0.70f, 0.25f, 0.25f));
        popup.SetActive(false);
        controller.settingsPopup = popup;

        string path = $"{ScenesFolder}/{SceneNames.Title}.unity";
        EditorSceneManager.SaveScene(scene, path);
        return path;
    }

    private static string BuildGameScene(Sprite circleSprite, GameObject orePrefab)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        Camera cam = ConfigureCamera(new Color(0.13f, 0.15f, 0.19f));
        CreateNewInputEventSystem();

        GameObject cursorObj = new GameObject("CursorRangeIndicator");
        var cursorSr = cursorObj.AddComponent<SpriteRenderer>();
        cursorSr.sprite = circleSprite;
        cursorSr.color = new Color(1f, 0.9f, 0.2f, 0.25f);
        cursorSr.sortingOrder = 10;

        GameObject juiceObj = new GameObject("GameJuiceController");
        var juiceController = juiceObj.AddComponent<GameJuiceController>();
        juiceController.targetCamera = cam;
        juiceController.cursorIndicator = cursorObj.transform;

        GameObject roundObj = new GameObject("MiningRoundController");
        var roundController = roundObj.AddComponent<MiningRoundController>();
        roundController.juiceController = juiceController;

        GameObject inputObj = new GameObject("MiningInputHandler");
        var inputHandler = inputObj.AddComponent<MiningInputHandler>();
        inputHandler.roundController = roundController;
        inputHandler.juiceController = juiceController;
        inputHandler.targetCamera = cam;
        inputHandler.cursorIndicator = cursorObj.transform;

        GameObject spawnerObj = new GameObject("OreSpawner");
        var spawner = spawnerObj.AddComponent<OreSpawner>();
        spawner.roundController = roundController;
        spawner.orePrefab = orePrefab.GetComponent<OreNode>();
        spawner.oreTypes = new OreData[]
        {
            new OreData { oreName = "Copper", maxHp = 20f, goldReward = 5, color = new Color(0.85f, 0.50f, 0.30f) },
            new OreData { oreName = "Iron", maxHp = 40f, goldReward = 12, color = new Color(0.75f, 0.80f, 0.85f) },
            new OreData { oreName = "Gold", maxHp = 70f, goldReward = 25, color = new Color(1.00f, 0.84f, 0.10f) }
        };

        Canvas canvas = CreateCanvas();
        GameObject hud = CreatePanel(canvas.transform, "HUDPanel", Color.clear);
        hud.GetComponent<Image>().raycastTarget = false;
        roundController.timerText = CreateTMPText(hud.transform, "TimerText", "TIME: 15.0s", 42, new Vector2(-650, 460), new Vector2(420, 70));
        roundController.sessionGoldText = CreateTMPText(hud.transform, "SessionGoldText", "GOLD: 0", 42, new Vector2(650, 460), new Vector2(420, 70));
        roundController.comboText = CreateTMPText(hud.transform, "ComboText", "2 COMBO!", 38, new Vector2(0, 460), new Vector2(400, 70));
        roundController.comboText.color = new Color(1f, 0.82f, 0.2f);
        roundController.comboText.gameObject.SetActive(false);

        string path = $"{ScenesFolder}/{SceneNames.Game}.unity";
        EditorSceneManager.SaveScene(scene, path);
        return path;
    }

    private static string BuildResultScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        ConfigureCamera(new Color(0.09f, 0.10f, 0.14f));
        CreateNewInputEventSystem();

        Canvas canvas = CreateCanvas();
        GameObject controllerObj = new GameObject("ResultSceneController");
        var controller = controllerObj.AddComponent<ResultSceneController>();

        GameObject panel = CreatePanel(canvas.transform, "ResultPanel", new Color(0.09f, 0.10f, 0.14f, 1f));
        CreateTMPText(panel.transform, "ResultHeader", "MINING RESULT", 64, new Vector2(0, 260), new Vector2(750, 90));
        controller.minedOresText = CreateTMPText(panel.transform, "MinedOresText", "MINED ORES: 0", 40, new Vector2(0, 120), new Vector2(650, 60));
        controller.earnedGoldText = CreateTMPText(panel.transform, "EarnedGoldText", "EARNED GOLD: +0", 40, new Vector2(0, 50), new Vector2(650, 60));
        controller.totalGoldText = CreateTMPText(panel.transform, "TotalGoldText", "TOTAL GOLD: 0", 44, new Vector2(0, -30), new Vector2(650, 60));

        controller.goToShopButton = CreateTMPButton(panel.transform, "ShopBtn", "GO TO SHOP", new Vector2(-340, -180), new Vector2(300, 80), new Color(0.85f, 0.60f, 0.15f));
        controller.retryGameButton = CreateTMPButton(panel.transform, "RetryBtn", "MINE AGAIN", new Vector2(0, -180), new Vector2(300, 80), new Color(0.20f, 0.65f, 0.30f));
        controller.backToTitleButton = CreateTMPButton(panel.transform, "TitleBtn", "TITLE", new Vector2(340, -180), new Vector2(300, 80), new Color(0.35f, 0.38f, 0.45f));

        string path = $"{ScenesFolder}/{SceneNames.Result}.unity";
        EditorSceneManager.SaveScene(scene, path);
        return path;
    }

    private static string BuildShopScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        ConfigureCamera(new Color(0.11f, 0.12f, 0.16f));
        CreateNewInputEventSystem();

        Canvas canvas = CreateCanvas();
        GameObject controllerObj = new GameObject("ShopSceneController");
        var controller = controllerObj.AddComponent<ShopSceneController>();

        GameObject panel = CreatePanel(canvas.transform, "ShopPanel", new Color(0.11f, 0.12f, 0.16f, 1f));
        CreateTMPText(panel.transform, "ShopHeader", "UPGRADE SHOP", 60, new Vector2(0, 330), new Vector2(650, 85));
        controller.totalGoldText = CreateTMPText(panel.transform, "ShopGoldText", "GOLD: 0", 44, new Vector2(0, 235), new Vector2(550, 60));

        controller.upgradeTimeButton = CreateTMPButton(panel.transform, "UpgradeTimeBtn", "TIME", new Vector2(-430, 30), new Vector2(380, 190), new Color(0.25f, 0.45f, 0.70f));
        controller.timeUpgradeText = controller.upgradeTimeButton.GetComponentInChildren<TMP_Text>();

        controller.upgradeDamageButton = CreateTMPButton(panel.transform, "UpgradeDamageBtn", "POWER", new Vector2(0, 30), new Vector2(380, 190), new Color(0.75f, 0.30f, 0.25f));
        controller.damageUpgradeText = controller.upgradeDamageButton.GetComponentInChildren<TMP_Text>();

        controller.upgradeRadiusButton = CreateTMPButton(panel.transform, "UpgradeRadiusBtn", "RANGE", new Vector2(430, 30), new Vector2(380, 190), new Color(0.25f, 0.65f, 0.45f));
        controller.radiusUpgradeText = controller.upgradeRadiusButton.GetComponentInChildren<TMP_Text>();

        controller.startNextRoundButton = CreateTMPButton(panel.transform, "StartRoundBtn", "START MINING", new Vector2(-200, -230), new Vector2(340, 80), new Color(0.20f, 0.65f, 0.30f));
        controller.backToTitleButton = CreateTMPButton(panel.transform, "BackTitleBtn", "TITLE", new Vector2(200, -230), new Vector2(340, 80), new Color(0.35f, 0.38f, 0.45f));

        string path = $"{ScenesFolder}/{SceneNames.Shop}.unity";
        EditorSceneManager.SaveScene(scene, path);
        return path;
    }

    private static void RegisterScenesInBuildSettings(string[] scenePaths)
    {
        var list = new List<EditorBuildSettingsScene>();
        foreach (string path in scenePaths)
        {
            list.Add(new EditorBuildSettingsScene(path, true));
        }
        EditorBuildSettings.scenes = list.ToArray();
    }

    private static Camera ConfigureCamera(Color bgColor)
    {
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.backgroundColor = bgColor;
        }
        return cam;
    }

    private static void CreateNewInputEventSystem()
    {
        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<InputSystemUIInputModule>();
    }

    private static Canvas CreateCanvas()
    {
        GameObject canvasObj = new GameObject("MainCanvas");
        var canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    private static GameObject CreateOrePrefab(Sprite circleSprite)
    {
        GameObject oreObj = new GameObject("OrePrefab");
        var sr = oreObj.AddComponent<SpriteRenderer>();
        sr.sprite = circleSprite;
        var col = oreObj.AddComponent<CircleCollider2D>();
        col.radius = 0.5f;
        oreObj.AddComponent<OreNode>();
        GameObject saved = PrefabUtility.SaveAsPrefabAsset(oreObj, $"{PrefabsFolder}/OreNode.prefab");
        Object.DestroyImmediate(oreObj);
        return saved;
    }

    private static Sprite CreateCircleSprite()
    {
        int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float r = size * 0.5f;
        Vector2 center = new Vector2(r, r);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);
                tex.SetPixel(x, y, dist <= r - 2 ? Color.white : Color.clear);
            }
        }
        tex.Apply();
        string path = $"{PrefabsFolder}/CircleSprite.png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(path);
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static GameObject CreatePanel(Transform parent, string name, Color color)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);
        var rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        var img = panel.AddComponent<Image>();
        img.color = color;
        return panel;
    }

    private static TMP_Text CreateTMPText(Transform parent, string name, string content, float fontSize, Vector2 pos, Vector2 size)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        var rect = obj.AddComponent<RectTransform>();
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;
        var tmp = obj.AddComponent<TextMeshProUGUI>();
        tmp.text = content;
        tmp.fontSize = fontSize;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        return tmp;
    }

    private static Button CreateTMPButton(Transform parent, string name, string label, Vector2 pos, Vector2 size, Color bgColor)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);
        var rect = btnObj.AddComponent<RectTransform>();
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;
        var img = btnObj.AddComponent<Image>();
        img.color = bgColor;
        var btn = btnObj.AddComponent<Button>();

        var txt = CreateTMPText(btnObj.transform, "Label", label, 30, Vector2.zero, size);
        txt.raycastTarget = false;
        return btn;
    }

    private static Slider CreateSlider(Transform parent, string name, Vector2 pos, Vector2 size)
    {
        GameObject sliderObj = new GameObject(name);
        sliderObj.transform.SetParent(parent, false);
        var rect = sliderObj.AddComponent<RectTransform>();
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;

        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(sliderObj.transform, false);
        var bgRect = bg.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;
        bg.AddComponent<Image>().color = new Color(0.25f, 0.25f, 0.25f);

        GameObject handleArea = new GameObject("Handle Slide Area");
        handleArea.transform.SetParent(sliderObj.transform, false);
        var haRect = handleArea.AddComponent<RectTransform>();
        haRect.anchorMin = Vector2.zero;
        haRect.anchorMax = Vector2.one;
        haRect.offsetMin = Vector2.zero;
        haRect.offsetMax = Vector2.zero;

        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(handleArea.transform, false);
        var hRect = handle.AddComponent<RectTransform>();
        hRect.sizeDelta = new Vector2(24, 36);
        var hImg = handle.AddComponent<Image>();
        hImg.color = Color.white;

        var slider = sliderObj.AddComponent<Slider>();
        slider.targetGraphic = hImg;
        slider.handleRect = hRect;
        return slider;
    }

    private static Toggle CreateToggle(Transform parent, string name, string label, Vector2 pos, Vector2 size)
    {
        GameObject toggleObj = new GameObject(name);
        toggleObj.transform.SetParent(parent, false);
        var rect = toggleObj.AddComponent<RectTransform>();
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;

        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(toggleObj.transform, false);
        var bgRect = bg.AddComponent<RectTransform>();
        bgRect.anchoredPosition = new Vector2(-110, 0);
        bgRect.sizeDelta = new Vector2(36, 36);
        var bgImg = bg.AddComponent<Image>();
        bgImg.color = new Color(0.25f, 0.25f, 0.25f);

        GameObject check = new GameObject("Checkmark");
        check.transform.SetParent(bg.transform, false);
        var cRect = check.AddComponent<RectTransform>();
        cRect.anchorMin = new Vector2(0.15f, 0.15f);
        cRect.anchorMax = new Vector2(0.85f, 0.85f);
        cRect.offsetMin = Vector2.zero;
        cRect.offsetMax = Vector2.zero;
        var cImg = check.AddComponent<Image>();
        cImg.color = new Color(0.2f, 0.8f, 0.3f);

        CreateTMPText(toggleObj.transform, "Label", label, 28, new Vector2(30, 0), new Vector2(220, 40));

        var toggle = toggleObj.AddComponent<Toggle>();
        toggle.targetGraphic = bgImg;
        toggle.graphic = cImg;
        return toggle;
    }
}
#endif
