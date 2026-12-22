using System.Collections;
using UnityEngine;

public class MonsterSpawner2D : MonoBehaviour
{
    [Header("몬스터 프리팹 설정 (3종류)")]
    [SerializeField] private GameObject[] monsterPrefabs = new GameObject[3];

    [Header("소환 주기 및 제한")]
    [SerializeField] private float spawnInterval = 5f;
    [SerializeField] private int maxSpawnCount = 20;

    [Header("빈자리 탐색 설정")]
    [SerializeField] private Vector2 spawnAreaMin = new Vector2(-10f, -6f);
    [SerializeField] private Vector2 spawnAreaMax = new Vector2(10f, 6f);
    [SerializeField] private float checkRadius = 0.6f;
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private int maxFindAttempts = 30;

    private Coroutine spawnCoroutine;

    private void Start()
    {
        spawnCoroutine = StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(spawnInterval);

        while (true)
        {
            yield return wait;

            if (transform.childCount >= maxSpawnCount)
            {
                continue;
            }

            if (TryFindEmptyPosition(out Vector2 validPosition))
            {
                SpawnRandomMonster(validPosition);
            }
        }
    }

    private bool TryFindEmptyPosition(out Vector2 resultPosition)
    {
        for (int i = 0; i < maxFindAttempts; i++)
        {
            float randomX = Random.Range(spawnAreaMin.x, spawnAreaMax.x);
            float randomY = Random.Range(spawnAreaMin.y, spawnAreaMax.y);
            Vector2 candidatePos = new Vector2(randomX, randomY);

            Collider2D hit = Physics2D.OverlapCircle(candidatePos, checkRadius, obstacleLayer);
            if (hit == null)
            {
                resultPosition = candidatePos;
                return true;
            }
        }

        resultPosition = Vector2.zero;
        return false;
    }

    private void SpawnRandomMonster(Vector2 position)
    {
        if (monsterPrefabs == null || monsterPrefabs.Length == 0)
        {
            return;
        }

        int randomIndex = Random.Range(0, monsterPrefabs.Length);
        GameObject selectedPrefab = monsterPrefabs[randomIndex];

        if (selectedPrefab != null)
        {
            Instantiate(selectedPrefab, position, Quaternion.identity, transform);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector2 center = (spawnAreaMin + spawnAreaMax) * 0.5f;
        Vector2 size = new Vector2(
            Mathf.Abs(spawnAreaMax.x - spawnAreaMin.x),
            Mathf.Abs(spawnAreaMax.y - spawnAreaMin.y)
        );
        Gizmos.DrawWireCube(center, size);
    }
}
