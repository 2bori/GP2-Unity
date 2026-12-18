using UnityEngine;

public class Bottom : MonoBehaviour
{
    [Header("차체 하단 흔들림 설정")]
    [SerializeField] private float shakeAngle = 3f;
    [SerializeField] private float shakeSpeed = 25f;

    private Quaternion originalRotation;

    private void Awake()
    {
        originalRotation = transform.localRotation;
    }

    public void Shake()
    {
        float zAngle = Mathf.Sin(Time.time * shakeSpeed) * shakeAngle;
        transform.localRotation = originalRotation * Quaternion.Euler(0f, 0f, zAngle);
    }

    public void StopShake()
    {
        transform.localRotation = Quaternion.Lerp(transform.localRotation, originalRotation, Time.deltaTime * 10f);
    }
}
