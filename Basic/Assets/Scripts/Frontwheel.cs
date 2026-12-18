using UnityEngine;

public class Frontwheel : MonoBehaviour
{
    [Header("앞바퀴 회전 및 떨림 설정")]
    [SerializeField] private float spinSpeed = 360f;
    [SerializeField] private float bumpAmount = 0.02f;
    [SerializeField] private float bumpSpeed = 30f;

    private Vector3 originalLocalPos;

    private void Awake()
    {
        originalLocalPos = transform.localPosition;
    }

    public void Spin(float direction)
    {
        transform.Rotate(0f, 0f, -direction * spinSpeed * Time.deltaTime);
        float bumpY = Mathf.Abs(Mathf.Sin(Time.time * bumpSpeed)) * bumpAmount;
        transform.localPosition = originalLocalPos + new Vector3(0f, bumpY, 0f);
    }
}
