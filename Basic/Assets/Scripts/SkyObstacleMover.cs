using UnityEngine;

public class SkyObstacleMover : MonoBehaviour
{
    [SerializeField] private float moveAmplitudeY = 1.5f;
    [SerializeField] private float moveSpeed = 2.0f;
    [SerializeField] private float rotateSpeed = 45f;

    private Vector3 _startPos;
    private float _phaseOffset;

    public void Configure(float amplitudeY, float speed, float rotSpeed, float phase)
    {
        moveAmplitudeY = amplitudeY;
        moveSpeed = speed;
        rotateSpeed = rotSpeed;
        _phaseOffset = phase;
    }

    private void Start()
    {
        _startPos = transform.position;
    }

    private void Update()
    {
        if (moveAmplitudeY > 0f)
        {
            float offsetY = Mathf.Sin(Time.time * moveSpeed + _phaseOffset) * moveAmplitudeY;
            transform.position = new Vector3(_startPos.x, _startPos.y + offsetY, _startPos.z);
        }

        if (Mathf.Abs(rotateSpeed) > 0.01f)
        {
            transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);
        }
    }
}
