using System;
using UnityEngine;

namespace WeaponClicker
{
    [Serializable]
    public class GameStateData
    {
        public int gold = 100;
        public int targetGold = 5000;
        public int weaponLevel = 0;
        public float bonusSuccessRate = 0f;
        public int shieldCount = 0;
        public int charmCost = 150;
        public int shieldCost = 200;
        public string lastMessage = "좌클릭으로 무기를 강화하세요!";

        public int GetUpgradeCost() => 10 * (weaponLevel + 1);
        public float GetSuccessRate() => Mathf.Clamp(0.85f - (weaponLevel * 0.08f) + bonusSuccessRate, 0.1f, 0.99f);
        public int GetSellPrice() => weaponLevel == 0 ? 5 : Mathf.RoundToInt(15 * Mathf.Pow(1.8f, weaponLevel));
    }
}
