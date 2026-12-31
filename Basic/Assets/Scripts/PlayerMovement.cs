using UnityEngine;

[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 7f;
    public float arenaLimit = 18f;

    private PlayerInputHandler inputHandler;
    private Camera mainCam;

    private void Awake()
    {
        inputHandler = GetComponent<PlayerInputHandler>();
        mainCam = Camera.main;
    }

    private void Update()
    {
        Move();
        AimAtMouse();
    }

    private void Move()
    {
        Vector2 input = inputHandler.MoveInput;
        Vector3 dir = new Vector3(input.x, 0f, input.y).normalized;
        transform.position += dir * moveSpeed * Time.deltaTime;
        transform.position = new Vector3(
            Mathf.Clamp(transform.position.x, -arenaLimit, arenaLimit),
            1f,
            Mathf.Clamp(transform.position.z, -arenaLimit, arenaLimit)
        );
    }

    private void AimAtMouse()
    {
        if (mainCam == null) return;
        Ray ray = mainCam.ScreenPointToRay(inputHandler.MouseScreenPosition);
        Plane groundPlane = new Plane(Vector3.up, Vector3.up);
        if (groundPlane.Raycast(ray, out float enter))
        {
            Vector3 hitPoint = ray.GetPoint(enter);
            Vector3 lookDir = hitPoint - transform.position;
            lookDir.y = 0f;
            if (lookDir.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.LookRotation(lookDir);
            }
        }
    }
}
