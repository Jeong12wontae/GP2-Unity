using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace FishingGame
{
    public class FishVisual : MonoBehaviour
    {
        [Header("Visual Components")]
        public RectTransform fishRect;
        public Image bodyImage;
        public Image tailImage;
        public TMP_Text fishNameLabel;

        [Header("Movement Settings")]
        public float swimSpeed = 140f;
        public float swimRangeX = 320f;
        public float baseWaterY = -120f;

        private enum VisualState { Hidden, Swimming, Biting, CaughtJump }
        private VisualState _state = VisualState.Hidden;
        private int _direction = 1;
        private float _stateTimer;
        private Vector2 _jumpStartPos;
        private Vector2 _jumpTargetPos;

        private void Awake()
        {
            HideImmediate();
        }

        public void HideImmediate()
        {
            _state = VisualState.Hidden;
            gameObject.SetActive(false);
        }

        public void StartSwimming()
        {
            gameObject.SetActive(true);
            _state = VisualState.Swimming;
            _direction = Random.value > 0.5f ? 1 : -1;

            if (fishRect != null)
            {
                fishRect.anchoredPosition = new Vector2(-_direction * swimRangeX * 0.7f, baseWaterY);
                fishRect.localScale = new Vector3(_direction, 1f, 1f);
                fishRect.localRotation = Quaternion.identity;
            }

            SetFishColor(new Color(0.25f, 0.55f, 0.75f, 0.65f)); // Silhouette in water
            if (fishNameLabel != null) fishNameLabel.text = "???";
        }

        public void StartBiting()
        {
            if (!gameObject.activeSelf) gameObject.SetActive(true);
            _state = VisualState.Biting;
            _stateTimer = 0f;

            if (fishRect != null)
            {
                fishRect.anchoredPosition = new Vector2(0f, baseWaterY + 25f);
                fishRect.localRotation = Quaternion.identity;
            }

            SetFishColor(new Color(1f, 0.35f, 0.25f, 1f)); // Alert red-orange
            if (fishNameLabel != null) fishNameLabel.text = "!";
        }

        public void ShowCaughtFish(FishEntry fish)
        {
            gameObject.SetActive(true);
            _state = VisualState.CaughtJump;
            _stateTimer = 0f;

            _jumpStartPos = new Vector2(0f, baseWaterY + 20f);
            _jumpTargetPos = new Vector2(0f, 110f);

            if (fishRect != null)
            {
                fishRect.anchoredPosition = _jumpStartPos;
                fishRect.localScale = new Vector3(1.35f, 1.35f, 1f);
                fishRect.localRotation = Quaternion.Euler(0f, 0f, 18f);
            }

            if (ColorUtility.TryParseHtmlString(fish.colorHex, out Color parsed))
                SetFishColor(parsed);
            else
                SetFishColor(Color.green);

            if (fishNameLabel != null)
                fishNameLabel.text = $"{fish.fishName} (+{fish.value}G)";
        }

        private void Update()
        {
            if (fishRect == null) return;

            if (_state == VisualState.Swimming)
            {
                Vector2 pos = fishRect.anchoredPosition;
                pos.x += _direction * swimSpeed * Time.deltaTime;
                pos.y = baseWaterY + Mathf.Sin(Time.time * 5f) * 10f;

                if (pos.x > swimRangeX)
                {
                    pos.x = swimRangeX;
                    _direction = -1;
                }
                else if (pos.x < -swimRangeX)
                {
                    pos.x = -swimRangeX;
                    _direction = 1;
                }

                fishRect.anchoredPosition = pos;
                fishRect.localScale = new Vector3(_direction, 1f, 1f);
            }
            else if (_state == VisualState.Biting)
            {
                _stateTimer += Time.deltaTime;
                float shakeX = Mathf.Sin(_stateTimer * 45f) * 14f;
                float bobY = Mathf.Abs(Mathf.Sin(_stateTimer * 18f)) * 16f;
                fishRect.anchoredPosition = new Vector2(shakeX, baseWaterY + 25f + bobY);
            }
            else if (_state == VisualState.CaughtJump)
            {
                _stateTimer += Time.deltaTime;
                float t = Mathf.Clamp01(_stateTimer / 0.45f);
                float ease = 1f - Mathf.Pow(1f - t, 3f);
                float arc = Mathf.Sin(t * Mathf.PI) * 70f;

                Vector2 pos = Vector2.Lerp(_jumpStartPos, _jumpTargetPos, ease);
                pos.y += arc;
                fishRect.anchoredPosition = pos;
            }
        }

        private void SetFishColor(Color c)
        {
            if (bodyImage != null) bodyImage.color = c;
            if (tailImage != null) tailImage.color = c * 0.85f;
        }
    }
}
