using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MiningClicker
{
    public class ShopSceneController : MonoBehaviour
    {
        [Header("UI References")]
        public TMP_Text totalGoldText;
        public TMP_Text timeUpgradeText;
        public TMP_Text damageUpgradeText;
        public TMP_Text radiusUpgradeText;
        public Button upgradeTimeButton;
        public Button upgradeDamageButton;
        public Button upgradeRadiusButton;
        public Button startNextRoundButton;
        public Button backToTitleButton;

        private GameSessionManager _session;
        private ProceduralAudioPlayer _audio;

        private void Start()
        {
            _session = GameSessionManager.EnsureInstance();
            _audio = gameObject.AddComponent<ProceduralAudioPlayer>();

            upgradeTimeButton.onClick.AddListener(() =>
            {
                if (_session.TryUpgradeTime()) OnUpgradeSuccess(upgradeTimeButton.transform);
            });
            upgradeDamageButton.onClick.AddListener(() =>
            {
                if (_session.TryUpgradeDamage()) OnUpgradeSuccess(upgradeDamageButton.transform);
            });
            upgradeRadiusButton.onClick.AddListener(() =>
            {
                if (_session.TryUpgradeRadius()) OnUpgradeSuccess(upgradeRadiusButton.transform);
            });

            startNextRoundButton.onClick.AddListener(() => _session.LoadScene(SceneNames.Game));
            backToTitleButton.onClick.AddListener(() => _session.LoadScene(SceneNames.Title));

            RefreshShopUI();
        }

        private void OnUpgradeSuccess(Transform buttonTransform)
        {
            if (_audio != null) _audio.PlayUpgrade();
            StartCoroutine(PunchScaleRoutine(buttonTransform));
            StartCoroutine(PunchScaleRoutine(totalGoldText.transform));
            RefreshShopUI();
        }

        private IEnumerator PunchScaleRoutine(Transform target)
        {
            float duration = 0.16f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float punch = 1f + Mathf.Sin((elapsed / duration) * Mathf.PI) * 0.16f;
                target.localScale = Vector3.one * punch;
                yield return null;
            }
            target.localScale = Vector3.one;
        }

        private void RefreshShopUI()
        {
            totalGoldText.text = $"GOLD: {_session.TotalGold}";
            timeUpgradeText.text = $"MINING TIME ({_session.CurrentMaxTime:F0}s)\nCOST: {_session.CurrentTimeCost}G";
            damageUpgradeText.text = $"PICKAXE POWER ({_session.CurrentDamage:F0})\nCOST: {_session.CurrentDamageCost}G";
            radiusUpgradeText.text = $"PICKAXE RANGE ({_session.CurrentRadius:F1}m)\nCOST: {_session.CurrentRadiusCost}G";

            upgradeTimeButton.interactable = _session.TotalGold >= _session.CurrentTimeCost;
            upgradeDamageButton.interactable = _session.TotalGold >= _session.CurrentDamageCost;
            upgradeRadiusButton.interactable = _session.TotalGold >= _session.CurrentRadiusCost;
        }
    }
}
