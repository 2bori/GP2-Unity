using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ClickShooterGame
{
    /// <summary>
    /// [ResultScene 전용] 라운드 처치 수와 획득 자원 표시 및 상점/타이틀 이동 버튼만 담당합니다.
    /// </summary>
    public class ResultSceneController : MonoBehaviour
    {
        [Header("Result TMP Texts")]
        public TMP_Text killsText;
        public TMP_Text earnedGoldText;
        public TMP_Text totalGoldText;

        [Header("Navigation Buttons")]
        public Button goToShopButton;
        public Button backToTitleButton;

        private void Start()
        {
            var gm = GameManager.EnsureInstance();

            if (killsText != null)
                killsText.text = $"처치한 적: {gm.lastKillCount} 마리";

            if (earnedGoldText != null)
                earnedGoldText.text = $"이번 라운드 획득 자원: +{gm.lastEarnedGold} G";

            if (totalGoldText != null)
                totalGoldText.text = $"총 보유 자원: {gm.gold} G";

            if (goToShopButton != null)
                goToShopButton.onClick.AddListener(() => gm.LoadShopScene());

            if (backToTitleButton != null)
                backToTitleButton.onClick.AddListener(() => gm.LoadTitleScene());
        }
    }
}
