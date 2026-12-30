using UnityEngine;
using System.Collections;

public class VerticalShooterEnemy : MonoBehaviour
{
    public enum EnemyType { Scout, ZigZag, Boss }

    [Header("적 기본 설정")]
    public EnemyType enemyType = EnemyType.Scout;
    public string enemyDisplayName = "SCOUT";
    public float maxHp = 45f;
    public float moveSpeed = 2.8f;
    public int scoreValue = 100;

    [Header("사격 설정")]
    public float fireCooldown = 1.6f;
    public GameObject enemyBulletVfxPrefab;

    [Header("피격/파괴 VFX 프리팹")]
    public GameObject enemyHitVfxPrefab;
    public GameObject enemyDestroyVfxPrefab;
    public GameObject shockwaveRingPrefab;

    private float currentHp;
    private float fireTimer;
    private float spawnTime;
    private float startX;
    private SpriteRenderer sr;
    private Color originalColor;
    private Vector3 baseScale;
    private bool isDestroyed = false;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) originalColor = sr.color;
        baseScale = transform.localScale;
    }

    public void Initialize(EnemyType type, float hp, float speed, int score)
    {
        enemyType = type;
        maxHp = hp;
        currentHp = hp;
        moveSpeed = speed;
        scoreValue = score;
        spawnTime = Time.time;
        startX = transform.position.x;
        baseScale = transform.localScale;
        fireTimer = Random.Range(0.5f, fireCooldown);

        if (enemyType == EnemyType.Boss && VerticalShooterGameManager.Instance != null)
        {
            VerticalShooterGameManager.Instance.UpdateBossHP(enemyDisplayName, currentHp, maxHp, true);
        }

        StartCoroutine(SpawnPopRoutine());
    }

    private IEnumerator SpawnPopRoutine()
    {
        float duration = 0.22f;
        float elapsed = 0f;
        while (elapsed < duration && !isDestroyed)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float ease = 1f - Mathf.Pow(1f - t, 3f);
            transform.localScale = Vector3.Lerp(baseScale * 0.2f, baseScale, ease);
            yield return null;
        }
        if (!isDestroyed) transform.localScale = baseScale;
    }

    private void Update()
    {
        if (isDestroyed) return;

        HandleMovement();
        HandleFiring();

        if (transform.position.y < -6.2f)
        {
            if (VerticalShooterGameManager.Instance != null)
                VerticalShooterGameManager.Instance.OnEnemyRemoved(this, false);
            Destroy(gameObject);
        }
    }

    private void HandleMovement()
    {
        float elapsed = Time.time - spawnTime;

        if (enemyType == EnemyType.Scout)
        {
            transform.Translate(Vector3.down * (moveSpeed * Time.deltaTime), Space.World);
        }
        else if (enemyType == EnemyType.ZigZag)
        {
            float xOffset = Mathf.Sin(elapsed * 3.2f) * 1.6f;
            float nextY = transform.position.y - (moveSpeed * Time.deltaTime);
            transform.position = new Vector3(Mathf.Clamp(startX + xOffset, -3.7f, 3.7f), nextY, 0f);
            float tiltZ = -Mathf.Cos(elapsed * 3.2f) * 14f;
            transform.rotation = Quaternion.Euler(0f, 0f, tiltZ);
        }
        else if (enemyType == EnemyType.Boss)
        {
            if (transform.position.y > 2.8f)
            {
                transform.Translate(Vector3.down * (moveSpeed * Time.deltaTime), Space.World);
            }
            else
            {
                float bossX = Mathf.Sin(elapsed * 1.4f) * 2.5f;
                transform.position = new Vector3(bossX, 2.8f, 0f);
                transform.rotation = Quaternion.Euler(0f, 0f, -Mathf.Cos(elapsed * 1.4f) * 6f);
            }
        }
    }

    private void HandleFiring()
    {
        if (enemyBulletVfxPrefab == null) return;

        fireTimer -= Time.deltaTime;
        if (fireTimer > 0f) return;

        if (enemyType == EnemyType.Scout)
        {
            SpawnEnemyBullet(transform.position + Vector3.down * 0.4f, Vector2.down, 6.5f, 12f);
            fireTimer = fireCooldown;
        }
        else if (enemyType == EnemyType.ZigZag)
        {
            SpawnEnemyBullet(transform.position + Vector3.down * 0.4f, new Vector2(-0.25f, -1f), 6.5f, 12f);
            SpawnEnemyBullet(transform.position + Vector3.down * 0.4f, new Vector2(0.25f, -1f), 6.5f, 12f);
            fireTimer = fireCooldown * 1.2f;
        }
        else if (enemyType == EnemyType.Boss)
        {
            for (int i = -2; i <= 2; i++)
            {
                float angleDeg = -90f + (i * 18f);
                float rad = angleDeg * Mathf.Deg2Rad;
                Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
                SpawnEnemyBullet(transform.position + Vector3.down * 0.7f, dir, 7.2f, 15f);
            }
            fireTimer = 1.35f;
        }

        if (VerticalShooterJuiceManager.Instance != null)
            VerticalShooterJuiceManager.Instance.PunchScale(transform, new Vector3(0.12f, -0.1f, 0f), 0.14f);
    }

    private void SpawnEnemyBullet(Vector3 pos, Vector2 dir, float speed, float dmg)
    {
        GameObject b = Instantiate(enemyBulletVfxPrefab, pos, Quaternion.identity);
        b.transform.localScale = new Vector3(0.75f, 0.75f, 1f);

        SideViewProjectile oldComp = b.GetComponent<SideViewProjectile>();
        if (oldComp != null) Destroy(oldComp);

        ParticleSystem ps = b.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            var main = ps.main;
            main.startColor = new Color(1f, 0.25f, 0.55f, 1f);
        }

        VerticalShooterBullet bullet = b.AddComponent<VerticalShooterBullet>();
        bullet.Initialize(false, dir, speed, dmg);
    }

    public void TakeDamage(float dmg)
    {
        if (isDestroyed) return;

        currentHp -= dmg;

        if (enemyHitVfxPrefab != null)
            Instantiate(enemyHitVfxPrefab, transform.position, Quaternion.identity);

        if (shockwaveRingPrefab != null)
            Instantiate(shockwaveRingPrefab, transform.position, Quaternion.identity);

        if (VerticalShooterJuiceManager.Instance != null)
        {
            VerticalShooterJuiceManager.Instance.TriggerCameraShake(0.08f, enemyType == EnemyType.Boss ? 0.12f : 0.07f);
            VerticalShooterJuiceManager.Instance.PunchScale(transform, new Vector3(0.18f, -0.16f, 0f), 0.14f);
            VerticalShooterJuiceManager.Instance.SpawnFloatingText(
                transform.position + Vector3.up * 0.45f,
                Mathf.RoundToInt(dmg).ToString(),
                dmg >= 45f ? new Color(1f, 0.85f, 0.25f, 1f) : Color.white,
                dmg >= 45f ? 36f : 28f
            );
        }

        if (enemyType == EnemyType.Boss && VerticalShooterGameManager.Instance != null)
        {
            VerticalShooterGameManager.Instance.UpdateBossHP(enemyDisplayName, Mathf.Max(0f, currentHp), maxHp, true);
        }

        StartCoroutine(HitFlashRoutine());

        if (currentHp <= 0f)
        {
            Die();
        }
    }

    private IEnumerator HitFlashRoutine()
    {
        if (sr != null)
        {
            sr.color = Color.white;
            yield return new WaitForSeconds(0.07f);
            sr.color = originalColor;
        }
    }

    private void Die()
    {
        isDestroyed = true;

        if (enemyDestroyVfxPrefab != null)
        {
            GameObject vfx = Instantiate(enemyDestroyVfxPrefab, transform.position, Quaternion.identity);
            if (enemyType == EnemyType.Boss)
                vfx.transform.localScale = new Vector3(2.4f, 2.4f, 1f);
        }

        if (VerticalShooterJuiceManager.Instance != null)
        {
            if (enemyType == EnemyType.Boss)
            {
                VerticalShooterJuiceManager.Instance.TriggerHitStop(0.12f, 0.04f);
                VerticalShooterJuiceManager.Instance.TriggerCameraShake(0.45f, 0.38f);
                VerticalShooterJuiceManager.Instance.FlashScreen(new Color(1f, 0.85f, 0.5f, 0.45f), 0.35f);
            }
            else
            {
                VerticalShooterJuiceManager.Instance.TriggerHitStop(0.035f, 0.08f);
                VerticalShooterJuiceManager.Instance.TriggerCameraShake(0.16f, 0.16f);
            }
        }

        if (enemyType == EnemyType.Boss && VerticalShooterGameManager.Instance != null)
        {
            VerticalShooterGameManager.Instance.UpdateBossHP(enemyDisplayName, 0f, maxHp, false);
        }

        if (VerticalShooterGameManager.Instance != null)
        {
            VerticalShooterGameManager.Instance.AddScore(scoreValue);
            VerticalShooterGameManager.Instance.OnEnemyRemoved(this, true);
        }

        Destroy(gameObject);
    }
}
