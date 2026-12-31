using System;
using UnityEngine.InputSystem;

namespace WeaponClicker
{
    public class BuiltInInputHandler : IDisposable
    {
        private readonly InputAction clickAction;
        public event Action OnLeftClick;

        public BuiltInInputHandler()
        {
            clickAction = new InputAction(
                name: "EnhanceClick",
                type: InputActionType.Button,
                binding: "<Mouse>/leftButton"
            );
            clickAction.performed += _ => OnLeftClick?.Invoke();
            clickAction.Enable();
        }

        public void Dispose()
        {
            clickAction?.Disable();
            clickAction?.Dispose();
        }
    }
}
