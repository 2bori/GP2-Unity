using UnityEngine;
using System.Collections;

[RequireComponent(typeof(LineRenderer))]
public class LinearLineEffect : MonoBehaviour
{
    private LineRenderer lr;

    [Header("선형 이펙트 설정")]
    public Vector2 startPoint = Vector2.zero;
    public Vector2 endPoint = new Vector2(4.5f, 0f);
    public int segments = 12;
    public float jitterAmount = 0.1f;
    public float duration = 0.22f;
    public float startWidth = 0.18f;
    public bool destroyOnFinish = true;

    private void Awake()
    {
        lr = GetComponent<LineRenderer>();
        lr.useWorldSpace = false;
        lr.loop = false;
        lr.sortingOrder = 15;
    }

    private void OnEnable()
    {
        StartCoroutine(PlayLinearEffect());
    }

    private IEnumerator PlayLinearEffect()
    {
        lr.positionCount = segments;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            lr.widthMultiplier = Mathf.Lerp(startWidth, 0f, t);

            for (int i = 0; i < segments; i++)
            {
                float progress = (float)i / (segments - 1);
                Vector2 pos = Vector2.Lerp(startPoint, endPoint, progress);

                if (i > 0 && i < segments - 1 && jitterAmount > 0f)
                {
                    pos += Random.insideUnitCircle * jitterAmount;
                }

                lr.SetPosition(i, pos);
            }

            yield return null;
        }

        if (destroyOnFinish)
        {
            Destroy(gameObject);
        }
    }
}
