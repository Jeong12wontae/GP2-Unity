#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using TMPro;
using FishingGame;

public static class FishingGameBootstrapBuilder
{
    private const string SceneFolder = "Assets/Scenes";

    [MenuItem("FishingGame/Build All 4 Scenes (Bootstrap)")]
    public static void BuildAllScenes()
    {
        if (!Directory.Exists(SceneFolder))
            Directory.CreateDirectory(SceneFolder);

        string titlePath = CreateTitleScene();
        string playPath = CreatePlayScene();
        string resultPath = CreateResultScene();
        string shopPath = CreateShopScene();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(titlePath, true),
            new EditorBuildSettingsScene(playPath, true),
            new EditorBuildSettingsScene(resultPath, true),
            new EditorBuildSettingsScene(shopPath, true)
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene(titlePath);
        Debug.Log("[FishingGame] Successfully generated all 4 scenes with visual Fish object!");
    }

    private static Canvas SetupBaseScene(string cameraHexColor)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camObj = new GameObject("Main Camera");
        var cam = camObj.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        if (ColorUtility.TryParseHtmlString(cameraHexColor, out Color bg))
            cam.backgroundColor = bg;
        camObj.tag = "MainCamera";

        var esObj = new GameObject("EventSystem");
        esObj.AddComponent<EventSystem>();
        esObj.AddComponent<InputSystemUIInputModule>();

