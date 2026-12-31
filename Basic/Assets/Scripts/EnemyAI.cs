using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float baseSpeed = 3.5f;
    public int contactDamage = 10;
    public float attackInterval = 1.0f;

    private float currentSpeed;
    private float attackCooldown;
    private Transform playerTarget;

    public void SetupSpeed(int wave)
    {
        currentSpeed = baseSpeed * (1f + (wave - 1) * 0.08f);
    }

    private void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) playerTarget = p.transform;
        if (currentSpeed <= 0f) currentSpeed = baseSpeed;
    }

    private void Update()
    {
        if (playerTarget == null) return;

        Vector3 dir = (playerTarget.position - transform.position).normalized;
        dir.y = 0f;
        transform.position += dir * currentSpeed * Time.deltaTime;
        transform.LookAt(new Vector3(playerTarget.position.x, transform.position.y, playerTarget.position.z));

        if (attackCooldown > 0f) attackCooldown -= Time.deltaTime;
    }

    private void OnCollisionStay(Collision collision)
    {
        if (attackCooldown <= 0f && collision.gameObject.TryGetComponent<PlayerHealth>(out var playerHealth))
        {
            playerHealth.TakeDamage(contactDamage);
            attackCooldown = attackInterval;
        }
    }
}
