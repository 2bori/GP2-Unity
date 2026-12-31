using UnityEngine;

[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerWeapon : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;

    private PlayerInputHandler inputHandler;
    private float fireTimer;

    private void Awake()
    {
        inputHandler = GetComponent<PlayerInputHandler>();
    }

    private void Update()
    {
        fireTimer -= Time.deltaTime;
        if (inputHandler.IsFirePressed && fireTimer <= 0f)
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        float interval = GameBootstrap.Instance != null ? GameBootstrap.Instance.CurrentFireInterval : 0.35f;
        float damage = GameBootstrap.Instance != null ? GameBootstrap.Instance.CurrentDamage : 15f;

        fireTimer = interval;
        GameObject bulletObj = Instantiate(bulletPrefab, firePoint.position, transform.rotation);
        if (bulletObj.TryGetComponent<Projectile>(out var projectile))
        {
            projectile.damage = damage;
        }
    }
}
