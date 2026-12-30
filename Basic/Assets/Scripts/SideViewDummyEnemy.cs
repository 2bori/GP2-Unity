using UnityEngine;
using System.Collections;

public class SideViewDummyEnemy : MonoBehaviour
{
    public float maxHp = 100f;
    private float currentHp;

    [Header("VFX 프리팹")]
    public GameObject enemyHitVfxPrefab;
    public GameObject enemyDestroyVfxPrefab;
    public GameObject shockwaveRingPrefab;

    private SpriteRenderer sr;
    private Color originalColor;
    private Vector3 spawnPosition;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) originalColor = sr.color;
        currentHp = maxHp;
        spawnPosition = transform.position;
    }

    public void TakeDamage(float damage)
    {
        if (currentHp <= 0f) return;

        currentHp -= damage;

        if (enemyHitVfxPrefab != null)
            Instantiate(enemyHitVfxPrefab, transform.position, Quaternion.identity);

        if (shockwaveRingPrefab != null)
            Instantiate(shockwaveRingPrefab, transform.position, Quaternion.identity);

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
            yield return new WaitForSeconds(0.08f);
            sr.color = originalColor;
        }
    }

    private void Die()
    {
        if (enemyDestroyVfxPrefab != null)
            Instantiate(enemyDestroyVfxPrefab, transform.position, Quaternion.identity);

        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        if (sr != null) sr.enabled = false;
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        yield return new WaitForSeconds(1.5f);

        currentHp = maxHp;
        transform.position = spawnPosition;
        if (sr != null) sr.enabled = true;
        if (col != null) col.enabled = true;
    }
}
