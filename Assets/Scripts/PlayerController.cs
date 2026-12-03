using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Input
    private InputAction spawnObject;

    // Objects
    [SerializeField] private GameObject objectPrefab;

    void Start()
    {
        // Bind inputs
        spawnObject = InputSystem.actions.FindAction("SpawnObject");
    }

    void Update()
    {
        // Check inputs
        if (spawnObject.WasPressedThisFrame()) Instantiate(objectPrefab, new Vector3(0f, 0f, 0f), transform.rotation, transform);
    }
}
