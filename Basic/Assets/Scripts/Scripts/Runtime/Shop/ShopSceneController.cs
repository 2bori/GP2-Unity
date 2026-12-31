using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ClickShooterGame
{
    /// <summary>
    /// [ShopScene 전용] 공격력/장탄수 강화, 총기 3종(권총/샷건/자동소총) 구매·장착 UI 및 씬 이동만 담당합니다.
    /// </summary>
    public class ShopSceneController : MonoBehaviour
    {
        [Header("Status TMP Texts")]
        public TMP_Text goldText;
        public TMP_Text currentStatsText;

        [Header("Upgrade Buttons & Labels")]
        public Button upgradeDamageButton;
        public TMP_Text upgradeDamageText;
        public Button upgradeMagazineButton;
        public TMP_Text upgradeMagazineText;

        [Header("Weapon Selection Buttons & Labels")]
        public Button pistolButton;
        public TMP_Text pistolButtonText;
        public Button shotgunButton;
        public TMP_Text shotgunButtonText;
        public Button autoRifleButton;
        public TMP_Text autoRifleButtonText;

        [Header("Navigation Buttons")]
        public Button nextRoundButton;
        public Button backToTitleButton;

        private void Start()
        {
            var gm = GameManager.EnsureInstance();

            if (upgradeDamageButton != null)
                upgradeDamageButton.onClick.AddListener(() => gm.UpgradeDamage());

            if (upgradeMagazineButton != null)
                upgradeMagazineButton.onClick.AddListener(() => gm.UpgradeMagazine());

            if (pistolButton != null)
                pistolButton.onClick.AddListener(() => gm.SelectOrBuyWeapon(WeaponType.Pistol));

            if (shotgunButton != null)
                shotgunButton.onClick.AddListener(() => gm.SelectOrBuyWeapon(WeaponType.Shotgun));

            if (autoRifleButton != null)
                autoRifleButton.onClick.AddListener(() => gm.SelectOrBuyWeapon(WeaponType.AutoRifle));

            if (nextRoundButton != null)
                nextRoundButton.onClick.AddListener(() => gm.StartNewRound());

            if (backToTitleButton != null)
                backToTitleButton.onClick.AddListener(() => gm.LoadTitleScene());

            gm.OnDataChanged += RefreshShopUI;
            RefreshShopUI();
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnDataChanged -= RefreshShopUI;
        }

        public void RefreshShopUI()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;

            var curWpn = gm.GetCurrentWeaponConfig();

            if (goldText != null)
                goldText.text = $"보유 자원: {gm.gold} G";

            if (currentStatsText != null)
                currentStatsText.text = $"장착 무기: {curWpn.weaponName} | 공격력: {gm.GetEffectiveDamage()} | 장탄수: {gm.GetEffectiveMagazine()}";

            if (upgradeDamageText != null)
                upgradeDamageText.text = $"공격력 강화 (Lv.{gm.damageUpgradeLevel})\n+{gm.damageBonusPerLevel} DMG ({gm.damageUpgradeCost} G)";

            if (upgradeMagazineText != null)
                upgradeMagazineText.text = $"장탄수 강화 (Lv.{gm.magazineUpgradeLevel})\n+{gm.magazineBonusPerLevel}발 ({gm.magazineUpgradeCost} G)";

            UpdateWeaponLabel(WeaponType.Pistol, pistolButtonText);
            UpdateWeaponLabel(WeaponType.Shotgun, shotgunButtonText);
            UpdateWeaponLabel(WeaponType.AutoRifle, autoRifleButtonText);
        }

        private void UpdateWeaponLabel(WeaponType type, TMP_Text label)
        {
            if (label == null || GameManager.Instance == null) return;
            var w = GameManager.Instance.weapons.Find(x => x.type == type);
            if (w == null) return;

            if (GameManager.Instance.currentWeapon == type)
                label.text = $"{w.weaponName}\n[장착 중]";
            else if (w.isUnlocked)
                label.text = $"{w.weaponName}\n[장착하기]";
            else
                label.text = $"{w.weaponName}\n[구매: {w.unlockCost} G]";
        }
    }
}
