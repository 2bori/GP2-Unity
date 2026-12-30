using UnityEngine;
using System.Collections;

[RequireComponent(typeof(LineRenderer))]
public class CircularLoopEffect : MonoBehaviour
{
    private LineRenderer lr;

    [Header("원형 루프 이펙트 설정")]
    [Range(12, 100)]
    public int circleSegments = 48;
    public float startRadius = 0.15f;
    public float endRadius = 1.1f;
    public float startWidth = 0.16f;
    public float endWidth = 0.0f;
    public float duration = 0.28f;
    public bool destroyOnFinish = true;

    private void Awake()
    {
        lr = GetComponent<LineRenderer>();
        lr.useWorldSpace = false;
        lr.loop = true;
        lr.sortingOrder = 15;
    }

    private void OnEnable()
    {
        StartCoroutine(PlayCircleEffect());
    }

    private IEnumerator PlayCircleEffect()
    {
        lr.positionCount = circleSegments;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float easeT = 1f - Mathf.Pow(1f - t, 3f);

            float currentRadius = Mathf.Lerp(startRadius, endRadius, easeT);
            lr.widthMultiplier = Mathf.Lerp(startWidth, endWidth, t);

            DrawCircle(currentRadius);
            yield return null;
        }

        if (destroyOnFinish)
        {
            Destroy(gameObject);
        }
    }

    private void DrawCircle(float radius)
    {
        float angleStep = 360f / circleSegments;

        for (int i = 0; i < circleSegments; i++)
        {
            float rad = Mathf.Deg2Rad * (i * angleStep);
            float x = Mathf.Cos(rad) * radius;
            float y = Mathf.Sin(rad) * radius;
            lr.SetPosition(i, new Vector3(x, y, 0f));
        }
    }
}
