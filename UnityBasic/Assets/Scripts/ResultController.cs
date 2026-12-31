using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

namespace FishingGame
{
    public class ResultController : MonoBehaviour
    {
        public TMP_Text summaryText;
        public TMP_Text goldText;

        private void Start()
        {
            int count = GameSession.Instance.CaughtFishes.Count;
            string details = "";
            foreach (var f in GameSession.Instance.CaughtFishes)
            {
                details += $"- {f.fishName}: {f.value} G\n";
            }

            int earned = GameSession.Instance.SellAllFish();

            if (summaryText != null)
                summaryText.text = count > 0 ? $"Sold {count} Fish:\n{details}\nEarned: +{earned} G" : "No fish caught this round.";

            if (goldText != null)
                goldText.text = $"Total Gold: {GameSession.Instance.Gold} G";
        }

        public void OnClickGoShop() => SceneManager.LoadScene("ShopScene");

        public void OnClickPlayAgain()
        {
            GameSession.Instance.ResetSession();
            SceneManager.LoadScene("PlayScene");
        }
    }
}
