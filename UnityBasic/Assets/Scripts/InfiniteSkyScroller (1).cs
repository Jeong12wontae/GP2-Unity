using UnityEngine;

public class InfiniteSkyScroller : MonoBehaviour
{
    [Header("무한 하늘 스크롤 설정")]
    [Tooltip("하늘이 흐르는 방향과 속도 (아래로 흐르려면 Y를 음수로 설정)")]
    public Vector2 scrollSpeed = new Vector2(0f, -3f);

    [Tooltip("하나의 하늘 타일(청크) 세로 길이 (이 간격만큼 위아래로 2개 배치되어 무한 반복됨)")]
    public float tileHeight = 16f;

    [Tooltip("플레이어 X축 이동에 반응하는 시차(Parallax) 비율 (0 = 고정, 클수록 입체감 증가)")]
    [Range(0f, 1f)]
    public float horizontalParallaxRatio = 0.2f;

    private Transform playerTransform;
    private float initialX;

    void Start()
    {
        initialX = transform.position.x;
        FindPlayer();
    }

    void Update()
    {
        // 플레이어가 새와 충돌해 삭제된 후 3초 뒤 재생성되면 다시 참조를 찾음
        if (playerTransform == null)
        {
            FindPlayer();
        }

        // 1. Y축 무한 하강 스크롤
        transform.position += (Vector3)(scrollSpeed * Time.deltaTime);

        // 2. 플레이어 X축 이동에 따른 미세한 좌우 패럴랙스 반응
        if (playerTransform != null && horizontalParallaxRatio > 0f)
        {
            float targetX = initialX - (playerTransform.position.x * horizontalParallaxRatio);
            Vector3 pos = transform.position;
            pos.x = targetX;
            transform.position = pos;
        }

        // 3. 화면 아래(-tileHeight)로 완전히 벗어나면, 위쪽 타일 바로 위(+tileHeight * 2)로 순간 이동하여 끊김 없는 무한 반복 구현
        if (scrollSpeed.y < 0f && transform.position.y <= -tileHeight)
        {
            transform.position += new Vector3(0f, tileHeight * 2f, 0f);
        }
        else if (scrollSpeed.y > 0f && transform.position.y >= tileHeight)
        {
            transform.position -= new Vector3(0f, tileHeight * 2f, 0f);
        }
    }

    private void FindPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
        else
        {
            PlaneController pc = FindFirstObjectByType<PlaneController>();
            if (pc != null) playerTransform = pc.transform;
        }
    }
}
