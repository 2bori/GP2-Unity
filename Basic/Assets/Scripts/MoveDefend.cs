using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class MoveDefend : MonoBehaviour
{
    [Header("Vertical Movement")]
    [SerializeField] private float moveDistance = 2.5f;
    [SerializeField] private float moveSpeed = 2.5f;

    [Header("Knockback Settings")]
    [SerializeField] private float bounceForceX = 10f;
    [SerializeField] private float bounceForceY = 10f;

    private Rigidbody2D rb;
    private Vector2 startPos;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        startPos = rb.position;
    }

    private void FixedUpdate()
    {
        float offsetY = Mathf.Sin(Time.time * moveSpeed) * moveDistance;
        Vector2 targetPos = new Vector2(startPos.x, startPos.y + offsetY);
        rb.MovePosition(targetPos);
    }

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
        else if (playerObj.TryGetComponent(out Rigidbody2D playerRb))
        {
            playerRb.linearVelocity = knockbackVelocity;
        }
    }
}
