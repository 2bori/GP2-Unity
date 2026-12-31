using UnityEngine;
using TMPro;

public class GameSceneUI : MonoBehaviour
{
    public TextMeshProUGUI waveText;
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI centerBannerText;

    private void Start()
    {
        if (GameBootstrap.Instance != null && GameBootstrap.Instance.currentWave == 5 && centerBannerText != null)
        {
            centerBannerText.text = "WARNING: BOSS WAVE!";
        }
    }

    private void Update()
    {
        if (GameBootstrap.Instance == null) return;
        var gm = GameBootstrap.Instance;
        waveText.text = $"WAVE {gm.currentWave} / {gm.maxWaves}";
        goldText.text = $"GOLD: {gm.gold}";
        hpText.text = $"HP: {gm.playerCurrentHp} / {gm.playerMaxHp}";
    }
}
