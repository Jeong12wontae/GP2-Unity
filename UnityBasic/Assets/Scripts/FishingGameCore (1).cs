using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FishingGame
{
    [Serializable]
    public class FishEntry
    {
        public string fishName;
        public int value;
        public float minRodPower;
        public float catchWeight;
        public string colorHex = "#44FF88";
    }

    public class GameSession
    {
        private static GameSession _instance;
        public static GameSession Instance => _instance ??= new GameSession();

        public int Gold = 0;
        public int RodLevel = 1;
        public int BaitLevel = 1;
        public List<FishEntry> CaughtFishes = new List<FishEntry>();

        public float RodPower => 10f + (RodLevel - 1) * 15f;
        public float BiteSpeedMultiplier => 1f + (BaitLevel - 1) * 0.25f;
        public int RodUpgradeCost => RodLevel * 50;
        public int BaitUpgradeCost => BaitLevel * 40;

        public void ResetSession()
        {
            CaughtFishes.Clear();
        }

        public int SellAllFish()
        {
            int total = 0;
            foreach (var f in CaughtFishes) total += f.value;
            Gold += total;
            CaughtFishes.Clear();
            return total;
        }
    }

    public static class GameBootstrap
    {
        public static InputAction FishClickAction { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            if (FishClickAction == null)
            {
                FishClickAction = new InputAction(
                    name: "FishClick",
                    type: InputActionType.Button,
                    binding: "<Mouse>/leftButton"
                );
                FishClickAction.Enable();
            }
        }
    }
}
