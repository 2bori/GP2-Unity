using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ResultSceneUI : MonoBehaviour
{
    public TextMeshProUGUI resultTitleText;
    public TextMeshProUGUI summaryText;
    public Button titleButton;

    private void Start()
    {
        var gm = GameBootstrap.Instance;
        if (gm != null)
        {
            resultTitleText.text = gm.isVictory ? "VICTORY! ALL WAVES CLEARED" : "GAME OVER";
            resultTitleText.color = gm.isVictory ? Color.green : Color.red;
            summaryText.text = $"Reached Wave: {gm.currentWave} / {gm.maxWaves}  |  Remaining Gold: {gm.gold}";
        }
        titleButton.onClick.AddListener(() => GameBootstrap.Instance.ReturnToTitle());
    }
}
