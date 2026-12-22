using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterSpawner2D : MonoBehaviour
{
    [SerializeField] private List<GameObject> monsterPrefabs = new List<GameObject>();
    [SerializeField] private float spawnInterval = 5f;
    [SerializeField] private int maxMonsterCount = 20;
    [SerializeField] private Vector2 spawnAreaMin = new Vector2(-9f, -9f);
    [SerializeField] private Vector2 spawnAreaMax = new Vector2(9f, 9f);
    [SerializeField] private float minDistanceFromPlayer = 3.5f;
    [SerializeField] private float checkRadius = 0.6f;
    [SerializeField] private LayerMask obstacleLayer = ~0;

    private Transform playerTransform;
    private readonly List<GameObject> spawned = new List<GameObject>();

    private void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) playerTransform = p.transform;
        SpawnMonster();
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(spawnInterval);
        while (true)
        {
            yield return wait;
            spawned.RemoveAll(m => m == null);
            if (spawned.Count < maxMonsterCount) SpawnMonster();
        }
    }

    private void SpawnMonster()
    {
        if (monsterPrefabs == null || monsterPrefabs.Count == 0) return;

        for (int i = 0; i < 30; i++)
        {
            Vector2 pos = new Vector2(Random.Range(spawnAreaMin.x, spawnAreaMax.x), Random.Range(spawnAreaMin.y, spawnAreaMax.y));
            if (playerTransform != null && Vector2.Distance(pos, playerTransform.position) < minDistanceFromPlayer) continue;

            if (Physics2D.OverlapCircle(pos, checkRadius, obstacleLayer) == null)
            {
                GameObject prefab = monsterPrefabs[Random.Range(0, monsterPrefabs.Count)];
                if (prefab != null) spawned.Add(Instantiate(prefab, pos, Quaternion.identity));
                return;
            }
        }
    }
}