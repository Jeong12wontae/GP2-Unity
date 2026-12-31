using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

namespace FishingGame
{
    public class TitleController : MonoBehaviour
    {
        public TMP_Text titleText;
        public TMP_Text goldSummaryText;

        private void Start()
        {
            if (goldSummaryText != null)
                goldSummaryText.text = $"Current Gold: {GameSession.Instance.Gold} G";
        }

        public void OnClickStartGame()
        {
            GameSession.Instance.ResetSession();
            SceneManager.LoadScene("PlayScene");
        }

        public void OnClickOpenShop()
        {
            SceneManager.LoadScene("ShopScene");
        }
    }
}
