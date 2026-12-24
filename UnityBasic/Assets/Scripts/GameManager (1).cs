using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("플레이어 리스폰 설정")]
    public GameObject playerPrefab;
    public Vector3 spawnPosition = new Vector3(0f, -3.39f, 0f);
    public float respawnDelay = 3f;

    private bool isRespawning = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void OnPlayerCrashed(GameObject currentPlane)
    {
        if (isRespawning) return;

        // 1. 기존 비행기 오브젝트 삭제
        if (currentPlane != null)
        {
            Destroy(currentPlane);
        }

        // 2. 3초 후 재생성 코루틴 실행
        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        isRespawning = true;
        Debug.Log($"비행기가 새와 충돌하여 파괴되었습니다! {respawnDelay}초 뒤에 Y = -3.39 위치에 다시 생성됩니다...");

        yield return new WaitForSeconds(respawnDelay);

        if (playerPrefab != null)
        {
            // 무조건 Y = -3.39f 위치에 소환
            Vector3 fixedSpawnPos = new Vector3(spawnPosition.x, -3.39f, 0f);
            Instantiate(playerPrefab, fixedSpawnPos, Quaternion.identity);
            Debug.Log("비행기가 Y = -3.39 위치에 재생성되었습니다!");
        }
        else
        {
            Debug.LogError("GameManager에 Player Prefab이 연결되지 않았습니다!");
        }

        isRespawning = false;
    }
}
