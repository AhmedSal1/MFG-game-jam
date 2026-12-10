using UnityEngine;
using UnityEngine.InputSystem;
public class InputManger : MonoBehaviour
{
    public static PlayerInput playerInput;

    public static Vector2 Movement;
    public static Vector2 Mouse;
    public static float Scroll;

    public static bool pauseWasPressed;

    public static bool JumpWasPressed;
    public static bool JumpIsHeld;
    public static bool JumpWasReleased;    
    
    public static bool CrouchWasPressed;
    public static bool CrouchIsHeld;
    public static bool CrouchWasReleased;

    public static bool interactWasPressed;

    public static bool rollWasPressed;

    InputAction _moveAction;
    InputAction _jumpAction;
    InputAction _rollAction;
    InputAction _pauseAction;
    InputAction _mouseAction;
    InputAction _scrollAction;
    InputAction _interactAction;
    InputAction _crouchAction;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();

        _moveAction = playerInput.actions["Move"];

        _mouseAction = playerInput.actions["Mouse"];

        _jumpAction = playerInput.actions["Jump"];

        _pauseAction = playerInput.actions["Pause"];

        _rollAction = playerInput.actions["Roll"];

        _scrollAction = playerInput.actions["Scroll"];

        _interactAction = playerInput.actions["Interact"];

        _crouchAction = playerInput.actions["Crouch"];
    }

    private void Update()
    {
        Movement = _moveAction.ReadValue<Vector2>();
        
        Mouse = _mouseAction.ReadValue<Vector2>();

        Scroll = _scrollAction.ReadValue<float>();
        
        JumpWasPressed = _jumpAction.WasPressedThisFrame();
        JumpIsHeld = _jumpAction.IsPressed();
        JumpWasReleased = _jumpAction.WasReleasedThisFrame();        
        
        CrouchWasPressed = _crouchAction.WasPressedThisFrame();
        CrouchIsHeld = _crouchAction.IsPressed();
        CrouchWasReleased = _crouchAction.WasReleasedThisFrame();

        rollWasPressed = _rollAction.WasPressedThisFrame();

        pauseWasPressed = _pauseAction.WasPressedThisFrame();

        interactWasPressed = _interactAction.WasPressedThisFrame();
    }
}
