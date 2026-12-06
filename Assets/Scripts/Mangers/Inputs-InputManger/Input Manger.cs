using UnityEngine;
using UnityEngine.InputSystem;
public class InputManger : MonoBehaviour
{
    public static PlayerInput playerInput;

    public static Vector2 Movement;

    public static bool pauseWasPressed;

    public static bool JumpWasPressed;
    public static bool JumpIsHeld;
    public static bool JumpWasReleased;

    InputAction _moveAction;
    InputAction _jumpAction;
    InputAction _pauseAction;


    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();

        _moveAction = playerInput.actions["Move"];


        _jumpAction = playerInput.actions["Jump"];

        _pauseAction = playerInput.actions["Pause"];
    }

    private void Update()
    {
        Movement = _moveAction.ReadValue<Vector2>();

        JumpWasPressed = _jumpAction.WasPressedThisFrame();
        JumpIsHeld = _jumpAction.IsPressed();
        JumpWasReleased = _jumpAction.WasReleasedThisFrame();

        pauseWasPressed = _pauseAction.WasPressedThisFrame();
    }
}
