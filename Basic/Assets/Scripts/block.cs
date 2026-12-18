using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class block : MonoBehaviour
{
    public float bounceForce = 12f;
    public float bounceDuration = 0.25f;

    void Awake()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        col.isTrigger = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerController2D player = collision.gameObject.GetComponent<PlayerController2D>();
        if (collision.gameObject.CompareTag("Player") || player != null)
        {
            if (player != null)
            {
                Vector2 bounceDir = (collision.transform.position - transform.position).normalized;
                if (bounceDir == Vector2.zero)
                {
                    bounceDir = Vector2.up;
                }
                player.ApplyKnockback(bounceDir, bounceForce, bounceDuration);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController2D player = other.GetComponent<PlayerController2D>();
        if (other.CompareTag("Player") || player != null)
        {
            if (player != null)
            {
                Vector2 bounceDir = (other.transform.position - transform.position).normalized;
                if (bounceDir == Vector2.zero)
                {
                    bounceDir = Vector2.up;
                }
                player.ApplyKnockback(bounceDir, bounceForce, bounceDuration);
            }
        }
    }
}
