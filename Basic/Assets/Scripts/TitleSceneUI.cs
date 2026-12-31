using UnityEngine;
using UnityEngine.UI;

public class TitleSceneUI : MonoBehaviour
{
    public Button startButton;

    private void Start()
    {
        if (startButton != null)
        {
            startButton.onClick.AddListener(() => GameBootstrap.Instance.StartNewGame());
        }
    }
}
