using UnityEngine;

public class VerticalShooterBullet : MonoBehaviour
{
    public bool isPlayerBullet = true;
    public Vector2 moveDirection = Vector2.up;
    public float speed = 13f;
    public float damage = 20f;
    public float maxLifetime = 4f;

    private float timer = 0f;

    public void Initialize(bool fromPlayer, Vector2 dir, float moveSpeed, float dmg)
    {
        isPlayerBullet = fromPlayer;
        moveDirection = dir.normalized;
        speed = moveSpeed;
        damage = dmg;

        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void Update()
    {
        transform.Translate(moveDirection * (speed * Time.deltaTime), Space.World);
        timer += Time.deltaTime;
        if (timer >= maxLifetime)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isPlayerBullet)
        {
            VerticalShooterEnemy enemy = other.GetComponent<VerticalShooterEnemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                Destroy(gameObject);
            }
        }
        else
        {
            VerticalShooterPlayer player = other.GetComponent<VerticalShooterPlayer>();
            if (player != null)
            {
                player.TakeDamage(damage);
                Destroy(gameObject);
            }
        }
    }
}
