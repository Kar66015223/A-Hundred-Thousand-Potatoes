using UnityEngine;
using System;
using UnityEngine.InputSystem;
using Unity.Netcode;
using UnityEngine.Rendering;

[RequireComponent(typeof(PlayerInput))]
public class PlayerInputHandler : NetworkBehaviour
{
    private PlayerInput input;

    public event Action<Vector2> OnMoveInput;
    public event Action<bool> OnRunInput;
    public event Action OnInteractInput;

    public event Action<bool> OnAttackInput;
    public event Action OnReloadInput;
    public event Action<int> OnSelectSlotInput;

    void Awake()
    {
        input = GetComponent<PlayerInput>();
    }

    public override void OnNetworkSpawn()
    {
        input.enabled = IsOwner;
    }

    public void OnMove(InputAction.CallbackContext context)
        => OnMoveInput?.Invoke(context.ReadValue<Vector2>());

    public void OnRun(InputAction.CallbackContext context) => HoldInput(context, OnRunInput);

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnInteractInput?.Invoke();
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnAttackInput?.Invoke(true);
        else if (context.canceled)
            OnAttackInput?.Invoke(false);
    }

    public void OnReload(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnReloadInput?.Invoke();
    }

    public void OnPrevious(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnSelectSlotInput?.Invoke(0);
    }

    public void OnNext(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnSelectSlotInput?.Invoke(1);
    }
    
    private static void HoldInput(InputAction.CallbackContext context, Action<bool> handler)
    {
        if (context.performed)
            handler?.Invoke(true);
        else if (context.canceled)
            handler?.Invoke(false);
    }
}