        var canvasObj = new GameObject("Canvas");
        var canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        return canvas;
    }

    private static TMP_Text CreateTMPText(Transform parent, string name, string content, Vector2 anchoredPos, Vector2 size, int fontSize = 36)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = size;

        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = content;
        tmp.fontSize = fontSize;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        return tmp;
    }

    private static Button CreateTMPButton(Transform parent, string name, string label, Vector2 anchoredPos, Vector2 size, UnityAction action)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = size;

        var img = go.AddComponent<Image>();
        img.color = new Color(0.18f, 0.45f, 0.75f, 1f);

        var btn = go.AddComponent<Button>();
        UnityEventTools.AddPersistentListener(btn.onClick, action);

        CreateTMPText(go.transform, "Label", label, Vector2.zero, size, 30);
        return btn;
    }

    private static string CreateTitleScene()
    {
        Canvas canvas = SetupBaseScene("#10253F");
        var ctrlObj = new GameObject("TitleController");
        var ctrl = ctrlObj.AddComponent<TitleController>();

        ctrl.titleText = CreateTMPText(canvas.transform, "TitleText", "CLICK FISHING TYCOON", new Vector2(0, 200), new Vector2(900, 120), 64);
        ctrl.goldSummaryText = CreateTMPText(canvas.transform, "GoldText", "Current Gold: 0 G", new Vector2(0, 80), new Vector2(600, 60), 36);

        CreateTMPButton(canvas.transform, "StartButton", "START FISHING", new Vector2(0, -40), new Vector2(360, 80), ctrl.OnClickStartGame);
        CreateTMPButton(canvas.transform, "ShopButton", "UPGRADE SHOP", new Vector2(0, -150), new Vector2(360, 80), ctrl.OnClickOpenShop);

        string path = $"{SceneFolder}/TitleScene.unity";
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), path);
        return path;
    }

    private static string CreatePlayScene()
    {
        Canvas canvas = SetupBaseScene("#185A82");
        var ctrlObj = new GameObject("PlayController");
        var ctrl = ctrlObj.AddComponent<PlayController>();

        // Water Surface Backdrop
        var waterGo = new GameObject("WaterSurface");
        waterGo.transform.SetParent(canvas.transform, false);
        var waterRect = waterGo.AddComponent<RectTransform>();
        waterRect.anchoredPosition = new Vector2(0, -240);
        waterRect.sizeDelta = new Vector2(1920, 600);
        var waterImg = waterGo.AddComponent<Image>();
        waterImg.color = new Color(0.05f, 0.22f, 0.38f, 0.9f);

        // Fish Visual Hierarchy (Body + Tail + Eye + Name Label)
        var fishRoot = new GameObject("FishVisual");
        fishRoot.transform.SetParent(canvas.transform, false);
        var fishRect = fishRoot.AddComponent<RectTransform>();
        fishRect.anchoredPosition = new Vector2(0, -120);
        fishRect.sizeDelta = new Vector2(160, 70);

        var fishVisual = fishRoot.AddComponent<FishVisual>();
        fishVisual.fishRect = fishRect;

        // Fish Body
        var bodyGo = new GameObject("FishBody");
        bodyGo.transform.SetParent(fishRoot.transform, false);
        var bodyRect = bodyGo.AddComponent<RectTransform>();
        bodyRect.anchoredPosition = new Vector2(10, 0);
        bodyRect.sizeDelta = new Vector2(120, 64);
        fishVisual.bodyImage = bodyGo.AddComponent<Image>();

        // Fish Tail
        var tailGo = new GameObject("FishTail");
        tailGo.transform.SetParent(fishRoot.transform, false);
        var tailRect = tailGo.AddComponent<RectTransform>();
        tailRect.anchoredPosition = new Vector2(-60, 0);
        tailRect.sizeDelta = new Vector2(42, 48);
        tailRect.localRotation = Quaternion.Euler(0, 0, 45f);
        fishVisual.tailImage = tailGo.AddComponent<Image>();

        // Fish Eye
        var eyeGo = new GameObject("FishEye");
        eyeGo.transform.SetParent(bodyGo.transform, false);
        var eyeRect = eyeGo.AddComponent<RectTransform>();
        eyeRect.anchoredPosition = new Vector2(36, 10);
        eyeRect.sizeDelta = new Vector2(14, 14);
        var eyeImg = eyeGo.AddComponent<Image>();
        eyeImg.color = Color.white;

        // Fish Name Label above Fish
        fishVisual.fishNameLabel = CreateTMPText(fishRoot.transform, "FishNameLabel", "???", new Vector2(0, 65), new Vector2(400, 50), 28);

        ctrl.fishVisual = fishVisual;

        // Default Fish Balance Table with distinct colors
        ctrl.baseWaitTime = 2.0f;
        ctrl.biteWindowTime = 1.2f;
        ctrl.maxCastsPerSession = 5;
        ctrl.fishTable = new List<FishEntry>
        {
            new FishEntry { fishName = "Crucian Carp", value = 15, minRodPower = 0f, catchWeight = 50f, colorHex = "#7ED957" },
            new FishEntry { fishName = "Sea Bass", value = 40, minRodPower = 20f, catchWeight = 30f, colorHex = "#38B6FF" },
            new FishEntry { fishName = "Bluefin Tuna", value = 120, minRodPower = 40f, catchWeight = 15f, colorHex = "#5E17EB" },
            new FishEntry { fishName = "Golden Marlin", value = 350, minRodPower = 70f, catchWeight = 5f, colorHex = "#FFDE59" }
        };

        ctrl.castCountText = CreateTMPText(canvas.transform, "CastCountText", "Casts Left: 5 / 5", new Vector2(0, 420), new Vector2(700, 60), 36);
        ctrl.statusText = CreateTMPText(canvas.transform, "StatusText", "Left-Click anywhere to cast your line!", new Vector2(0, 310), new Vector2(1100, 120), 46);
        ctrl.catchLogText = CreateTMPText(canvas.transform, "CatchLogText", "Caught: 0 fish (Est. 0 G)", new Vector2(0, -450), new Vector2(800, 60), 32);

        string path = $"{SceneFolder}/PlayScene.unity";
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), path);
        return path;
    }

    private static string CreateResultScene()
    {
        Canvas canvas = SetupBaseScene("#1B2A4A");
        var ctrlObj = new GameObject("ResultController");
        var ctrl = ctrlObj.AddComponent<ResultController>();

        CreateTMPText(canvas.transform, "HeaderText", "FISHING RESULTS", new Vector2(0, 300), new Vector2(800, 80), 54);
        ctrl.summaryText = CreateTMPText(canvas.transform, "SummaryText", "Sold 0 Fish", new Vector2(0, 60), new Vector2(900, 320), 32);
        ctrl.goldText = CreateTMPText(canvas.transform, "GoldText", "Total Gold: 0 G", new Vector2(0, -140), new Vector2(700, 60), 40);

        CreateTMPButton(canvas.transform, "GoShopButton", "GO TO SHOP", new Vector2(-200, -260), new Vector2(340, 80), ctrl.OnClickGoShop);
        CreateTMPButton(canvas.transform, "PlayAgainButton", "FISH AGAIN", new Vector2(200, -260), new Vector2(340, 80), ctrl.OnClickPlayAgain);

        string path = $"{SceneFolder}/ResultScene.unity";
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), path);
        return path;
    }

    private static string CreateShopScene()
    {
        Canvas canvas = SetupBaseScene("#241E4E");
        var ctrlObj = new GameObject("ShopController");
        var ctrl = ctrlObj.AddComponent<ShopController>();

        CreateTMPText(canvas.transform, "HeaderText", "FISHING GEAR SHOP", new Vector2(0, 300), new Vector2(800, 80), 54);
        ctrl.goldText = CreateTMPText(canvas.transform, "GoldText", "Gold: 0 G", new Vector2(0, 210), new Vector2(600, 60), 40);

        ctrl.rodInfoText = CreateTMPText(canvas.transform, "RodInfoText", "Rod Lv.1", new Vector2(-180, 70), new Vector2(680, 60), 30);
        CreateTMPButton(canvas.transform, "UpgradeRodBtn", "UPGRADE ROD", new Vector2(340, 70), new Vector2(280, 70), ctrl.OnClickUpgradeRod);

        ctrl.baitInfoText = CreateTMPText(canvas.transform, "BaitInfoText", "Bait Lv.1", new Vector2(-180, -40), new Vector2(680, 60), 30);
        CreateTMPButton(canvas.transform, "UpgradeBaitBtn", "UPGRADE BAIT", new Vector2(340, -40), new Vector2(280, 70), ctrl.OnClickUpgradeBait);

        CreateTMPButton(canvas.transform, "PlayBtn", "START FISHING", new Vector2(-200, -220), new Vector2(340, 80), ctrl.OnClickPlay);
        CreateTMPButton(canvas.transform, "TitleBtn", "MAIN TITLE", new Vector2(200, -220), new Vector2(340, 80), ctrl.OnClickTitle);

        string path = $"{SceneFolder}/ShopScene.unity";
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), path);
        return path;
    }
}
#endif
