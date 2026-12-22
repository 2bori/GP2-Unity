using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PlayerController2D))]
public class PlayerHealthAndBuff2D : MonoBehaviour
{
    private PlayerController2D controller;
    private Coroutine buffRoutine;

    private void Awake() => controller = GetComponent<PlayerController2D>();

    public void ApplySpeedBoost(float multiplier, float duration)
    {
        if (buffRoutine != null) StopCoroutine(buffRoutine);
        buffRoutine = StartCoroutine(BoostRoutine(multiplier, duration));
    }

    private IEnumerator BoostRoutine(float multiplier, float duration)
    {
        controller.SetSpeedMultiplier(multiplier);
        yield return new WaitForSeconds(duration);
        controller.SetSpeedMultiplier(1f);
        buffRoutine = null;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<MonsterChase2D>() != null)
        {
            if (GameManager.Instance != null) GameManager.Instance.TriggerGameOver();
        }
    }
}
