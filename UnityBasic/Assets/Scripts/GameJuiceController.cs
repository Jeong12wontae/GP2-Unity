using System.Collections;
using TMPro;
using UnityEngine;

namespace MiningClicker
{
    public class GameJuiceController : MonoBehaviour
    {
        [Header("References")]
        public Camera targetCamera;
        public Transform cursorIndicator;
        public ProceduralAudioPlayer audioPlayer;

        [Header("Camera Shake")]
        public float hitShakeMagnitude = 0.06f;
        public float breakShakeMagnitude = 0.16f;
        public float shakeDuration = 0.12f;

        [Header("Hitstop")]
        public float breakHitstopDuration = 0.025f;

        private Vector3 _cameraOriginalPos;
        private float _shakeTimer;
        private float _currentShakeMag;
        private float _cursorPulseScale = 1f;
        private float _hitstopTimer;
        private ParticleSystem _burstParticles;

        private void Awake()
        {
            if (targetCamera == null) targetCamera = Camera.main;
            if (targetCamera != null) _cameraOriginalPos = targetCamera.transform.position;
            if (audioPlayer == null) audioPlayer = gameObject.AddComponent<ProceduralAudioPlayer>();

            CreateBurstParticleSystem();
        }

        private void Update()
        {
            float unscaledDt = Time.unscaledDeltaTime;

            // Hitstop recovery
            if (_hitstopTimer > 0f)
            {
                _hitstopTimer -= unscaledDt;
                if (_hitstopTimer <= 0f)
                {
                    Time.timeScale = 1f;
                }
            }

            // Camera Shake
            if (targetCamera != null)
            {
                if (_shakeTimer > 0f)
                {
                    _shakeTimer -= unscaledDt;
                    Vector2 offset = Random.insideUnitCircle * _currentShakeMag;
                    targetCamera.transform.position = _cameraOriginalPos + new Vector3(offset.x, offset.y, 0f);
                }
                else
                {
                    targetCamera.transform.position = _cameraOriginalPos;
                }
            }

            // Cursor swing pulse decay
            _cursorPulseScale = Mathf.Lerp(_cursorPulseScale, 1f, unscaledDt * 18f);
        }

        private void OnDisable()
        {
            Time.timeScale = 1f;
        }

        public float GetCursorPulseMultiplier() => _cursorPulseScale;

        public void TriggerSwing(Vector2 worldPos, bool hitAny)
        {
            _cursorPulseScale = 0.72f;
            if (!hitAny && audioPlayer != null)
            {
                audioPlayer.PlayMiss();
            }
        }

        public void PlayHitFeedback(Vector3 worldPos, float damage, Color oreColor, int comboCount)
        {
            float comboPitch = 1f + Mathf.Min(comboCount * 0.04f, 0.5f);
            if (audioPlayer != null) audioPlayer.PlayHit(comboPitch);

            TriggerShake(hitShakeMagnitude, shakeDuration * 0.7f);
            EmitParticles(worldPos, oreColor, 7, 3.5f);
            SpawnFloatingText(worldPos + Vector3.up * 0.25f, $"-{damage:F0}", Color.white, 3.2f);
        }

        public void PlayBreakFeedback(Vector3 worldPos, int goldReward, Color oreColor, int comboCount)
        {
            float comboPitch = 1f + Mathf.Min(comboCount * 0.05f, 0.6f);
            if (audioPlayer != null) audioPlayer.PlayBreak(comboPitch);

            TriggerShake(breakShakeMagnitude, shakeDuration);
            TriggerHitstop(breakHitstopDuration);
            EmitParticles(worldPos, oreColor, 20, 6.5f);
            SpawnFloatingText(worldPos + Vector3.up * 0.4f, $"+{goldReward}G!", new Color(1f, 0.88f, 0.15f), 4.4f);
        }

        private void TriggerShake(float magnitude, float duration)
        {
            if (GameSessionManager.Instance != null && !GameSessionManager.Instance.screenShakeEnabled)
                return;

            _currentShakeMag = Mathf.Max(_currentShakeMag, magnitude);
            _shakeTimer = Mathf.Max(_shakeTimer, duration);
        }

        private void TriggerHitstop(float duration)
        {
            if (GameSessionManager.Instance != null && !GameSessionManager.Instance.screenShakeEnabled)
                return;

            _hitstopTimer = duration;
            Time.timeScale = 0.05f;
        }

        private void EmitParticles(Vector3 pos, Color color, int count, float speed)
        {
            if (_burstParticles == null) return;
            _burstParticles.transform.position = pos;
            var main = _burstParticles.main;
            main.startColor = color;
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.5f, speed);
            _burstParticles.Emit(count);
        }

        private void SpawnFloatingText(Vector3 pos, string message, Color color, float fontSize)
        {
            GameObject go = new GameObject("FloatingText");
            go.transform.position = pos;
            var tmp = go.AddComponent<TextMeshPro>();
            tmp.text = message;
            tmp.fontSize = fontSize;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = color;
            tmp.sortingOrder = 25;
            go.AddComponent<FloatingTextPopup>();
        }

        private void CreateBurstParticleSystem()
        {
            GameObject psObj = new GameObject("OreShardParticles");
            psObj.transform.SetParent(transform);
            _burstParticles = psObj.AddComponent<ParticleSystem>();

            var main = _burstParticles.main;
            main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.25f, 0.45f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.16f);
            main.gravityModifier = 1.6f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = _burstParticles.emission;
            emission.enabled = false;

            var shape = _burstParticles.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.15f;

            var sizeOverLifetime = _burstParticles.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            AnimationCurve curve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0f));
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, curve);

            var renderer = psObj.GetComponent<ParticleSystemRenderer>();
            Shader shader = Shader.Find("Sprites/Default");
            if (shader != null)
            {
                renderer.material = new Material(shader);
            }
            renderer.sortingOrder = 15;
        }
    }

    public class FloatingTextPopup : MonoBehaviour
    {
        private TextMeshPro _tmp;
        private float _elapsed;
        private const float Duration = 0.65f;
        private Vector3 _velocity;

        private void Awake()
        {
            _tmp = GetComponent<TextMeshPro>();
            _velocity = new Vector3(Random.Range(-0.6f, 0.6f), 2.2f, 0f);
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            _elapsed += dt;
            if (_elapsed >= Duration)
            {
                Destroy(gameObject);
                return;
            }

            float t = _elapsed / Duration;
            transform.position += _velocity * dt;
            _velocity.y = Mathf.Lerp(2.2f, 0.2f, t);

            float scale = t < 0.2f ? Mathf.Lerp(0.6f, 1.2f, t / 0.2f) : Mathf.Lerp(1.2f, 0.9f, (t - 0.2f) / 0.8f);
            transform.localScale = Vector3.one * scale;

            if (_tmp != null)
            {
                Color c = _tmp.color;
                c.a = 1f - Mathf.Pow(t, 2f);
                _tmp.color = c;
            }
        }
    }
}
