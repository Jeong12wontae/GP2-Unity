using System;
using TMPro;
using UnityEngine;

namespace MiningClicker
{
    public class MiningRoundController : MonoBehaviour
    {
        [Header("HUD References")]
        public TMP_Text timerText;
        public TMP_Text sessionGoldText;
        public TMP_Text comboText;
        public GameJuiceController juiceController;

        public float RemainingTime { get; private set; }
        public int SessionGold { get; private set; }
        public int SessionOresMined { get; private set; }
        public int ComboCount { get; private set; }
        public bool IsPlaying { get; private set; }

        public float PickaxeDamage => _session != null ? _session.CurrentDamage : 10f;
        public float PickaxeRadius => _session != null ? _session.CurrentRadius : 0.8f;

        public event Action OnRoundStarted;
        public event Action OnRoundEnded;

        private GameSessionManager _session;
        private float _comboResetTimer;
        private float _goldPunchScale = 1f;
        private const float ComboTimeout = 1.6f;

        private void Start()
        {
            _session = GameSessionManager.EnsureInstance();
            RemainingTime = _session.CurrentMaxTime;
            SessionGold = 0;
            SessionOresMined = 0;
            ComboCount = 0;
            IsPlaying = true;
            RefreshHUD();
            OnRoundStarted?.Invoke();
        }

        private void Update()
        {
            if (!IsPlaying) return;

            if (ComboCount > 0)
            {
                _comboResetTimer -= Time.deltaTime;
                if (_comboResetTimer <= 0f)
                {
                    ComboCount = 0;
                }
            }

            _goldPunchScale = Mathf.Lerp(_goldPunchScale, 1f, Time.unscaledDeltaTime * 14f);
            if (sessionGoldText != null)
            {
                sessionGoldText.transform.localScale = Vector3.one * _goldPunchScale;
            }

            RemainingTime -= Time.deltaTime;
            if (RemainingTime <= 0f)
            {
                RemainingTime = 0f;
                IsPlaying = false;
                Time.timeScale = 1f;
                RefreshHUD();
                OnRoundEnded?.Invoke();
                _session.RecordSessionResult(SessionGold, SessionOresMined);
                _session.LoadScene(SceneNames.Result);
                return;
            }

            RefreshHUD();
        }

        public void RegisterHit(Vector3 worldPos, float damage, Color oreColor)
        {
            if (!IsPlaying) return;
            ComboCount++;
            _comboResetTimer = ComboTimeout;

            if (juiceController != null)
            {
                juiceController.PlayHitFeedback(worldPos, damage, oreColor, ComboCount);
            }
        }

        public void AddMinedReward(Vector3 worldPos, int baseGold, Color oreColor)
        {
            if (!IsPlaying) return;

            int comboBonus = Mathf.FloorToInt(baseGold * Mathf.Min(ComboCount * 0.05f, 0.5f));
            int finalGold = baseGold + comboBonus;

            SessionGold += finalGold;
            SessionOresMined++;
            _goldPunchScale = 1.32f;

            if (juiceController != null)
            {
                juiceController.PlayBreakFeedback(worldPos, finalGold, oreColor, ComboCount);
            }

            RefreshHUD();
        }

        private void RefreshHUD()
        {
            if (timerText != null)
            {
                timerText.text = $"TIME: {RemainingTime:F1}s";
                if (RemainingTime <= 5f)
                {
                    float pulse = 1f + Mathf.Abs(Mathf.Sin(Time.time * 10f)) * 0.14f;
                    timerText.transform.localScale = Vector3.one * pulse;
                    timerText.color = Color.Lerp(Color.white, new Color(1f, 0.3f, 0.3f), Mathf.PingPong(Time.time * 4f, 1f));
                }
                else
                {
                    timerText.transform.localScale = Vector3.one;
                    timerText.color = Color.white;
                }
            }

            if (sessionGoldText != null)
            {
                sessionGoldText.text = $"GOLD: {SessionGold}";
            }

            if (comboText != null)
            {
                comboText.gameObject.SetActive(ComboCount >= 2);
                if (ComboCount >= 2)
                {
                    comboText.text = $"{ComboCount} COMBO!";
                }
            }
        }
    }
}
