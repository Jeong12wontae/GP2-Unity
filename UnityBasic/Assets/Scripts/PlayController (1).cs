using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

namespace FishingGame
{
    public class PlayController : MonoBehaviour
    {
        [Header("Fishing Balance Settings")]
        public float baseWaitTime = 2.0f;
        public float biteWindowTime = 1.2f;
        public int maxCastsPerSession = 5;
        public List<FishEntry> fishTable = new List<FishEntry>();

        [Header("Visual & UI References")]
        public FishVisual fishVisual;
        public TMP_Text statusText;
        public TMP_Text castCountText;
        public TMP_Text catchLogText;

        private enum State { Idle, Waiting, Biting }
        private State _state = State.Idle;
        private float _timer;
        private int _castsRemaining;

        private void Start()
        {
            _castsRemaining = maxCastsPerSession;
            if (fishVisual != null) fishVisual.HideImmediate();
            UpdateUI("Left-Click anywhere to cast your line!");
        }

        private void OnEnable()
        {
            GameBootstrap.FishClickAction.performed += OnFishClick;
        }

        private void OnDisable()
        {
            GameBootstrap.FishClickAction.performed -= OnFishClick;
        }

        private void Update()
        {
            if (_state == State.Waiting)
            {
                _timer -= Time.deltaTime;
                if (_timer <= 0f)
                {
                    _state = State.Biting;
                    _timer = biteWindowTime;
                    if (fishVisual != null) fishVisual.StartBiting();
                    UpdateUI("<color=#FF4444><b>! BITE ! LEFT-CLICK NOW !</b></color>");
                }
            }
            else if (_state == State.Biting)
            {
                _timer -= Time.deltaTime;
                if (_timer <= 0f)
                {
                    _state = State.Idle;
                    if (fishVisual != null) fishVisual.HideImmediate();
                    ConsumeCast("The fish got away... Left-Click to cast again.");
                }
            }
        }

        private void OnFishClick(InputAction.CallbackContext ctx)
        {
            if (_castsRemaining <= 0) return;

            if (_state == State.Idle)
            {
                _state = State.Waiting;
                _timer = baseWaitTime / GameSession.Instance.BiteSpeedMultiplier;
                if (fishVisual != null) fishVisual.StartSwimming();
                UpdateUI("Waiting for a bite...");
            }
            else if (_state == State.Waiting)
            {
                _state = State.Idle;
                if (fishVisual != null) fishVisual.HideImmediate();
                ConsumeCast("Pulled too early! Left-Click to cast again.");
            }
            else if (_state == State.Biting)
            {
                _state = State.Idle;
                FishEntry caught = RollFish();
                GameSession.Instance.CaughtFishes.Add(caught);
                if (fishVisual != null) fishVisual.ShowCaughtFish(caught);
                ConsumeCast($"Caught <color={caught.colorHex}>{caught.fishName}</color> (+{caught.value}G)!");
            }
        }

        private FishEntry RollFish()
        {
            float power = GameSession.Instance.RodPower;
            List<FishEntry> valid = new List<FishEntry>();
            float totalWeight = 0f;

            foreach (var f in fishTable)
            {
                if (power >= f.minRodPower)
                {
                    valid.Add(f);
                    totalWeight += f.catchWeight;
                }
            }

            if (valid.Count == 0)
                return new FishEntry { fishName = "Minnow", value = 10, minRodPower = 0, catchWeight = 1, colorHex = "#A0D8EF" };

            float roll = Random.Range(0f, totalWeight);
            float acc = 0f;
            foreach (var f in valid)
            {
                acc += f.catchWeight;
                if (roll <= acc) return f;
            }
            return valid[valid.Count - 1];
        }

        private void ConsumeCast(string message)
        {
            _castsRemaining--;
            if (_castsRemaining <= 0)
            {
                UpdateUI(message + "\nMoving to Results...");
                Invoke(nameof(GoToResult), 1.3f);
            }
            else
            {
                UpdateUI(message);
            }
        }

        private void GoToResult()
        {
            SceneManager.LoadScene("ResultScene");
        }

        private void UpdateUI(string status)
        {
            if (statusText != null) statusText.text = status;
            if (castCountText != null) castCountText.text = $"Casts Left: {_castsRemaining} / {maxCastsPerSession}";
            if (catchLogText != null)
            {
                int sum = 0;
                foreach (var f in GameSession.Instance.CaughtFishes) sum += f.value;
                catchLogText.text = $"Caught: {GameSession.Instance.CaughtFishes.Count} fish (Est. {sum} G)";
            }
        }
    }
}
