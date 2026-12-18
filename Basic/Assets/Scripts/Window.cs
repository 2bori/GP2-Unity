using UnityEngine;

public class Window : MonoBehaviour
{
    [Header("창문 미세 진동 설정")]
    [SerializeField] private float vibrateAmount = 0.015f;
    [SerializeField] private float vibrateSpeed = 45f;

    private Vector3 originalLocalPos;

    private void Awake()
    {
        originalLocalPos = transform.localPosition;
    }

    public void Vibrate()
    {
        float offsetX = Mathf.Cos(Time.time * vibrateSpeed) * vibrateAmount;
        float offsetY = Mathf.Sin(Time.time * vibrateSpeed) * vibrateAmount;
        transform.localPosition = originalLocalPos + new Vector3(offsetX, offsetY, 0f);
    }

    public void ResetVibrate()
    {
        transform.localPosition = Vector3.Lerp(transform.localPosition, originalLocalPos, Time.deltaTime * 15f);
    }
}
