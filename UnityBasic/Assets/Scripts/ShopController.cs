using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

namespace FishingGame
{
    public class ShopController : MonoBehaviour
    {
        public TMP_Text goldText;
        public TMP_Text rodInfoText;
        public TMP_Text baitInfoText;

        private void Start()
        {
            RefreshUI();
        }

        public void OnClickUpgradeRod()
        {
            var s = GameSession.Instance;
            if (s.Gold >= s.RodUpgradeCost)
            {
                s.Gold -= s.RodUpgradeCost;
                s.RodLevel++;
                RefreshUI();
            }
        }

        public void OnClickUpgradeBait()
        {
            var s = GameSession.Instance;
            if (s.Gold >= s.BaitUpgradeCost)
            {
                s.Gold -= s.BaitUpgradeCost;
                s.BaitLevel++;
                RefreshUI();
            }
        }

        public void OnClickPlay()
        {
            GameSession.Instance.ResetSession();
            SceneManager.LoadScene("PlayScene");
        }

        public void OnClickTitle()
        {
            SceneManager.LoadScene("TitleScene");
        }

        private void RefreshUI()
        {
            var s = GameSession.Instance;
            if (goldText != null) goldText.text = $"Gold: {s.Gold} G";
            if (rodInfoText != null) rodInfoText.text = $"Rod Lv.{s.RodLevel} (Power: {s.RodPower}) - Cost: {s.RodUpgradeCost} G";
            if (baitInfoText != null) baitInfoText.text = $"Bait Lv.{s.BaitLevel} (Speed: x{s.BiteSpeedMultiplier:F2}) - Cost: {s.BaitUpgradeCost} G";
        }
    }
}
