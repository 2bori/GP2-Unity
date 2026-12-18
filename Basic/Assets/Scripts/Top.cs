using UnityEngine;

public class Top : MonoBehaviour
{
    [Header("차체 상단(지붕) 흔들림 설정")]
    [SerializeField] private float bounceAmount = 0.04f;
    [SerializeField] private float bounceSpeed = 20f;

    private Vector3 originalLocalPos;

    private void Awake()
    {
        originalLocalPos = transform.localPosition;
    }

    public void Bounce()
    {
        float offsetY = Mathf.Sin(Time.time * bounceSpeed) * bounceAmount;
        transform.localPosition = originalLocalPos + new Vector3(0f, offsetY, 0f);
    }

    public void ResetBounce()
    {
        transform.localPosition = Vector3.Lerp(transform.localPosition, originalLocalPos, Time.deltaTime * 10f);
    }
}
