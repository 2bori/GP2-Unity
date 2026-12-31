using System;

namespace ClickShooterGame
{
    public enum WeaponType
    {
        Pistol = 0,
        Shotgun = 1,
        AutoRifle = 2
    }

    [Serializable]
    public class WeaponConfig
    {
        public WeaponType type;
        public string weaponName;
        public int baseDamage;
        public int baseMagazine;
        public float fireInterval;
        public int pelletCount;
        public float spreadRadius;
        public int unlockCost;
        public bool isUnlocked;
    }

    public static class SceneNames
    {
        public const string Title = "TitleScene";
        public const string Game = "GameScene";
        public const string Result = "ResultScene";
        public const string Shop = "ShopScene";
    }
}
