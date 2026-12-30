using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class VerticalShooterGameManager : MonoBehaviour
{
    public static VerticalShooterGameManager Instance { get; private set; }

    [Header("프리팹 및 머티리얼 참조")]
    public Material spriteLitMat;
    public Sprite squareSprite;
    public GameObject enemyHitVfx;
    public GameObject enemyDestroyVfx;
    public GameObject shockwaveRingVfx;
    public GameObject enemyBulletVfx;

    [Header("TMP 텍스트 및 이미지 UI 참조")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI waveText;
    public TextMeshProUGUI comboText;
    public TextMeshProUGUI playerHpText;
    public Image playerHpFillImage;

    public GameObject bossHpRoot;
    public TextMeshProUGUI bossNameText;
    public Image bossHpFillImage;

    public GameObject centerBannerRoot;
    public TextMeshProUGUI centerBannerText;
    public TextMeshProUGUI subBannerText;

    public bool IsGameEnded { get; private set; } = false;

    private int currentScore = 0;
    private int currentWave = 1;
    private int comboCount = 0;
    private float comboResetTimer = 0f;
    private const float ComboWindow = 3.0f;

    private readonly List<VerticalShooterEnemy> activeEnemies = new List<VerticalShooterEnemy>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        UpdateScoreUI();
        UpdateComboUI();
        UpdatePlayerHP(100f, 100f);
        if (bossHpRoot != null) bossHpRoot.SetActive(false);
        if (centerBannerRoot != null) centerBannerRoot.SetActive(false);

        StartCoroutine(GameWaveLoopRoutine());
    }

    private void Update()
    {
        if (comboCount > 0)
        {
            comboResetTimer -= Time.deltaTime;
            if (comboResetTimer <= 0f)
            {
                comboCount = 0;
                UpdateComboUI();
            }
        }
    }

    private IEnumerator GameWaveLoopRoutine()
    {
        yield return StartCoroutine(RunWave(1, "WAVE 1 - SCOUT SQUAD", 6, VerticalShooterEnemy.EnemyType.Scout, 45f, 2.8f, 100));
        if (IsGameEnded) yield break;

        yield return StartCoroutine(RunWave(2, "WAVE 2 - INTERCEPTORS", 8, VerticalShooterEnemy.EnemyType.ZigZag, 65f, 3.1f, 150));
        if (IsGameEnded) yield break;

        yield return StartCoroutine(RunBossWave(3, "WARNING - DREADNOUGHT BOSS", 650f));
        if (IsGameEnded) yield break;

        TriggerVictory();
    }

    private IEnumerator RunWave(int waveNum, string title, int spawnCount, VerticalShooterEnemy.EnemyType type, float hp, float speed, int score)
    {
        currentWave = waveNum;
        if (waveText != null) waveText.text = $"WAVE {waveNum} / 3";

        yield return StartCoroutine(ShowTemporaryBanner(title, "DEFEAT ALL HOSTILES", 1.8f));

        for (int i = 0; i < spawnCount; i++)
        {
            if (IsGameEnded) yield break;

            float randX = Random.Range(-3.3f, 3.3f);
            Vector3 spawnPos = new Vector3(randX, 5.4f, 0f);
            SpawnEnemy(type, "HOSTILE", spawnPos, new Vector3(0.85f, 0.85f, 1f), new Color(1f, 0.45f, 0.25f, 1f), hp, speed, score);

            yield return new WaitForSeconds(0.85f);
        }

        while (activeEnemies.Count > 0 && !IsGameEnded)
        {
            activeEnemies.RemoveAll(e => e == null);
            yield return null;
        }

        yield return new WaitForSeconds(0.8f);
    }

    private IEnumerator RunBossWave(int waveNum, string warningTitle, float bossHp)
    {
        currentWave = waveNum;
        if (waveText != null) waveText.text = "FINAL BOSS";

        if (VerticalShooterJuiceManager.Instance != null)
        {
            VerticalShooterJuiceManager.Instance.TriggerCameraShake(0.4f, 0.18f);
            VerticalShooterJuiceManager.Instance.FlashScreen(new Color(1f, 0.15f, 0.25f, 0.25f), 0.4f);
        }

        yield return StartCoroutine(ShowTemporaryBanner(warningTitle, "DESTROY THE CORE", 2.2f));

        Vector3 bossSpawnPos = new Vector3(0f, 5.8f, 0f);
        SpawnEnemy(VerticalShooterEnemy.EnemyType.Boss, "CORE DREADNOUGHT", bossSpawnPos, new Vector3(2.2f, 1.4f, 1f), new Color(0.95f, 0.18f, 0.35f, 1f), bossHp, 1.8f, 2000);

        while (activeEnemies.Count > 0 && !IsGameEnded)
        {
            activeEnemies.RemoveAll(e => e == null);
            yield return null;
        }
    }

    private void SpawnEnemy(VerticalShooterEnemy.EnemyType type, string displayName, Vector3 pos, Vector3 scale, Color color, float hp, float speed, int score)
    {
        GameObject go = new GameObject($"Enemy_{type}");
        go.transform.position = pos;
        go.transform.localScale = scale;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = squareSprite;
        sr.material = spriteLitMat;
        sr.color = color;
        sr.sortingOrder = 6;

        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;

        VerticalShooterEnemy enemy = go.AddComponent<VerticalShooterEnemy>();
        enemy.enemyDisplayName = displayName;
        enemy.enemyHitVfxPrefab = enemyHitVfx;
        enemy.enemyDestroyVfxPrefab = enemyDestroyVfx;
        enemy.shockwaveRingPrefab = shockwaveRingVfx;
        enemy.enemyBulletVfxPrefab = enemyBulletVfx;
        enemy.Initialize(type, hp, speed, score);

        activeEnemies.Add(enemy);
    }

    public void OnEnemyRemoved(VerticalShooterEnemy enemy, bool killedByPlayer)
    {
        activeEnemies.Remove(enemy);
        if (killedByPlayer)
        {
            comboCount++;
            comboResetTimer = ComboWindow;
            UpdateComboUI();
        }
    }

    public void AddScore(int pts)
    {
        float multiplier = 1f + Mathf.Min(comboCount * 0.1f, 2.0f);
        currentScore += Mathf.RoundToInt(pts * multiplier);
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"SCORE  {currentScore:D6}";
            if (VerticalShooterJuiceManager.Instance != null)
                VerticalShooterJuiceManager.Instance.PunchScale(scoreText.transform, new Vector3(0.12f, 0.12f, 0f), 0.15f);
        }
    }

    private void UpdateComboUI()
    {
        if (comboText == null) return;

        if (comboCount >= 2)
        {
            comboText.text = $"{comboCount} COMBO!  (x{1f + Mathf.Min(comboCount * 0.1f, 2.0f):F1})";
            if (VerticalShooterJuiceManager.Instance != null)
                VerticalShooterJuiceManager.Instance.PunchScale(comboText.transform, new Vector3(0.2f, 0.2f, 0f), 0.18f);
        }
        else
        {
            comboText.text = "";
        }
    }

    public void UpdatePlayerHP(float current, float max)
    {
        if (playerHpText != null)
            playerHpText.text = $"SHIELD  {Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";

        if (playerHpFillImage != null)
        {
            playerHpFillImage.fillAmount = Mathf.Clamp01(current / Mathf.Max(1f, max));
            if (VerticalShooterJuiceManager.Instance != null)
                VerticalShooterJuiceManager.Instance.PunchScale(playerHpFillImage.transform.parent, new Vector3(0.06f, 0.15f, 0f), 0.15f);
        }
    }

    public void UpdateBossHP(string bossName, float current, float max, bool visible)
    {
        if (bossHpRoot != null)
            bossHpRoot.SetActive(visible);

        if (bossNameText != null)
            bossNameText.text = bossName;

        if (bossHpFillImage != null)
            bossHpFillImage.fillAmount = Mathf.Clamp01(current / Mathf.Max(1f, max));
    }

    private IEnumerator ShowTemporaryBanner(string mainMsg, string subMsg, float duration)
    {
        if (centerBannerRoot != null)
        {
            centerBannerRoot.SetActive(true);
            if (VerticalShooterJuiceManager.Instance != null)
                VerticalShooterJuiceManager.Instance.PunchScale(centerBannerRoot.transform, new Vector3(0.1f, 0.15f, 0f), 0.25f);
        }
        if (centerBannerText != null) centerBannerText.text = mainMsg;
        if (subBannerText != null) subBannerText.text = subMsg;

        yield return new WaitForSeconds(duration);

        if (!IsGameEnded && centerBannerRoot != null)
            centerBannerRoot.SetActive(false);
    }

    public void TriggerVictory()
    {
        IsGameEnded = true;
        if (centerBannerRoot != null)
        {
            centerBannerRoot.SetActive(true);
            if (VerticalShooterJuiceManager.Instance != null)
                VerticalShooterJuiceManager.Instance.PunchScale(centerBannerRoot.transform, new Vector3(0.15f, 0.2f, 0f), 0.3f);
        }
        if (centerBannerText != null) centerBannerText.text = "STAGE CLEAR";
        if (subBannerText != null) subBannerText.text = $"FINAL SCORE : {currentScore:D6}   [PRESS R TO RESTART]";
    }

    public void TriggerGameOver()
    {
        IsGameEnded = true;
        if (centerBannerRoot != null)
        {
            centerBannerRoot.SetActive(true);
            if (VerticalShooterJuiceManager.Instance != null)
                VerticalShooterJuiceManager.Instance.PunchScale(centerBannerRoot.transform, new Vector3(0.15f, 0.2f, 0f), 0.3f);
        }
        if (centerBannerText != null) centerBannerText.text = "MISSION FAILED";
        if (subBannerText != null) subBannerText.text = $"SCORE : {currentScore:D6}   [PRESS R TO RETRY]";
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
