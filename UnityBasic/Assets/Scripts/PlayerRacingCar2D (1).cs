using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRacingCar2D : MonoBehaviour
{
    [Header("랜덤 배정될 차량 데이터 후보군 (Start에서 1개 선택)")]
    public CarStatsData[] availableCarPool;

    [Header("현재 선택된 차량 데이터")]
    public CarStatsData activeStats;

    [Header("실시간 상태 (Update에서 변화)")]
    public float currentSpeed = 0f;
    public float currentFuel = 0f;
    public bool isDrifting = false;

    private InputAction moveAction;
    private InputAction driftAction;
    private Vector2 moveInput;
    private bool driftHeld;

    private void Awake()
    {
        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");
        moveAction.AddBinding("<Gamepad>/leftStick");

        driftAction = new InputAction("Drift", InputActionType.Button);
        driftAction.AddBinding("<Keyboard>/space");
        driftAction.AddBinding("<Keyboard>/leftShift");
        driftAction.AddBinding("<Gamepad>/buttonSouth");
    }

    private void OnEnable()
    {
        moveAction?.Enable();
        driftAction?.Enable();
    }

    private void OnDisable()
    {
        moveAction?.Disable();
        driftAction?.Disable();
    }

    private void Start()
    {
        if (availableCarPool != null && availableCarPool.Length > 0)
        {
            int randomIndex = Random.Range(0, availableCarPool.Length);
            activeStats = availableCarPool[randomIndex];
        }

        if (activeStats == null)
        {
            Debug.LogWarning("플레이어에 배정된 CarStatsData가 없습니다.");
            return;
        }

        gameObject.name = "Player - " + activeStats.carName;
        transform.position += transform.up * activeStats.startingGridOffset;
        currentFuel = activeStats.initialFuel;
        currentSpeed = 0f;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = activeStats.carColor;
        }
    }

    private void Update()
    {
        if (activeStats == null) return;

        moveInput = moveAction.ReadValue<Vector2>();
        driftHeld = driftAction.IsPressed();

        if (currentFuel <= 0f)
        {
            currentFuel = 0f;
            isDrifting = false;
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, activeStats.acceleration * Time.deltaTime);
            transform.position += transform.up * currentSpeed * Time.deltaTime;
            return;
        }

        float throttle = moveInput.y;
        float steer = moveInput.x;

        isDrifting = driftHeld && Mathf.Abs(currentSpeed) > 2f && Mathf.Abs(steer) > 0.1f;

        if (Mathf.Abs(currentSpeed) > 0.1f && Mathf.Abs(steer) > 0.01f)
        {
            float reverseSign = currentSpeed >= 0f ? 1f : -1f;
            float effectiveTurnSpeed = isDrifting
                ? activeStats.turnSpeed * (1f + activeStats.driftAbility * 0.45f)
                : activeStats.turnSpeed;

            float turnAmount = -steer * effectiveTurnSpeed * reverseSign * Time.deltaTime;
            transform.Rotate(0f, 0f, turnAmount);
        }

        float effectiveMaxSpeed = isDrifting
            ? activeStats.maxSpeed * activeStats.driftAbility
            : activeStats.maxSpeed;

        if (throttle > 0.01f)
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, effectiveMaxSpeed * throttle, activeStats.acceleration * Time.deltaTime);

            if (!isDrifting && activeStats.straightBoostPerSec > 0f && Mathf.Abs(steer) < 0.1f && currentFuel > 20f)
            {
                currentSpeed = Mathf.Min(currentSpeed + activeStats.straightBoostPerSec * Time.deltaTime, activeStats.maxSpeed);
            }
        }
        else if (throttle < -0.01f)
        {
            float reverseMax = activeStats.maxSpeed * 0.4f;
            currentSpeed = Mathf.MoveTowards(currentSpeed, -reverseMax * Mathf.Abs(throttle), activeStats.acceleration * 1.2f * Time.deltaTime);
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, activeStats.acceleration * 0.6f * Time.deltaTime);
        }

        if (isDrifting && activeStats.driftSpeedRetention > 0f && currentSpeed > 0f)
        {
            currentSpeed = Mathf.MoveTowards(
                currentSpeed,
                activeStats.maxSpeed * activeStats.driftSpeedRetention,
                activeStats.acceleration * 0.5f * Time.deltaTime
            );
        }

        transform.position += transform.up * currentSpeed * Time.deltaTime;

        if (Mathf.Abs(currentSpeed) > 0.1f)
        {
            float speedRatio = Mathf.Abs(currentSpeed) / activeStats.maxSpeed;
            float fuelConsumption = speedRatio * (isDrifting ? 2.5f : 1.5f);
            currentFuel -= fuelConsumption * Time.deltaTime;
        }

        if (activeStats.fuelRegenPerSec > 0f && currentFuel > 0f)
        {
            currentFuel = Mathf.Min(currentFuel + activeStats.fuelRegenPerSec * Time.deltaTime, activeStats.initialFuel);
        }
    }

    private void OnGUI()
    {
        if (activeStats == null) return;

        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 14;
        style.alignment = TextAnchor.UpperLeft;
        style.normal.textColor = Color.white;

        string status = currentFuel <= 0f ? "연료 소진!" : (isDrifting ? "DRIFT!" : "주행 중");
        string hudText = string.Format(
            "[PLAYER] {0}\n속도: {1:F1} / {2:F1}\n연료: {3:F1} / {4:F1}\n상태: {5}\n조작: WASD / 방향키, Space(드리프트)",
            activeStats.carName,
            currentSpeed,
            activeStats.maxSpeed,
            currentFuel,
            activeStats.initialFuel,
            status
        );

        GUI.Box(new Rect(15, 15, 330, 120), hudText, style);
    }
}
