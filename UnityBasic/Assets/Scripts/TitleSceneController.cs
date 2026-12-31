using UnityEngine;
using UnityEngine.UI;

namespace MiningClicker
{
    public class TitleSceneController : MonoBehaviour
    {
        [Header("UI References")]
        public Button startButton;
        public Button openSettingsButton;
        public Button closeSettingsButton;
        public GameObject settingsPopup;
        public Slider volumeSlider;
        public Toggle shakeToggle;

        private GameSessionManager _session;

        private void Start()
        {
            _session = GameSessionManager.EnsureInstance();

            if (settingsPopup != null) settingsPopup.SetActive(false);

            startButton.onClick.AddListener(() => _session.LoadScene(SceneNames.Game));
            openSettingsButton.onClick.AddListener(() => settingsPopup.SetActive(true));
            closeSettingsButton.onClick.AddListener(() => settingsPopup.SetActive(false));

            volumeSlider.value = _session.masterVolume;
            volumeSlider.onValueChanged.AddListener(v => _session.SetVolume(v));

            shakeToggle.isOn = _session.screenShakeEnabled;
            shakeToggle.onValueChanged.AddListener(v => _session.SetScreenShake(v));
        }
    }
}
