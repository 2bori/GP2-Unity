using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [SerializeField] private float targetSurvivalTime = 30f;

    private float remainingTime;
    private bool isEnded;
    private bool isVictory;

    private void Awake()
    {
        Instance = this;
        remainingTime = targetSurvivalTime;
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (isEnded)
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            return;
        }

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            isEnded = true;
            isVictory = true;
            Time.timeScale = 0f;
        }
    }

    public void TriggerGameOver()
    {
        if (isEnded) return;
        isEnded = true;
        isVictory = false;
        Time.timeScale = 0f;
    }

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = 28, fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperCenter };
        style.normal.textColor = Color.white;
        GUI.Label(new Rect(Screen.width * 0.5f - 150f, 20f, 300f, 50f), $"남은 시간: {remainingTime:F1}초", style);

        if (isEnded)
        {
            GUIStyle boxStyle = new GUIStyle(GUI.skin.box) { fontSize = 30, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            boxStyle.normal.textColor = isVictory ? Color.green : Color.red;
            string msg = isVictory ? "생존 성공! (30초 달성)" + System.Environment.NewLine + "[R] 키로 재시작" : "게임 오버! (몬스터 충돌)" + System.Environment.NewLine + "[R] 키로 재시작";
            GUI.Box(new Rect(Screen.width * 0.5f - 240f, Screen.height * 0.5f - 75f, 480f, 150f), msg, boxStyle);
        }
    }
}