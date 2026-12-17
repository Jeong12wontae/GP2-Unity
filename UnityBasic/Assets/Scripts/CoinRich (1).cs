using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class CoinRich : MonoBehaviour
{
    [Header("코인 생성 설정")]
    [Tooltip("생성할 코인(Coin 태그가 붙은 오브젝트) 프리팹")]
    public GameObject coinPrefab;

    [Tooltip("플레이어 주변 코인 생성 반경")]
    public float spawnRadius = 5f;

    [Tooltip("생성할 코인 개수")]
    public int spawnCount = 5;

    [Tooltip("플레이어와 너무 겹치지 않도록 최소 생성 거리 설정")]
    public float minSpawnDistance = 1f;

    private bool isCollected = false;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected) return;

        if (other.CompareTag("Player"))
        {
            isCollected = true;
            SpawnCoins(other.transform.position);
            Destroy(gameObject);
        }
    }

    private void SpawnCoins(Vector2 playerPos)
    {
        if (coinPrefab == null)
        {
            Debug.LogWarning("CoinRich: coinPrefab이 연결되지 않았습니다!");
            return;
        }

        for (int i = 0; i < spawnCount; i++)
        {
            Vector2 randomDir = Random.insideUnitCircle.normalized;
            if (randomDir == Vector2.zero)
            {
                randomDir = Vector2.right;
            }

            float randomDist = Random.Range(minSpawnDistance, spawnRadius);
            Vector2 spawnPos = playerPos + (randomDir * randomDist);

            Instantiate(coinPrefab, spawnPos, Quaternion.identity);
        }
    }

    // 에디터 씬 뷰에서 생성 반경(5) 확인용 기즈모
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}
