using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SpeedBoostItem2D : MonoBehaviour
{
    [SerializeField] private float speedMultiplier = 1.7f;
    [SerializeField] private float boostDuration = 4f;

    private void Awake() => GetComponent<Collider2D>().isTrigger = true;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            var buff = other.GetComponent<PlayerHealthAndBuff2D>();
            if (buff != null) buff.ApplySpeedBoost(speedMultiplier, boostDuration);
            Destroy(gameObject);
        }
    }
}