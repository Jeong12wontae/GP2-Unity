using UnityEngine;
using UnityEngine.InputSystem;

namespace MiningClicker
{
    public class MiningInputHandler : MonoBehaviour
    {
        [Header("Dependencies")]
        public MiningRoundController roundController;
        public GameJuiceController juiceController;
        public Camera targetCamera;
        public LayerMask oreLayerMask = ~0;
        public Transform cursorIndicator;

        private InputAction _pointAction;
        private InputAction _mineAction;

        private void Awake()
        {
            if (targetCamera == null) targetCamera = Camera.main;

            _pointAction = new InputAction("Point", InputActionType.Value, "<Pointer>/position");
            _mineAction = new InputAction("Mine", InputActionType.Button, "<Mouse>/leftButton");
            _mineAction.AddBinding("<Touchscreen>/primaryTouch/tap");
        }

        private void OnEnable()
        {
            _pointAction.Enable();
            _mineAction.Enable();
            _mineAction.performed += OnMinePerformed;
        }

        private void OnDisable()
        {
            _mineAction.performed -= OnMinePerformed;
            _pointAction.Disable();
            _mineAction.Disable();
        }

        private void Update()
        {
            if (cursorIndicator == null || roundController == null) return;

            bool active = roundController.IsPlaying;
            cursorIndicator.gameObject.SetActive(active);
            if (!active) return;

            Vector2 worldPos = GetPointerWorldPosition();
            cursorIndicator.position = new Vector3(worldPos.x, worldPos.y, 0f);

            float pulse = juiceController != null ? juiceController.GetCursorPulseMultiplier() : 1f;
            float diameter = roundController.PickaxeRadius * 2f * pulse;
            cursorIndicator.localScale = new Vector3(diameter, diameter, 1f);
        }

        private void OnMinePerformed(InputAction.CallbackContext context)
        {
            if (roundController == null || !roundController.IsPlaying) return;

            Vector2 worldPos = GetPointerWorldPosition();
            float radius = roundController.PickaxeRadius;
            float damage = roundController.PickaxeDamage;

            Collider2D[] hits = Physics2D.OverlapCircleAll(worldPos, radius, oreLayerMask);
            bool hitAny = false;

            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i].TryGetComponent<OreNode>(out var ore))
                {
                    hitAny = true;
                    ore.TakeDamage(damage);
                }
            }

            if (juiceController != null)
            {
                juiceController.TriggerSwing(worldPos, hitAny);
            }
        }

        private Vector2 GetPointerWorldPosition()
        {
            Vector2 screenPos = _pointAction.ReadValue<Vector2>();
            Vector3 worldPos = targetCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, Mathf.Abs(targetCamera.transform.position.z)));
            return new Vector2(worldPos.x, worldPos.y);
        }
    }
}
