using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    // Declare input functions
    private InputAction playerThrow;
    private InputAction cardSelect;
    private InputAction testButton;

    // Declare input events
    public delegate void OnInputTrigger();

    public static OnInputTrigger onPlayerThrow;
    public static OnInputTrigger onCardSelect;
    public static OnInputTrigger onTestButton;

    private void Start()
    {
        // Subscribe events
        GameManager.onGameUpdate += OnGameUpdate;
        GameManager.onSelectUpdate += OnSelectUpdate;

        // Bind inputs
        playerThrow = InputSystem.actions.FindAction("PlayerThrow");
        cardSelect = InputSystem.actions.FindAction("CardSelect");
        testButton = InputSystem.actions.FindAction("TestButton");
    }

    private void OnDestroy()
    {
        // Unsubscribe events
        GameManager.onGameUpdate -= OnGameUpdate;
        GameManager.onSelectUpdate -= OnSelectUpdate;
    }

    private void OnGameUpdate()
    {
        // Check inputs
        if (playerThrow.WasPressedThisFrame()) { if (onPlayerThrow != null) onPlayerThrow.Invoke(); }
        if (testButton.WasPressedThisFrame()) { if (onTestButton != null) onTestButton.Invoke(); GameManager.SetGameState(GameManager.GameState.Selecting); }
    }

    private void OnSelectUpdate()
    {
        // Check inputs
        if (cardSelect.WasPressedThisFrame()) { if (onCardSelect != null) onCardSelect.Invoke(); }
    }

    public static Vector2 GetMousePos()
    {
        // Retrieve mouse position
        Vector2 mousePos = Mouse.current.position.ReadValue();
        mousePos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, 0f));
        return mousePos;
    }
}