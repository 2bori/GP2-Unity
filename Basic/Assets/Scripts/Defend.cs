using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Defend : MonoBehaviour
{
    [Header("Knockback Settings")]
    [SerializeField] private float bounceForceX = 10f;
    [SerializeField] private float bounceForceY = 10f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            BouncePlayer(collision.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            BouncePlayer(other.gameObject);
        }
    }

    private void BouncePlayer(GameObject playerObj)
    {
        float directionX = playerObj.transform.position.x >= transform.position.x ? 1f : -1f;
        Vector2 knockbackVelocity = new Vector2(directionX * bounceForceX, bounceForceY);

        if (playerObj.TryGetComponent(out PlayerController playerController))
        {
            playerController.ApplyKnockback(knockbackVelocity);
        }
        else if (playerObj.TryGetComponent(out Rigidbody2D rb))
        {
            rb.linearVelocity = knockbackVelocity;
        }
    }
}
