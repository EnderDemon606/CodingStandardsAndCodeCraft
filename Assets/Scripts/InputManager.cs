using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    // Declare input functions
    private InputAction playerThrow;
    private InputAction cardSelect;

    // Declare input events
    public delegate void OnInputTrigger();

    public static OnInputTrigger onPlayerThrow;
    public static OnInputTrigger onCardSelect;

    private void Start()
    {
        // Subscribe events
        GameManager.onGameUpdate += OnGameUpdate;
        GameManager.onSelectUpdate += OnSelectUpdate;

        // Bind inputs
        playerThrow = InputSystem.actions.FindAction("PlayerThrow");
        cardSelect = InputSystem.actions.FindAction("CardSelect");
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