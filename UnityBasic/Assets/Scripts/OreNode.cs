using System;
using System.Collections;
using UnityEngine;

namespace MiningClicker
{
    [RequireComponent(typeof(Collider2D))]
    public class OreNode : MonoBehaviour
    {
        private float _maxHp;
        private float _currentHp;
        private int _goldReward;
        private Color _baseColor;
        private SpriteRenderer _spriteRenderer;
        private Vector3 _baseScale;
        private Vector3 _originPos;
        private Action<OreNode, int, Color> _onMinedCallback;
        private Action<Vector3, float, Color> _onDamagedCallback;
        private Coroutine _hitAnimRoutine;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _baseScale = transform.localScale;
        }

        public void Initialize(OreData data, Action<OreNode, int, Color> onMined, Action<Vector3, float, Color> onDamaged = null)
        {
            _maxHp = data.maxHp;
            _currentHp = data.maxHp;
            _goldReward = data.goldReward;
            _baseColor = data.color;
            _onMinedCallback = onMined;
            _onDamagedCallback = onDamaged;
            _originPos = transform.position;

            if (_spriteRenderer != null)
            {
                _spriteRenderer.color = _baseColor;
            }

            StartCoroutine(SpawnPopRoutine());
        }

        public void TakeDamage(float amount)
        {
            if (_currentHp <= 0f) return;

            _currentHp -= amount;
            _onDamagedCallback?.Invoke(transform.position, amount, _baseColor);

            if (_currentHp <= 0f)
            {
                _onMinedCallback?.Invoke(this, _goldReward, _baseColor);
                return;
            }

            if (_hitAnimRoutine != null) StopCoroutine(_hitAnimRoutine);
            _hitAnimRoutine = StartCoroutine(HitSquashAndFlashRoutine());
        }

        private IEnumerator SpawnPopRoutine()
        {
            float duration = 0.18f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                float overshoot = Mathf.Sin(t * Mathf.PI * 0.75f) * 1.15f;
                transform.localScale = _baseScale * Mathf.Min(overshoot, 1f + (1f - t) * 0.2f);
                yield return null;
            }
            transform.localScale = _baseScale;
        }

        private IEnumerator HitSquashAndFlashRoutine()
        {
            float ratio = Mathf.Clamp01(_currentHp / _maxHp);
            Vector3 targetScale = _baseScale * Mathf.Lerp(0.72f, 1f, ratio);

            if (_spriteRenderer != null) _spriteRenderer.color = Color.white;

            float duration = 0.09f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;

                float punch = Mathf.Sin(t * Mathf.PI);
                transform.localScale = new Vector3(
                    targetScale.x * (1f + 0.22f * punch),
                    targetScale.y * (1f - 0.22f * punch),
                    targetScale.z
                );

                Vector2 jitter = UnityEngine.Random.insideUnitCircle * (0.08f * (1f - t));
                transform.position = _originPos + new Vector3(jitter.x, jitter.y, 0f);

                if (_spriteRenderer != null && t > 0.45f)
                {
                    _spriteRenderer.color = _baseColor;
                }
                yield return null;
            }

            transform.localScale = targetScale;
            transform.position = _originPos;
            if (_spriteRenderer != null) _spriteRenderer.color = _baseColor;
        }
    }
}
