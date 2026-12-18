using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Car : MonoBehaviour
{
    [Header("이동 및 점프 설정")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 10f;

    [Header("자동차 부품 연결")]
    [SerializeField] private Top topPart;
    [SerializeField] private Bottom bottomPart;
    [SerializeField] private Window windowPart;
    [SerializeField] private Backwheel backwheelPart;
    [SerializeField] private FrontWheel frontWheelPart;

    [Header("수집 아이템 현황 (확인용)")]
    [SerializeField] private int fuelCount = 0;
    [SerializeField] private int drumCount = 0;

    private Rigidbody2D rb;
    private InputAction moveAction;
    private InputAction jumpAction;

    private float moveInput;
    private bool isGrounded = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // 1. 좌우 이동 액션 자동 등록 (A, D)
        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a")
            .With("Positive", "<Keyboard>/d");

        // 2. 점프 액션 자동 등록 (Space)
        jumpAction = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
        jumpAction.performed += OnJumpPerformed;

        // 자식 부품 자동 연결
        if (topPart == null) topPart = GetComponentInChildren<Top>();
        if (bottomPart == null) bottomPart = GetComponentInChildren<Bottom>();
        if (windowPart == null) windowPart = GetComponentInChildren<Window>();
        if (backwheelPart == null) backwheelPart = GetComponentInChildren<Backwheel>();
        if (frontWheelPart == null) frontWheelPart = GetComponentInChildren<FrontWheel>();
    }

    private void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();

        // 체크포인트 등에서 비활성화될 때 미끄러짐 방지
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }

    private void Update()
    {
        moveInput = moveAction.ReadValue<float>();
        float distance = moveInput * moveSpeed * Time.deltaTime;

        if (topPart != null) topPart.UpdatePart(moveInput);
        if (bottomPart != null) bottomPart.UpdatePart(moveInput);
        if (windowPart != null) windowPart.UpdatePart(moveInput);
        if (backwheelPart != null) backwheelPart.UpdatePart(moveInput, distance);
        if (frontWheelPart != null) frontWheelPart.UpdatePart(moveInput, distance);
    }

    private void FixedUpdate()
    {
        // Rigidbody2D 기반 수평 이동
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        if (!enabled || !isGrounded) return;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        isGrounded = false;
    }

    // Ground 또는 Object 태그와 닿았을 때 점프 가능 상태로 전환
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Object"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Object"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Object"))
        {
            isGrounded = false;
        }
    }

    // 연료통, 드럼통 트리거 충돌 획득 처리
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<FuelCan>() != null)
        {
            fuelCount++;
            Debug.Log($"연료통 획득! 현재 연료통: {fuelCount}");
            Destroy(other.gameObject);
        }
        else if (other.GetComponent<Drum>() != null)
        {
            drumCount++;
            Debug.Log($"드럼통 획득! 현재 드럼통: {drumCount}");
            Destroy(other.gameObject);
        }
    }

    private void OnDestroy()
    {
        if (jumpAction != null)
        {
            jumpAction.performed -= OnJumpPerformed;
            jumpAction.Dispose();
        }
        moveAction?.Dispose();
    }
}
