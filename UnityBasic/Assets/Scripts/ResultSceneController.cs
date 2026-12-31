using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MiningClicker
{
    public class ResultSceneController : MonoBehaviour
    {
        [Header("UI References")]
        public TMP_Text minedOresText;
        public TMP_Text earnedGoldText;
        public TMP_Text totalGoldText;
        public Button goToShopButton;
        public Button retryGameButton;
        public Button backToTitleButton;

        private GameSessionManager _session;

        private void Start()
        {
            _session = GameSessionManager.EnsureInstance();

            goToShopButton.onClick.AddListener(() => _session.LoadScene(SceneNames.Shop));
            retryGameButton.onClick.AddListener(() => _session.LoadScene(SceneNames.Game));
            backToTitleButton.onClick.AddListener(() => _session.LoadScene(SceneNames.Title));

            StartCoroutine(AnimateCountUpRoutine());
        }

        private IEnumerator AnimateCountUpRoutine()
        {
            float duration = 0.65f;
            float elapsed = 0f;
            int targetOres = _session.LastSessionOresMined;
            int targetEarned = _session.LastSessionGold;
            int startTotal = Mathf.Max(0, _session.TotalGold - targetEarned);
            int targetTotal = _session.TotalGold;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = 1f - Mathf.Pow(1f - Mathf.Clamp01(elapsed / duration), 3f);

                minedOresText.text = $"MINED ORES: {Mathf.RoundToInt(Mathf.Lerp(0, targetOres, t))}";
                earnedGoldText.text = $"EARNED GOLD: +{Mathf.RoundToInt(Mathf.Lerp(0, targetEarned, t))}";
                totalGoldText.text = $"TOTAL GOLD: {Mathf.RoundToInt(Mathf.Lerp(startTotal, targetTotal, t))}";
                yield return null;
            }

            minedOresText.text = $"MINED ORES: {targetOres}";
            earnedGoldText.text = $"EARNED GOLD: +{targetEarned}";
            totalGoldText.text = $"TOTAL GOLD: {targetTotal}";
        }
    }
}
