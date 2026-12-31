using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopSceneUI : MonoBehaviour
{
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI statsText;
    public Button upgradeDamageBtn;
    public Button upgradeFireRateBtn;
    public Button nextWaveBtn;

    private void Start()
    {
        upgradeDamageBtn.onClick.AddListener(BuyDamage);
        upgradeFireRateBtn.onClick.AddListener(BuyFireRate);
        nextWaveBtn.onClick.AddListener(() => GameBootstrap.Instance.ProceedToNextWave());
        RefreshUI();
    }

    private void BuyDamage()
    {
        var gm = GameBootstrap.Instance;
        if (gm != null && gm.gold >= gm.DamageUpgradeCost)
        {
            gm.gold -= gm.DamageUpgradeCost;
            gm.damageLevel++;
            RefreshUI();
        }
    }

    private void BuyFireRate()
    {
        var gm = GameBootstrap.Instance;
        if (gm != null && gm.gold >= gm.FireRateUpgradeCost)
        {
            gm.gold -= gm.FireRateUpgradeCost;
            gm.fireRateLevel++;
            RefreshUI();
        }
    }

    private void RefreshUI()
    {
        var gm = GameBootstrap.Instance;
        if (gm == null) return;
        goldText.text = $"GOLD: {gm.gold}";
        statsText.text = $"DMG Lv.{gm.damageLevel} ({gm.CurrentDamage})  |  FIRE RATE Lv.{gm.fireRateLevel} ({gm.CurrentFireInterval:F2}s)";
        upgradeDamageBtn.GetComponentInChildren<TextMeshProUGUI>().text = $"UPGRADE DMG ({gm.DamageUpgradeCost}G)";
        upgradeFireRateBtn.GetComponentInChildren<TextMeshProUGUI>().text = $"UPGRADE SPD ({gm.FireRateUpgradeCost}G)";
    }
}
