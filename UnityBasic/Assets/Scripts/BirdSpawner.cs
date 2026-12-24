using UnityEngine;

public class BirdSpawner : MonoBehaviour
{
    [Header("새 장애물 스폰 설정")]
    public GameObject birdPrefab;
    public float spawnInterval = 1.2f;
    public float minX = -7.0f;
    public float maxX = 7.0f;
    public float spawnY = 7.5f;

    private float timer;

    void Update()
    {
        if (birdPrefab == null) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnBird();
        }
    }

    void SpawnBird()
    {
        float randomX = Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(randomX, spawnY, 0f);
        Instantiate(birdPrefab, spawnPos, Quaternion.identity);
    }
}
