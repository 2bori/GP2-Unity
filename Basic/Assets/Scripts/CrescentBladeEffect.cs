using UnityEngine;
using System.Collections;

[RequireComponent(typeof(LineRenderer))]
public class CrescentBladeEffect : MonoBehaviour
{
    private LineRenderer lr;

    [Header("칼날 검기 설정")]
    [Range(10, 48)]
    public int arcSegments = 24;
    public float radius = 0.95f;
    public float arcAngle = 140f;
    public float maxBladeThickness = 0.32f;
    public float duration = 0.18f;
    public float forwardSlideDistance = 0.45f;
    public bool destroyOnFinish = true;

    private void Awake()
    {
        lr = GetComponent<LineRenderer>();
        lr.useWorldSpace = false;
        lr.loop = false;
        lr.sortingOrder = 16;

        AnimationCurve bladeCurve = new AnimationCurve();
        bladeCurve.AddKey(0.0f, 0.0f);
        bladeCurve.AddKey(0.5f, 1.0f);
        bladeCurve.AddKey(1.0f, 0.0f);
        lr.widthCurve = bladeCurve;
    }

    private void OnEnable()
    {
        StartCoroutine(PlaySlashRoutine());
    }

    private IEnumerator PlaySlashRoutine()
    {
        int safeSegments = Mathf.Max(2, arcSegments);
        lr.positionCount = safeSegments;

        float safeDuration = Mathf.Max(0.0001f, duration);
        float elapsed = 0f;
        Vector3 startLocalPos = transform.localPosition;
        float dirSign = transform.localScale.x < 0f ? -1f : 1f;

        DrawCrescentArc(safeSegments);

        while (elapsed < safeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / safeDuration);
            float easeT = 1f - Mathf.Pow(1f - t, 2.5f);

            lr.widthMultiplier = Mathf.Lerp(maxBladeThickness, 0.02f, t);
            transform.localPosition = startLocalPos + new Vector3(dirSign * forwardSlideDistance * easeT, 0f, 0f);

            yield return null;
        }

        if (destroyOnFinish)
        {
            Destroy(gameObject);
        }
    }

    private void DrawCrescentArc(int count)
    {
        float startAngle = -arcAngle * 0.5f;
        float step = arcAngle / (count - 1);

        for (int i = 0; i < count; i++)
        {
            float currentAngle = startAngle + (step * i);
            float rad = Mathf.Deg2Rad * currentAngle;
            float x = Mathf.Cos(rad) * radius * 0.85f;
            float y = Mathf.Sin(rad) * radius * 1.15f;
            lr.SetPosition(i, new Vector3(x, y, 0f));
        }
    }
}
