using System;
using UnityEngine;

namespace MiningClicker
{
    public static class SceneNames
    {
        public const string Title = "TitleScene";
        public const string Game = "GameScene";
        public const string Result = "ResultScene";
        public const string Shop = "ShopScene";
    }

    [Serializable]
    public struct OreData
    {
        public string oreName;
        public float maxHp;
        public int goldReward;
        public Color color;
    }
}
