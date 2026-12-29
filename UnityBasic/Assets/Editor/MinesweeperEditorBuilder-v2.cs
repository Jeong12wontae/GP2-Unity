using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MinesweeperEditorBuilder
{
    [MenuItem("Tools/Create Minesweeper UI")]
    public static void BuildMinesweeperUI()
    {
        Font builtinFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (builtinFont == null)
            builtinFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

        // 0. 기존 MinesweeperCanvas가 있다면 정리
        GameObject existingCanvas = GameObject.Find("MinesweeperCanvas");
        if (existingCanvas != null)
            Undo.DestroyObjectImmediate(existingCanvas);

        // 1. EventSystem 확인 및 생성
        if (Object.FindObjectOfType<EventSystem>() == null)
        {
            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<EventSystem>();
            esObj.AddComponent<StandaloneInputModule>();
            Undo.RegisterCreatedObjectUndo(esObj, "Create EventSystem");
        }

        // 2. Canvas 생성
        GameObject canvasObj = new GameObject("MinesweeperCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(600, 720);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();
        Undo.RegisterCreatedObjectUndo(canvasObj, "Create Minesweeper UI");

        // 3. MainFrame (VerticalLayoutGroup)
        GameObject mainFrame = CreateUIObject("MainFrame", canvasObj.transform);
        RectTransform mainRect = mainFrame.GetComponent<RectTransform>();
        mainRect.sizeDelta = new Vector2(540, 640);
        mainRect.anchoredPosition = Vector2.zero;

        Image mainBg = mainFrame.AddComponent<Image>();
        mainBg.color = new Color(0.32f, 0.35f, 0.38f);

        VerticalLayoutGroup vlg = mainFrame.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(14, 14, 14, 14);
        vlg.spacing = 12f;
        vlg.childAlignment = TextAnchor.UpperCenter;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        // 4. TopHeader (HorizontalLayoutGroup)
        GameObject topHeader = CreateUIObject("TopHeader", mainFrame.transform);
        Image headerBg = topHeader.AddComponent<Image>();
        headerBg.color = new Color(0.24f, 0.26f, 0.29f);

        LayoutElement headerLE = topHeader.AddComponent<LayoutElement>();
        headerLE.preferredHeight = 76f;

        HorizontalLayoutGroup hlg = topHeader.AddComponent<HorizontalLayoutGroup>();
        hlg.padding = new RectOffset(12, 12, 10, 10);
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.childControlWidth = false;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true;
        hlg.childForceExpandHeight = true;

        // 4-1. MineCounter
        Text mineText = CreateDigitalDisplay("MineCounter", topHeader.transform, "040", 100f, builtinFont);

        // 4-2. ResetButton
        GameObject resetObj = CreateUIObject("ResetButton", topHeader.transform);
        resetObj.GetComponent<RectTransform>().sizeDelta = new Vector2(56, 56);
        Image resetImg = resetObj.AddComponent<Image>();
        resetImg.color = new Color(0.45f, 0.48f, 0.52f);
        Button resetBtn = resetObj.AddComponent<Button>();

        GameObject faceTextObj = CreateUIObject("FaceText", resetObj.transform);
        StretchFull(faceTextObj.GetComponent<RectTransform>());
        Text faceText = faceTextObj.AddComponent<Text>();
        faceText.font = builtinFont;
        faceText.text = ":)";
        faceText.fontSize = 26;
        faceText.fontStyle = FontStyle.Bold;
        faceText.alignment = TextAnchor.MiddleCenter;
        faceText.color = new Color(1.0f, 0.85f, 0.2f);
        faceText.raycastTarget = false;

        // 4-3. Timer
        Text timerText = CreateDigitalDisplay("Timer", topHeader.transform, "000", 100f, builtinFont);

        // 5. GridBoard (GridLayoutGroup)
        GameObject gridBoard = CreateUIObject("GridBoard", mainFrame.transform);
        Image boardBg = gridBoard.AddComponent<Image>();
        boardBg.color = new Color(0.18f, 0.20f, 0.22f);

        LayoutElement boardLE = gridBoard.AddComponent<LayoutElement>();
        boardLE.preferredHeight = 512f;

        GridLayoutGroup glg = gridBoard.AddComponent<GridLayoutGroup>();
        glg.cellSize = new Vector2(32f, 32f);
        glg.spacing = Vector2.zero;
        glg.startCorner = GridLayoutGroup.Corner.UpperLeft;
        glg.startAxis = GridLayoutGroup.Axis.Horizontal;
        glg.childAlignment = TextAnchor.MiddleCenter;
        glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        glg.constraintCount = 16;

        // 6. CellTemplate (비활성 템플릿)
        GameObject cellTemplate = CreateUIObject("CellTemplate", gridBoard.transform);
        Image cellImg = cellTemplate.AddComponent<Image>();
        cellImg.color = new Color(0.42f, 0.45f, 0.48f);

        Button cellBtn = cellTemplate.AddComponent<Button>();
        cellBtn.transition = Selectable.Transition.None;
        cellTemplate.AddComponent<MinesweeperCell>();

        GameObject numObj = CreateUIObject("NumberText", cellTemplate.transform);
        StretchFull(numObj.GetComponent<RectTransform>());
        Text numText = numObj.AddComponent<Text>();
        numText.font = builtinFont;
        numText.fontSize = 20;
        numText.fontStyle = FontStyle.Bold;
        numText.alignment = TextAnchor.MiddleCenter;
        numText.raycastTarget = false;

        cellTemplate.SetActive(false);

        // 7. 게임 매니저 연결 및 v2 수치 세팅
        MinesweeperGame game = canvasObj.AddComponent<MinesweeperGame>();
        game.gridBoard = gridBoard.GetComponent<RectTransform>();
        game.cellTemplate = cellTemplate;
        game.mineCounterText = mineText;
        game.timerText = timerText;
        game.resetButton = resetBtn;
        game.resetFaceText = faceText;

        game.width = 16;
        game.height = 16;
        game.mineCount = 40;
        game.autoRestartDelay = 2.0f;

        Selection.activeGameObject = canvasObj;
        Debug.Log("지뢰찾기 UI (v2: 패배 시 2초 후 자동 재시작) 생성 완료!");
    }

    private static GameObject CreateUIObject(string name, Transform parent)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        obj.AddComponent<RectTransform>();
        return obj;
    }

    private static void StretchFull(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static Text CreateDigitalDisplay(string name, Transform parent, string defaultVal, float width, Font font)
    {
        GameObject box = CreateUIObject(name, parent);
        box.GetComponent<RectTransform>().sizeDelta = new Vector2(width, 0);
        Image bg = box.AddComponent<Image>();
        bg.color = new Color(0.07f, 0.07f, 0.07f);

        GameObject txtObj = CreateUIObject("ValueText", box.transform);
        StretchFull(txtObj.GetComponent<RectTransform>());
        Text txt = txtObj.AddComponent<Text>();
        txt.font = font;
        txt.text = defaultVal;
        txt.fontSize = 36;
        txt.fontStyle = FontStyle.Bold;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = new Color(1.0f, 0.15f, 0.15f);
        txt.raycastTarget = false;

        return txt;
    }
}
