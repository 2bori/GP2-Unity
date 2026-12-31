using UnityEngine;
using UnityEngine.SceneManagement;

public class GameBootstrap : MonoBehaviour
{
    public static GameBootstrap Instance { get; private set; }

    [Header("Wave & Progress")]
    public int currentWave = 1;
    public int maxWaves = 5;
    public int gold = 0;
    public bool isVictory = false;

    [Header("Player Stats")]
    public int playerMaxHp = 100;
    public int playerCurrentHp = 100;
    public int damageLevel = 1;
    public int fireRateLevel = 1;

    public float CurrentDamage => 15f + (damageLevel - 1) * 10f;
    public float CurrentFireInterval => Mathf.Max(0.08f, 0.35f - (fireRateLevel - 1) * 0.05f);
    public int DamageUpgradeCost => damageLevel * 50;
    public int FireRateUpgradeCost => fireRateLevel * 50;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void StartNewGame()
    {
        currentWave = 1;
        gold = 0;
        damageLevel = 1;
        fireRateLevel = 1;
        playerCurrentHp = playerMaxHp;
        isVictory = false;
        SceneManager.LoadScene("GameScene");
    }

    public void OnWaveCleared()
    {
        if (currentWave >= maxWaves)
        {
            isVictory = true;
            SceneManager.LoadScene("ResultScene");
        }
        else
        {
            SceneManager.LoadScene("ShopScene");
        }
    }

    public void ProceedToNextWave()
    {
        currentWave++;
        playerCurrentHp = Mathf.Min(playerMaxHp, playerCurrentHp + 20);
        SceneManager.LoadScene("GameScene");
    }

    public void OnPlayerDead()
    {
        isVictory = false;
        SceneManager.LoadScene("ResultScene");
    }

    public void ReturnToTitle()
    {
        SceneManager.LoadScene("TitleScene");
    }
}
