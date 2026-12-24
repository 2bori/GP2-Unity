using UnityEngine;

[DisallowMultipleComponent]
public class ParallaxLayer : MonoBehaviour
{
    [SerializeField] private Transform targetCamera;
    [Range(-1f, 1f)] [SerializeField] private float parallaxFactorX = 0.5f;
    [Range(-1f, 1f)] [SerializeField] private float parallaxFactorY = 0.1f;

    private Vector3 _initialLayerPosition;
    private Vector3 _initialCameraPosition;

    public void Initialize(float factorX, float factorY, Transform cam = null)
    {
        parallaxFactorX = factorX;
        parallaxFactorY = factorY;
        if (cam != null) targetCamera = cam;
    }

    private void Start()
    {
        if (targetCamera == null && Camera.main != null)
            targetCamera = Camera.main.transform;

        _initialLayerPosition = transform.position;
        if (targetCamera != null)
            _initialCameraPosition = targetCamera.position;
    }

    private void LateUpdate()
    {
        if (targetCamera == null) return;

        Vector3 cameraDelta = targetCamera.position - _initialCameraPosition;
        transform.position = new Vector3(
            _initialLayerPosition.x + cameraDelta.x * parallaxFactorX,
            _initialLayerPosition.y + cameraDelta.y * parallaxFactorY,
            _initialLayerPosition.z
        );
    }
}
