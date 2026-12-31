using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ClickShooterGame
{
    /// <summary>
    /// 씬 간 유지되는 전역 데이터(골드, 무기/업그레이드, 라운드 결과, 환경설정) 및 씬 전환만 담당합니다.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Game Flow Settings")]
        public float roundDuration = 30f;
        public int gold = 100;
        public int lastEarnedGold = 0;
        public int lastKillCount = 0;

        [Header("User Settings (Title Option)")]
        [Range(0f, 1f)] public float masterVolume = 0.8f;
        [Range(0.5f, 2.0f)] public float aimAssistRadius = 0.5f;

        [Header("Upgrade Levels")]
        public int damageUpgradeLevel = 0;
        public int magazineUpgradeLevel = 0;
        public int damageUpgradeCost = 50;
        public int magazineUpgradeCost = 50;
        public int damageBonusPerLevel = 5;
        public int magazineBonusPerLevel = 3;

        [Header("Weapon Definitions")]
        public WeaponType currentWeapon = WeaponType.Pistol;
        public List<WeaponConfig> weapons = new List<WeaponConfig>();

        public event Action OnDataChanged;

        public static GameManager EnsureInstance()
        {
            if (Instance != null) return Instance;

            GameObject go = new GameObject("GameManager");
            GameManager gm = go.AddComponent<GameManager>();
            return gm;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (weapons == null || weapons.Count == 0)
            {
                InitializeDefaultWeapons();
            }

            AudioListener.volume = masterVolume;
        }

        public void InitializeDefaultWeapons()
        {
            weapons = new List<WeaponConfig>
            {
                new WeaponConfig
                {
                    type = WeaponType.Pistol,
                    weaponName = "권총 (Pistol)",
                    baseDamage = 25,
                    baseMagazine = 12,
                    fireInterval = 0.25f,
                    pelletCount = 1,
                    spreadRadius = 0.05f,
                    unlockCost = 0,
                    isUnlocked = true
                },
                new WeaponConfig
                {
                    type = WeaponType.Shotgun,
                    weaponName = "샷건 (Shotgun)",
                    baseDamage = 18,
                    baseMagazine = 6,
                    fireInterval = 0.7f,
                    pelletCount = 5,
                    spreadRadius = 0.85f,
                    unlockCost = 150,
                    isUnlocked = false
                },
                new WeaponConfig
                {
                    type = WeaponType.AutoRifle,
                    weaponName = "자동소총 (Auto Rifle)",
                    baseDamage = 15,
                    baseMagazine = 30,
                    fireInterval = 0.1f,
                    pelletCount = 1,
                    spreadRadius = 0.15f,
                    unlockCost = 300,
                    isUnlocked = false
                }
            };
        }

        public void LoadTitleScene()
        {
            SceneManager.LoadScene(SceneNames.Title);
        }

        public void StartNewRound()
        {
            lastEarnedGold = 0;
            lastKillCount = 0;
            SceneManager.LoadScene(SceneNames.Game);
        }

        public void CompleteRoundAndGoResult()
        {
            gold += lastEarnedGold;
            SceneManager.LoadScene(SceneNames.Result);
        }

        public void LoadShopScene()
        {
            SceneManager.LoadScene(SceneNames.Shop);
        }

        public void RegisterEnemyKill(int rewardGold)
        {
            lastKillCount++;
            lastEarnedGold += rewardGold;
            OnDataChanged?.Invoke();
        }

        public WeaponConfig GetCurrentWeaponConfig()
        {
            foreach (var w in weapons)
            {
                if (w.type == currentWeapon) return w;
            }
            return weapons[0];
        }

        public int GetEffectiveDamage()
        {
            var cfg = GetCurrentWeaponConfig();
            return cfg.baseDamage + (damageUpgradeLevel * damageBonusPerLevel);
        }

        public int GetEffectiveMagazine()
        {
            var cfg = GetCurrentWeaponConfig();
            return cfg.baseMagazine + (magazineUpgradeLevel * magazineBonusPerLevel);
        }

        public bool UpgradeDamage()
        {
            if (gold < damageUpgradeCost) return false;
            gold -= damageUpgradeCost;
            damageUpgradeLevel++;
            damageUpgradeCost = Mathf.RoundToInt(damageUpgradeCost * 1.4f);
            OnDataChanged?.Invoke();
            return true;
        }

        public bool UpgradeMagazine()
        {
            if (gold < magazineUpgradeCost) return false;
            gold -= magazineUpgradeCost;
            magazineUpgradeLevel++;
            magazineUpgradeCost = Mathf.RoundToInt(magazineUpgradeCost * 1.4f);
            OnDataChanged?.Invoke();
            return true;
        }

        public bool SelectOrBuyWeapon(WeaponType type)
        {
            WeaponConfig target = weapons.Find(w => w.type == type);
            if (target == null) return false;

            if (target.isUnlocked)
            {
                currentWeapon = type;
                OnDataChanged?.Invoke();
                return true;
            }

            if (gold >= target.unlockCost)
            {
                gold -= target.unlockCost;
                target.isUnlocked = true;
                currentWeapon = type;
                OnDataChanged?.Invoke();
                return true;
            }

            return false;
        }

        public void SetMasterVolume(float val)
        {
            masterVolume = Mathf.Clamp01(val);
            AudioListener.volume = masterVolume;
        }

        public void SetRoundDuration(float sec)
        {
            roundDuration = Mathf.Clamp(sec, 10f, 120f);
        }
    }
}
