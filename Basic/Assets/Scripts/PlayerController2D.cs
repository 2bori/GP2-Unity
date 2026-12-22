using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private InputActionAsset inputActions;

    private Rigidbody2D rb;
    private InputAction moveAction;
    private Vector2 moveInput;
    private float speedMultiplier = 1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        if (inputActions != null)
        {
            var map = inputActions.FindActionMap("Player", true);
            moveAction = map.FindAction("Move", true);
        }
        else
        {
            moveAction = new InputAction("Move", InputActionType.Value);
            moveAction.expectedControlType = "Vector2";
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
        }
    }

    private void OnEnable() => moveAction?.Enable();
    private void OnDisable() => moveAction?.Disable();

    private void Update()
    {
        if (moveAction != null) moveInput = moveAction.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput * (moveSpeed * speedMultiplier);
    }

    public void SetSpeedMultiplier(float multiplier) => speedMultiplier = Mathf.Max(0.1f, multiplier);
}