using System.Collections.Generic;
using UnityEngine;

namespace ClickShooterGame
{
    /// <summary>
    /// [GameScene 전용] 라운드 진행 중 일정 주기로 적을 스폰하는 책임만 담당합니다.
    /// </summary>
    public class EnemySpawner : MonoBehaviour
    {
        [Header("Spawner Parameters")]
        public GameObject enemyPrefab;
        public float spawnInterval = 1.2f;
        public int maxAliveEnemies = 8;
        public Vector2 spawnRangeX = new Vector2(-6.5f, 6.5f);
        public Vector2 spawnRangeY = new Vector2(-3.0f, 3.0f);
        public float spawnZ = 5.0f;

        [Header("Enemy Base Balance")]
        public int baseEnemyHp = 50;
        public int baseEnemyReward = 25;
        public float baseEnemySpeed = 2.0f;

        [Header("References")]
        public GameRoundController roundController;

        private float spawnTimer = 0.2f;
        private readonly List<GameObject> activeEnemies = new List<GameObject>();

        private void Update()
        {
            if (roundController != null && !roundController.IsRoundActive) return;

            activeEnemies.RemoveAll(e => e == null);

            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0f && activeEnemies.Count < maxAliveEnemies)
            {
                SpawnEnemy();
                spawnTimer = spawnInterval;
            }
        }

        private void SpawnEnemy()
        {
            Vector3 pos = new Vector3(
                UnityEngine.Random.Range(spawnRangeX.x, spawnRangeX.y),
                UnityEngine.Random.Range(spawnRangeY.x, spawnRangeY.y),
                spawnZ
            );

            GameObject go;
            if (enemyPrefab != null)
            {
                go = Instantiate(enemyPrefab, pos, Quaternion.identity, transform);
            }
            else
            {
                go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                go.transform.SetParent(transform);
                go.transform.position = pos;
                go.GetComponent<Renderer>().material.color = new Color(0.85f, 0.22f, 0.22f);
            }

            EnemyUnit unit = go.GetComponent<EnemyUnit>();
            if (unit == null) unit = go.AddComponent<EnemyUnit>();
            unit.Setup(baseEnemyHp, baseEnemyReward, baseEnemySpeed);

            activeEnemies.Add(go);
        }
    }
}
