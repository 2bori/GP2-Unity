using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ClickShooterGame
{
    /// <summary>
    /// [TitleScene 전용] 타이틀 화면의 게임 시작 버튼 및 설정 팝업 UI 제어만 담당합니다.
    /// </summary>
    public class TitleSceneController : MonoBehaviour
    {
        [Header("Title UI")]
        public Button startButton;
        public Button openSettingsButton;
        public TMP_Text currentGoldSummaryText;

        [Header("Settings Popup UI")]
        public GameObject settingsPopupPanel;
        public Button closeSettingsButton;
        public Slider volumeSlider;
        public TMP_Text volumeValueText;
        public Slider durationSlider;
        public TMP_Text durationValueText;

        private void Awake()
        {
            GameManager.EnsureInstance();
        }

        private void Start()
        {
            var gm = GameManager.Instance;

            if (settingsPopupPanel != null)
                settingsPopupPanel.SetActive(false);

            if (startButton != null)
                startButton.onClick.AddListener(() => gm.StartNewRound());

            if (openSettingsButton != null)
                openSettingsButton.onClick.AddListener(() => { if (settingsPopupPanel != null) settingsPopupPanel.SetActive(true); });

            if (closeSettingsButton != null)
                closeSettingsButton.onClick.AddListener(() => { if (settingsPopupPanel != null) settingsPopupPanel.SetActive(false); });

            if (volumeSlider != null)
            {
                volumeSlider.value = gm.masterVolume;
                UpdateVolumeUI(gm.masterVolume);
                volumeSlider.onValueChanged.AddListener(val =>
                {
                    gm.SetMasterVolume(val);
                    UpdateVolumeUI(val);
                });
            }

            if (durationSlider != null)
            {
                durationSlider.value = gm.roundDuration;
                UpdateDurationUI(gm.roundDuration);
                durationSlider.onValueChanged.AddListener(val =>
                {
                    gm.SetRoundDuration(val);
                    UpdateDurationUI(val);
                });
            }

            if (currentGoldSummaryText != null)
                currentGoldSummaryText.text = $"보유 자원: {gm.gold} G";
        }

        private void UpdateVolumeUI(float val)
        {
            if (volumeValueText != null)
                volumeValueText.text = $"볼륨: {Mathf.RoundToInt(val * 100)}%";
        }

        private void UpdateDurationUI(float sec)
        {
            if (durationValueText != null)
                durationValueText.text = $"라운드 시간: {Mathf.RoundToInt(sec)}초";
        }
    }
}
