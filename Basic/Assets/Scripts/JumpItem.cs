using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class JumpItem : MonoBehaviour
{
    [Header("Item Settings")]
    [SerializeField] private float buffDuration = 1f;
    [SerializeField] private float respawnDelay = 3f;

    private SpriteRenderer spriteRenderer;
    private Collider2D itemCollider;
    private bool isAvailable = true;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        itemCollider = GetComponent<Collider2D>();
        itemCollider.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isAvailable || !other.CompareTag("Player"))
        {
            return;
        }

        if (other.TryGetComponent(out PlayerController playerController))
        {
            playerController.ActivateDoubleJump(buffDuration);
            StartCoroutine(RespawnRoutine());
        }
    }

    private IEnumerator RespawnRoutine()
    {
        isAvailable = false;
        if (spriteRenderer != null) spriteRenderer.enabled = false;
        itemCollider.enabled = false;

        yield return new WaitForSeconds(respawnDelay);

        if (spriteRenderer != null) spriteRenderer.enabled = true;
        itemCollider.enabled = true;
        isAvailable = true;
    }
}
