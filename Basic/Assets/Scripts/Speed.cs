using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Speed : MonoBehaviour
{
    public float speedMultiplier = 1.5f;
    public float duration = 3f;

    void Awake()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController2D player = other.GetComponent<PlayerController2D>();
        if (other.CompareTag("Player") || player != null)
        {
            if (player != null)
            {
                player.ApplySpeedBoost(speedMultiplier, duration);
            }
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerController2D player = collision.gameObject.GetComponent<PlayerController2D>();
        if (collision.gameObject.CompareTag("Player") || player != null)
        {
            if (player != null)
            {
                player.ApplySpeedBoost(speedMultiplier, duration);
            }
            Destroy(gameObject);
        }
    }
}
