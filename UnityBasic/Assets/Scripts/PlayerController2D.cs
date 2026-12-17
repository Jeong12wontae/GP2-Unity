using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("이동 설정 (New Input System)")]
    [Tooltip("플레이어 이동 속도")]
    public float moveSpeed = 6f;

    [Header("코인 자석 설정")]
    [Tooltip("CoinItem 획득 후 코인을 끌어당기는 반경")]
    public float magnetRadius = 3f;

    [Tooltip("코인이 플레이어에게 끌려오는 속도")]
    public float magnetPullSpeed = 10f;

    [Tooltip("현재 코인 자석 효과가 활성화되어 있는지 여부")]
    public bool hasCoinMagnet = false;

    [Tooltip("자석 효과 지속 시간 (0 이하일 경우 영구 지속)")]
    public float magnetDuration = 0f;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private InputAction moveAction;
    private float magnetTimer = 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f; // 탑다운 2D 게임 기준 중력 제거
        rb.freezeRotation = true;

        // 코드 기반 New Input System WASD 바인딩 설정 (별도 InputActionAsset 없이도 즉시 동작)
        moveAction = new InputAction("Move", binding: "<Gamepad>/leftStick");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
    }

    private void OnEnable()
    {
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
    }

    private void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();

        // 자석 지속 시간 타이머 처리 (magnetDuration > 0 일 때만 작동)
        if (hasCoinMagnet && magnetDuration > 0f)
        {
            magnetTimer -= Time.deltaTime;
            if (magnetTimer <= 0f)
            {
                hasCoinMagnet = false;
            }
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput.normalized * moveSpeed;

        // 자석 버프 활성화 시 반경 3 이내의 코인 끌어당기기
        if (hasCoinMagnet)
        {
            PullNearbyCoins();
        }
    }

    /// <summary>
    /// 플레이어 반경 3 이내의 코인들을 플레이어 쪽으로 이동시킵니다.
    /// </summary>
    private void PullNearbyCoins()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, magnetRadius);
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Coin"))
            {
                hit.transform.position = Vector2.MoveTowards(
                    hit.transform.position,
                    transform.position,
                    magnetPullSpeed * Time.fixedDeltaTime
                );
            }
        }
    }

    /// <summary>
    /// CoinItem과 충돌 시 자석 효과를 활성화합니다.
    /// </summary>
    public void ActivateCoinMagnet()
    {
        hasCoinMagnet = true;
        if (magnetDuration > 0f)
        {
            magnetTimer = magnetDuration;
        }
    }

    // BoxCollider2D(Is Trigger 체크)로 코인과 충돌 시 코인 삭제
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            // TODO: 점수 증가 및 사운드 재생 로직 추가 위치
            Destroy(other.gameObject);
        }
    }

    // 에디터 씬 뷰에서 자석 반경(3) 확인용 기즈모
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, magnetRadius);
    }
}
