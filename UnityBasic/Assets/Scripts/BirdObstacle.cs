using UnityEngine;

public class BirdObstacle : MonoBehaviour
{
    [Header("새 이동 및 애니메이션 설정")]
    public float fallSpeed = 6f;
    public float horizontalSwaySpeed = 2f;
    public float horizontalSwayWidth = 0.8f;
    public float destroyY = -10f;

    [Header("날개 파츠 (자동 할당)")]
    public Transform leftWing;
    public Transform rightWing;
    public float flapSpeed = 15f;
    public float flapAngle = 25f;

    private float startX;
    private float timeOffset;

    void Start()
    {
        startX = transform.position.x;
        timeOffset = Random.Range(0f, 10f);

        if (leftWing == null) leftWing = transform.Find("Bird_Wing_L");
        if (rightWing == null) rightWing = transform.Find("Bird_Wing_R");
    }

    void Update()
    {
        // 1. 아래로 하강 + 좌우 살짝 흔들리며 비행
        float swayX = Mathf.Sin((Time.time + timeOffset) * horizontalSwaySpeed) * horizontalSwayWidth;
        transform.position = new Vector3(startX + swayX, transform.position.y - fallSpeed * Time.deltaTime, 0f);

        // 2. 날갯짓 애니메이션
        float angle = Mathf.Sin(Time.time * flapSpeed) * flapAngle;
        if (leftWing != null) leftWing.localRotation = Quaternion.Euler(0f, 0f, 20f + angle);
        if (rightWing != null) rightWing.localRotation = Quaternion.Euler(0f, 0f, -20f - angle);

        // 3. 화면 아래로 벗어나면 자동 삭제
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    // 트리거 또는 물리 충돌 모두 대응
    void OnTriggerEnter2D(Collider2D other)
    {
        CheckPlayerCollision(other.gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        CheckPlayerCollision(collision.gameObject);
    }

    private void CheckPlayerCollision(GameObject hitObj)
    {
        // 충돌한 대상이나 그 부모가 Player 태그 또는 PlaneController를 가지고 있는지 확인
        PlaneController player = hitObj.GetComponentInParent<PlaneController>();
        if (player != null || hitObj.CompareTag("Player"))
        {
            GameObject targetPlane = player != null ? player.gameObject : hitObj;

            // 게임 매니저에게 3초 뒤 비행기 재생성 요청 후 비행기 삭제
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnPlayerCrashed(targetPlane);
            }
            else
            {
                Destroy(targetPlane);
            }

            // 충돌한 새도 함께 삭제
            Destroy(gameObject);
        }
    }
}
