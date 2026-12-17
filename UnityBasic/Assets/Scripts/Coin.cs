using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("플레이어 및 감지 설정")]
    [Tooltip("플레이어의 Transform을 연결하세요. 비워두면 'Player' 태그를 가진 오브젝트를 자동으로 찾습니다.")]
    public Transform player;
    [Tooltip("플레이어를 감지하여 회전을 시작할 반경 거리입니다.")]
    public float detectionRadius = 5f;

    [Header("회전 설정")]
    [Tooltip("초당 회전 속도입니다.")]
    public float rotationSpeed = 180f;
    [Tooltip("회전할 축을 설정합니다. (기본값: Y축 회전)")]
    public Vector3 rotationAxis = Vector3.up;

    void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= detectionRadius)
        {
            transform.Rotate(rotationAxis.normalized * rotationSpeed * Time.deltaTime);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
