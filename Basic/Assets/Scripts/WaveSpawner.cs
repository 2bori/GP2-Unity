using System.Collections;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject bossPrefab;
    public float spawnRadius = 16f;

    public static int ActiveEnemies = 0;

    private bool waveFinishedSpawning = false;
    private bool transitioning = false;

    private void Start()
    {
        ActiveEnemies = 0;
        int wave = GameBootstrap.Instance != null ? GameBootstrap.Instance.currentWave : 1;
        StartCoroutine(SpawnWaveRoutine(wave));
    }

    private IEnumerator SpawnWaveRoutine(int wave)
    {
        if (wave == 5)
        {
            SpawnUnit(bossPrefab, wave);
            for (int i = 0; i < 4; i++)
            {
                yield return new WaitForSeconds(1.2f);
                SpawnUnit(enemyPrefab, wave);
            }
        }
        else
        {
            int count = 4 + wave * 3;
            for (int i = 0; i < count; i++)
            {
                SpawnUnit(enemyPrefab, wave);
                yield return new WaitForSeconds(Mathf.Max(0.35f, 1.1f - wave * 0.15f));
            }
        }
        waveFinishedSpawning = true;
    }

    private void SpawnUnit(GameObject prefab, int wave)
    {
        if (prefab == null) return;
        Vector2 circle = Random.insideUnitCircle.normalized * spawnRadius;
        Vector3 pos = new Vector3(circle.x, 1f, circle.y);
        GameObject obj = Instantiate(prefab, pos, Quaternion.identity);

        if (obj.TryGetComponent<EnemyAI>(out var ai)) ai.SetupSpeed(wave);
        if (obj.TryGetComponent<EnemyHealth>(out var hp)) hp.SetupHealthAndReward(wave);

        ActiveEnemies++;
    }

    private void Update()
    {
        if (waveFinishedSpawning && ActiveEnemies <= 0 && !transitioning)
        {
            transitioning = true;
            Invoke(nameof(CompleteWave), 1.2f);
        }
    }

    private void CompleteWave()
    {
        if (GameBootstrap.Instance != null)
        {
            GameBootstrap.Instance.OnWaveCleared();
        }
    }
}
