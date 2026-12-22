using System.Collections;
using UnityEngine;

public class ItemSpawner2D : MonoBehaviour
{
    [SerializeField] private GameObject speedItemPrefab;
    [SerializeField] private float spawnInterval = 6f;
    [SerializeField] private Vector2 spawnAreaMin = new Vector2(-9f, -9f);
    [SerializeField] private Vector2 spawnAreaMax = new Vector2(9f, 9f);
    [SerializeField] private float checkRadius = 0.5f;
    [SerializeField] private LayerMask obstacleLayer = ~0;

    private void Start()
    {
        SpawnItem();
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(spawnInterval);
        while (true)
        {
            yield return wait;
            SpawnItem();
        }
    }

    private void SpawnItem()
    {
        if (speedItemPrefab == null) return;
        for (int i = 0; i < 25; i++)
        {
            Vector2 pos = new Vector2(Random.Range(spawnAreaMin.x, spawnAreaMax.x), Random.Range(spawnAreaMin.y, spawnAreaMax.y));
            if (Physics2D.OverlapCircle(pos, checkRadius, obstacleLayer) == null)
            {
                Instantiate(speedItemPrefab, pos, Quaternion.identity);
                return;
            }
        }
    }
}