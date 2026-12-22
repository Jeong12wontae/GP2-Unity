using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class TargetItem2D : MonoBehaviour
{
    [Header("목표 재배치 설정")]
    [SerializeField] private Vector2 spawnAreaMin = new Vector2(-10f, -6f);
    [SerializeField] private Vector2 spawnAreaMax = new Vector2(10f, 6f);
    [SerializeField] private float checkRadius = 0.5f;
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private int maxFindAttempts = 30;

    private int collectedCount = 0;

    private void Awake()
    {
        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    private void Start()
    {
        RespawnRandomPosition();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            collectedCount++;
            Debug.Log($"[목표 달성!] 현재 획득 수: {collectedCount}");
            RespawnRandomPosition();
        }
    }

    public void RespawnRandomPosition()
    {
        for (int i = 0; i < maxFindAttempts; i++)
        {
            float rx = Random.Range(spawnAreaMin.x, spawnAreaMax.x);
            float ry = Random.Range(spawnAreaMin.y, spawnAreaMax.y);
            Vector2 candidate = new Vector2(rx, ry);

            if (Physics2D.OverlapCircle(candidate, checkRadius, obstacleLayer) == null)
            {
                transform.position = candidate;
                return;
            }
        }

        transform.position = new Vector2(
            Random.Range(spawnAreaMin.x, spawnAreaMax.x),
            Random.Range(spawnAreaMin.y, spawnAreaMax.y)
        );
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Vector2 center = (spawnAreaMin + spawnAreaMax) * 0.5f;
        Vector2 size = new Vector2(
            Mathf.Abs(spawnAreaMax.x - spawnAreaMin.x),
            Mathf.Abs(spawnAreaMax.y - spawnAreaMin.y)
        );
        Gizmos.DrawWireCube(center, size);
    }
}
