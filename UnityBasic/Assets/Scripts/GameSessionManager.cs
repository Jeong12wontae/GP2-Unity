using UnityEngine;
using UnityEngine.SceneManagement;

namespace MiningClicker
{
    public class GameSessionManager : MonoBehaviour
    {
        public static GameSessionManager Instance { get; private set; }

        [Header("Base Stats")]
        public float baseMiningTime = 15f;
        public float basePickaxeDamage = 10f;
        public float basePickaxeRadius = 0.8f;

        [Header("Upgrade Increments")]
        public float timeUpgradeAmount = 5f;
        public float damageUpgradeAmount = 5f;
        public float radiusUpgradeAmount = 0.3f;

        [Header("Upgrade Costs")]
        public int timeUpgradeCost = 20;
        public int damageUpgradeCost = 15;
        public int radiusUpgradeCost = 25;
        public float costMultiplier = 1.4f;

        [Header("Settings")]
        [Range(0f, 1f)] public float masterVolume = 0.8f;
        public bool screenShakeEnabled = true;

        public int TotalGold { get; private set; }
        public int LastSessionGold { get; private set; }
        public int LastSessionOresMined { get; private set; }

        public int TimeLevel { get; private set; }
        public int DamageLevel { get; private set; }
        public int RadiusLevel { get; private set; }

        public float CurrentMaxTime => baseMiningTime + (TimeLevel * timeUpgradeAmount);
        public float CurrentDamage => basePickaxeDamage + (DamageLevel * damageUpgradeAmount);
        public float CurrentRadius => basePickaxeRadius + (RadiusLevel * radiusUpgradeAmount);

        public int CurrentTimeCost => Mathf.RoundToInt(timeUpgradeCost * Mathf.Pow(costMultiplier, TimeLevel));
        public int CurrentDamageCost => Mathf.RoundToInt(damageUpgradeCost * Mathf.Pow(costMultiplier, DamageLevel));
        public int CurrentRadiusCost => Mathf.RoundToInt(radiusUpgradeCost * Mathf.Pow(costMultiplier, RadiusLevel));

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            AudioListener.volume = masterVolume;
        }

        public static GameSessionManager EnsureInstance()
        {
            if (Instance != null) return Instance;
            var obj = new GameObject("GameSessionManager");
            return obj.AddComponent<GameSessionManager>();
        }

        public void RecordSessionResult(int earnedGold, int minedOres)
        {
            LastSessionGold = earnedGold;
            LastSessionOresMined = minedOres;
            TotalGold += earnedGold;
        }

        public bool TryUpgradeTime()
        {
            int cost = CurrentTimeCost;
            if (TotalGold < cost) return false;
            TotalGold -= cost;
            TimeLevel++;
            return true;
        }

        public bool TryUpgradeDamage()
        {
            int cost = CurrentDamageCost;
            if (TotalGold < cost) return false;
            TotalGold -= cost;
            DamageLevel++;
            return true;
        }

        public bool TryUpgradeRadius()
        {
            int cost = CurrentRadiusCost;
            if (TotalGold < cost) return false;
            TotalGold -= cost;
            RadiusLevel++;
            return true;
        }

        public void SetVolume(float volume)
        {
            masterVolume = Mathf.Clamp01(volume);
            AudioListener.volume = masterVolume;
        }

        public void SetScreenShake(bool enabled)
        {
            screenShakeEnabled = enabled;
        }

        public void LoadScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}
