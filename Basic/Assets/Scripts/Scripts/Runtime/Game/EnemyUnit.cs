using System.Collections;
using UnityEngine;

namespace ClickShooterGame
{
    /// <summary>
    /// [GameScene 전용] 개별 적의 체력, 피격 반응, 이동 및 처치 시 보상 등록만 담당합니다.
    /// </summary>
    public class EnemyUnit : MonoBehaviour
    {
        public int maxHp = 50;
        public int goldReward = 25;
        public float moveSpeed = 2.0f;

        private int currentHp;
        private Vector3 moveDirection;
        private Renderer cachedRenderer;
        private Color originalColor;

        public void Setup(int hp, int reward, float speed)
        {
            maxHp = hp;
            currentHp = hp;
            goldReward = reward;
            moveSpeed = speed;
            moveDirection = new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-0.5f, 0.5f), 0f).normalized;

            cachedRenderer = GetComponent<Renderer>();
            if (cachedRenderer != null)
            {
                originalColor = cachedRenderer.material.color;
            }
        }

        private void Update()
        {
            transform.position += moveDirection * (moveSpeed * Time.deltaTime);

            if (Mathf.Abs(transform.position.x) > 7.5f) moveDirection.x *= -1f;
            if (Mathf.Abs(transform.position.y) > 4.0f) moveDirection.y *= -1f;
        }

        public void TakeDamage(int amount)
        {
            currentHp -= amount;
            StartCoroutine(HitFlash());

            if (currentHp <= 0)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.RegisterEnemyKill(goldReward);
                }
                Destroy(gameObject);
            }
        }

        private IEnumerator HitFlash()
        {
            if (cachedRenderer != null)
            {
                cachedRenderer.material.color = Color.white;
                yield return new WaitForSeconds(0.06f);
                if (cachedRenderer != null)
                    cachedRenderer.material.color = originalColor;
            }
        }
    }
}
