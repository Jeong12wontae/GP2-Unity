using UnityEngine;
using UnityEditor;

public class ZombieWaveSceneSetupEditor : EditorWindow
{
    private const string VfxFolderPath = "Assets/Prefabs/VFX";

    [MenuItem("Tools/Setup 2D Zombie Wave Scene")]
    public static void SetupZombieWaveScene()
    {
        GameObject hitPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{VfxFolderPath}/VFX_HitImpact.prefab");
        GameObject destroyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{VfxFolderPath}/VFX_EnemyDestruction.prefab");
        GameObject projPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{VfxFolderPath}/VFX_SlashProjectile.prefab");
        GameObject beamPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{VfxFolderPath}/VFX_LinearBeam.prefab");
        GameObject auraPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{VfxFolderPath}/VFX_CircularAura.prefab");

        if (hitPrefab == null || destroyPrefab == null || projPrefab == null || beamPrefab == null || auraPrefab == null)
        {
            Debug.LogWarning("Assets/Prefabs/VFX 폴더에 일부 프리팹이 없습니다. 먼저 'Tools > Build 2D SideView Battle & VFX Prefabs'를 실행해 프리팹을 생성해 주세요.");
        }

        // Remove previous SideViewBattleController if present so MonoBehaviour scripts do not overlap
        MonoBehaviour[] allBehaviours = Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
        for (int i = 0; i < allBehaviours.Length; i++)
        {
            if (allBehaviours[i] != null && allBehaviours[i].GetType().Name == "SideViewBattleController")
            {
                Undo.DestroyObjectImmediate(allBehaviours[i].gameObject);
            }
        }

        SideViewZombieWaveController existing = Object.FindFirstObjectByType<SideViewZombieWaveController>();
        GameObject managerObj = existing != null ? existing.gameObject : new GameObject("ZombieWaveBattleManager");
        if (existing == null) Undo.RegisterCreatedObjectUndo(managerObj, "Create ZombieWaveBattleManager");

        SideViewZombieWaveController controller = existing != null ? existing : managerObj.AddComponent<SideViewZombieWaveController>();
        controller.hitImpactPrefab = hitPrefab;
        controller.enemyDestructionPrefab = destroyPrefab;
        controller.slashProjectilePrefab = projPrefab;
        controller.linearBeamPrefab = beamPrefab;
        controller.circularAuraPrefab = auraPrefab;

        EditorUtility.SetDirty(controller);
        Selection.activeGameObject = managerObj;

        Debug.Log("Assets/Prefabs/VFX 프리팹 전용 무한 좀비 웨이브(TMP 웨이브 텍스트 앵커 UI) 세팅이 완료되었습니다!");
    }
}
