using System.Collections;
using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    [Header("체크포인트 설정")]
    [SerializeField] private float stopDuration = 2f;
    [SerializeField] private bool triggerOnce = true;

    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggerOnce && hasTriggered) return;

        Car car = other.GetComponentInParent<Car>();
        if (car != null)
        {
            hasTriggered = true;
            StartCoroutine(StopCarRoutine(car));
        }
    }

    private IEnumerator StopCarRoutine(Car car)
    {
        car.enabled = false;
        yield return new WaitForSeconds(stopDuration);
        if (car != null)
        {
            car.enabled = true;
        }
    }
}
