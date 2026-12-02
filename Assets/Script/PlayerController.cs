using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerController : NetworkBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float runSpeed = 10f;

    private bool isRunning;

    private PlayerInputHandler inputHandler;

    private Vector2 moveInput;
    private Vector3 moveDir;
    private float verticalVelocity;
    private float gravity = -19.62f;

    private Vector2 lookInput;

    private CharacterController charController;
    private CinemachineCamera cam;

    void Awake()
    {
        inputHandler = GetComponent<PlayerInputHandler>();
        charController = GetComponent<CharacterController>();
        cam = GetComponentInChildren<CinemachineCamera>();
    }

    void OnEnable()
    {
        inputHandler.OnMoveInput += SetMoveInput;
        inputHandler.OnRunInput += SetRunInput;
    }

    void OnDisable()
    {
        inputHandler.OnMoveInput -= SetMoveInput;
        inputHandler.OnRunInput -= SetRunInput;
    }

    public override void OnNetworkSpawn()
    {
        Cursor.lockState = CursorLockMode.Locked;
        cam.enabled = IsOwner;
    }

    void Update()
    {
        if (!IsOwner)
            return;
            
        HandleMovement();
    }

    private void HandleMovement()
    {
        moveDir = transform.forward * moveInput.y + transform.right * moveInput.x;

        if (charController.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        bool isMoving = moveInput.sqrMagnitude > 0.1f;
        float currentSpeed = isRunning ? runSpeed : moveSpeed;

        Vector3 finalVelocity = (moveDir * currentSpeed) + (Vector3.up * verticalVelocity);
        charController.Move(finalVelocity * Time.deltaTime);
    }

    private void HandleRotation()
    {
        // transform.Rotate(Vector3.up * lookInput.x)
    }

    private void SetMoveInput(Vector2 input) => moveInput = input;
    private void SetRunInput(bool input) => isRunning = input;

    private void SetLookInput(Vector2 input) => lookInput = input;
}