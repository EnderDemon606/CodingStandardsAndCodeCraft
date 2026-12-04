using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    // Declare input functions
    InputAction playerThrow;
    InputAction testButton;

    // Declare input events
    public delegate void OnInputTrigger();

    public static OnInputTrigger onPlayerThrow;
    public static OnInputTrigger onTestButton;

    private void Start()
    {
        // Bind inputs
        playerThrow = InputSystem.actions.FindAction("PlayerThrow");
        testButton = InputSystem.actions.FindAction("TestButton");
    }

    private void Update()
    {
        // Check inputs
        if (playerThrow.WasPressedThisFrame()) { if (onPlayerThrow != null) onPlayerThrow.Invoke(); }
        if (testButton.WasPressedThisFrame()) { if (onTestButton != null) onTestButton.Invoke(); }
    }
}
