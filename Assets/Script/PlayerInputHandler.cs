using UnityEngine;
using System;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

[RequireComponent(typeof(PlayerInput))]
public class PlayerInputHandler : MonoBehaviour
{
    private PlayerInput input;

    public event Action<Vector2> OnMoveInput;
    public event Action<Vector2> OnLookInput;
    public event Action<bool> OnRunInput;

    void Awake()
    {
        input = GetComponent<PlayerInput>();
    }

    public void OnMove(InputAction.CallbackContext context)
        => OnMoveInput?.Invoke(context.ReadValue<Vector2>());

    public void OnLook(InputAction.CallbackContext context)
        => OnLookInput?.Invoke(context.ReadValue<Vector2>());

    public void OnRun(InputAction.CallbackContext context) => HoldInput(context, OnRunInput);
    
    private static void HoldInput(InputAction.CallbackContext context, Action<bool> handler)
    {
        if (context.performed)
            handler?.Invoke(true);
        else if (context.canceled)
            handler?.Invoke(false);
    }
}
