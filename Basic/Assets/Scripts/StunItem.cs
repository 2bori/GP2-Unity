using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class StunItem : MonoBehaviour
{
    public float stunDuration = 2f;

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
                player.ApplyStun(stunDuration);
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
                player.ApplyStun(stunDuration);
            }
            Destroy(gameObject);
        }
    }
}
