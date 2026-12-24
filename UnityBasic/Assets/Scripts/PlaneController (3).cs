using UnityEngine;
using UnityEngine.InputSystem;

public class PlaneController : MonoBehaviour
{
    [Header("X축 전용 이동 설정")]
    public float moveSpeed = 8f;
    public float maxHorizontalBound = 7.5f; // 화면 좌우 이탈 방지 한계선
    public float fixedYPosition = -3.39f;   // 고정 Y 좌표
    public float tiltAngle = 25f;           // 좌우 이동 시 기체 기울기

    [Header("New Input System (1D Axis: 좌우 이동)")]
    public InputAction horizontalMoveAction;

    private Rigidbody2D rb;
    private float moveInputX;

    void Awake()
    {
        // 생성 즉시 Y좌표를 -3.39로 강제 고정
        transform.position = new Vector3(transform.position.x, fixedYPosition, transform.position.z);

        // New Input System 1D Axis(좌/우) 자동 바인딩
        if (horizontalMoveAction == null || horizontalMoveAction.bindings.Count == 0)
        {
            horizontalMoveAction = new InputAction("HorizontalMove", InputActionType.Value);

            horizontalMoveAction.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/a")
                .With("Positive", "<Keyboard>/d");

            horizontalMoveAction.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/leftArrow")
                .With("Positive", "<Keyboard>/rightArrow");

            horizontalMoveAction.AddBinding("<Gamepad>/leftStick/x");
        }
    }

    void OnEnable()
    {
        if (horizontalMoveAction != null)
            horizontalMoveAction.Enable();
    }

    void OnDisable()
    {
        if (horizontalMoveAction != null)
            horizontalMoveAction.Disable();
    }

    void Start()
    {
        transform.position = new Vector3(transform.position.x, fixedYPosition, transform.position.z);

        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezePositionY | RigidbodyConstraints2D.FreezeRotation;
        }
    }

    void Update()
    {
        if (horizontalMoveAction != null)
        {
            moveInputX = horizontalMoveAction.ReadValue<float>();
        }

        // 좌우 이동 방향에 맞춰 비행기 기울기(Banking) 연출
        float targetZ = -moveInputX * tiltAngle;
        Quaternion targetRot = Quaternion.Euler(0f, 0f, targetZ);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, Time.deltaTime * 12f);
    }

    void FixedUpdate()
    {
        if (rb != null)
        {
            float nextX = Mathf.Clamp(rb.position.x + moveInputX * moveSpeed * Time.fixedDeltaTime, -maxHorizontalBound, maxHorizontalBound);
            // 이동 시에도 항상 Y = -3.39f 유지
            rb.MovePosition(new Vector2(nextX, fixedYPosition));
        }
    }
}
