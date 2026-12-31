using UnityEngine;
using TMPro;

namespace ClickShooterGame
{
    /// <summary>
    /// [GameScene 전용] 전투 중 TMP HUD(남은 시간, 무기명, 획득 골드, 탄약) 표시만 담당합니다.
    /// </summary>
    public class GameHUDController : MonoBehaviour
    {
        [Header("HUD TMP Texts")]
        public TMP_Text timerText;
        public TMP_Text weaponNameText;
        public TMP_Text sessionGoldText;
        public TMP_Text ammoText;

        [Header("References")]
        public GameRoundController roundController;
        public WeaponController weaponController;

        private void Start()
        {
            var gm = GameManager.EnsureInstance();

            if (weaponNameText != null)
                weaponNameText.text = $"무기: {gm.GetCurrentWeaponConfig().weaponName}";

            RefreshGoldUI();
            gm.OnDataChanged += RefreshGoldUI;

            if (roundController != null)
                roundController.OnTimeUpdated += UpdateTimerUI;

            if (weaponController != null)
                weaponController.OnAmmoChanged += UpdateAmmoUI;
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnDataChanged -= RefreshGoldUI;

            if (roundController != null)
                roundController.OnTimeUpdated -= UpdateTimerUI;

            if (weaponController != null)
                weaponController.OnAmmoChanged -= UpdateAmmoUI;
        }

        private void UpdateTimerUI(float remaining)
        {
            if (timerText != null)
                timerText.text = $"남은 시간: {remaining:F1}s";
        }

        private void UpdateAmmoUI(int current, int max, bool reloading)
        {
            if (ammoText != null)
                ammoText.text = reloading ? "재장전 중..." : $"탄약: {current} / {max}";
        }

        private void RefreshGoldUI()
        {
            if (sessionGoldText != null && GameManager.Instance != null)
                sessionGoldText.text = $"획득 골드: {GameManager.Instance.lastEarnedGold} G";
        }
    }
}
