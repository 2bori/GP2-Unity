using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class SpeedItem : MonoBehaviour
{
    public float speedMultiplier = 2f;
    public float duration = 3f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();
        if (player != null)
        {
            player.BoostSpeed(speedMultiplier, duration);
            Destroy(gameObject);
        }
    }
}
