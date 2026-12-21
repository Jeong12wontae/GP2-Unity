using UnityEditor;
using UnityEngine;

public class PlatformerSceneBuilder : EditorWindow
{
    [MenuItem("Tools/2D Platformer/Setup Complete Scene")]
    public static void BuildCompleteScene()
    {
        // 1. 필수 태그 자동 생성
        CreateTagIfNotExists("Ground");
        CreateTagIfNotExists("KillPart");
        CreateTagIfNotExists("ghost");

        Sprite squareSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");

        // 2. Checkpoint 생성
        GameObject checkpoint = new GameObject("Checkpoint");
        checkpoint.transform.position = new Vector3(-4f, 1f, 0f);
        Undo.RegisterCreatedObjectUndo(checkpoint, "Create Checkpoint");

        // 3. Player 생성 및 컴포넌트 세팅
        GameObject player = CreateSquareObject("Player", new Vector3(-4f, 1f, 0f), Vector3.one, Color.white, squareSprite);
        player.tag = "Player";

        Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
        rb.gravityScale = 2.5f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        player.AddComponent<BoxCollider2D>();

        PlayerController2D playerController = player.AddComponent<PlayerController2D>();
        SerializedObject playerSO = new SerializedObject(playerController);
        playerSO.FindProperty("moveSpeed").floatValue = 7f;
        playerSO.FindProperty("jumpForce").floatValue = 12f;
        playerSO.FindProperty("checkpoint").objectReferenceValue = checkpoint.transform;
        playerSO.FindProperty("respawnDelay").floatValue = 0.5f;
        playerSO.FindProperty("ghostDisableDuration").floatValue = 3f;
        playerSO.ApplyModifiedProperties();

        // 4. 기본 Ground 발판 생성
        GameObject ground = CreateSquareObject("Ground_Main", new Vector3(0f, -1f, 0f), new Vector3(16f, 1f, 1f), new Color(0.25f, 0.25f, 0.3f), squareSprite);
        ground.tag = "Ground";
        ground.AddComponent<BoxCollider2D>();

        // 5. KillPart 위험 구역 생성
        GameObject killPart = CreateSquareObject("KillPart_Spike", new Vector3(0f, -0.25f, 0f), new Vector3(1.5f, 0.5f, 1f), Color.red, squareSprite);
        killPart.tag = "KillPart";
        killPart.AddComponent<BoxCollider2D>();

        // 6. Ghost 발판 생성
        GameObject ghostObj = CreateSquareObject("Ghost_Platform", new Vector3(3f, 1.5f, 0f), new Vector3(2.5f, 0.5f, 1f), new Color(0.5f, 0.85f, 1f, 0.7f), squareSprite);
        ghostObj.tag = "ghost";
        ghostObj.AddComponent<BoxCollider2D>();

        // 7. Button & 사라질 대상 오브젝트 생성
        GameObject targetWall = CreateSquareObject("Target_Wall", new Vector3(5.5f, 1f, 0f), new Vector3(0.6f, 3f, 1f), new Color(1f, 0.5f, 0f), squareSprite);
        targetWall.AddComponent<BoxCollider2D>();

        GameObject buttonObj = CreateSquareObject("Button", new Vector3(4f, -0.35f, 0f), new Vector3(0.8f, 0.3f, 1f), Color.green, squareSprite);
        BoxCollider2D btnCol = buttonObj.AddComponent<BoxCollider2D>();
        btnCol.isTrigger = true;

        ButtonTriggerObject btnScript = buttonObj.AddComponent<ButtonTriggerObject>();
        SerializedObject btnSO = new SerializedObject(btnScript);
        btnSO.FindProperty("targetObject").objectReferenceValue = targetWall;
        btnSO.FindProperty("disableDuration").floatValue = 3f;
        btnSO.FindProperty("playerTag").stringValue = "Player";
        btnSO.ApplyModifiedProperties();

        // 8. Final 도착 지점 생성
        GameObject finalObj = CreateSquareObject("Final", new Vector3(7f, 0.25f, 0f), new Vector3(1f, 1.5f, 1f), new Color(1f, 0.9f, 0.2f), squareSprite);
        BoxCollider2D finalCol = finalObj.AddComponent<BoxCollider2D>();
        finalCol.isTrigger = true;

        FinalGoal finalScript = finalObj.AddComponent<FinalGoal>();
        SerializedObject finalSO = new SerializedObject(finalScript);
        finalSO.FindProperty("clearColor").colorValue = Color.yellow;
        finalSO.FindProperty("playerTag").stringValue = "Player";
        finalSO.ApplyModifiedProperties();

        // 9. Main Camera 기본 위치 및 회전만 정리 (CameraFollow2D 미사용)
        Camera mainCam = Camera.main;
        if (mainCam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            mainCam = camObj.AddComponent<Camera>();
            mainCam.orthographic = true;
            Undo.RegisterCreatedObjectUndo(camObj, "Create Main Camera");
        }
        mainCam.transform.SetParent(null);
        mainCam.transform.position = new Vector3(1.5f, 1f, -10f);
        mainCam.transform.rotation = Quaternion.identity;

        Selection.activeGameObject = player;
        Debug.Log("[2D Platformer] 모든 오브젝트, 태그, 컴포넌트 및 참조 연결이 완료되었습니다.");
    }

    private static GameObject CreateSquareObject(string objName, Vector3 pos, Vector3 scale, Color color, Sprite sprite)
    {
        GameObject obj = new GameObject(objName);
        obj.transform.position = pos;
        obj.transform.localScale = scale;

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;

        Undo.RegisterCreatedObjectUndo(obj, "Create " + objName);
        return obj;
    }

    private static void CreateTagIfNotExists(string tagName)
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");

        for (int i = 0; i < tagsProp.arraySize; i++)
        {
            if (tagsProp.GetArrayElementAtIndex(i).stringValue.Equals(tagName))
                return;
        }

        tagsProp.InsertArrayElementAtIndex(0);
        tagsProp.GetArrayElementAtIndex(0).stringValue = tagName;
        tagManager.ApplyModifiedProperties();
    }
}
