using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MonsterChase2D : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float chaseSpeed = 3.5f;
    [SerializeField] private float detectionRange = 25f;
    [SerializeField] private float stopDistance = 0.2f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }
    }

    private void FixedUpdate()
    {
        if (target == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 dir = (Vector2)target.position - rb.position;
        float dist = dir.magnitude;
        rb.linearVelocity = (dist <= detectionRange && dist > stopDistance) ? dir.normalized * chaseSpeed : Vector2.zero;
    }
}