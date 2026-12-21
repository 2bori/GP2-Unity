using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class MoveGound : MonoBehaviour
{
    [Header("Horizontal Movement")]
    [SerializeField] private float moveDistance = 3f;
    [SerializeField] private float moveSpeed = 2f;

    private Rigidbody2D rb;
    private Vector2 startPos;
    private Vector2 lastPosition;
    private Transform playerOnPlatform;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        startPos = rb.position;
        lastPosition = startPos;
    }

    private void FixedUpdate()
    {
        float offsetX = Mathf.Sin(Time.time * moveSpeed) * moveDistance;
        Vector2 targetPos = new Vector2(startPos.x + offsetX, startPos.y);
        Vector2 delta = targetPos - lastPosition;

        rb.MovePosition(targetPos);

        if (playerOnPlatform != null)
        {
            playerOnPlatform.position += (Vector3)delta;
        }

        lastPosition = targetPos;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y < -0.5f)
                {
                    playerOnPlatform = collision.transform;
                    return;
                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && collision.transform == playerOnPlatform)
        {
            playerOnPlatform = null;
        }
    }
}
