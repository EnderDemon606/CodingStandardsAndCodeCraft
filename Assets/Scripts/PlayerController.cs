using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Input
    private InputAction spawnObject;
    private Transform projectileParentTransform;

    // Objects
    [SerializeField] private GameObject objectPrefab;

    void Start()
    {
        // Get components
        projectileParentTransform = GameManager.FindGameObject("ProjectileManager").transform;

        // Bind inputs
        spawnObject = InputSystem.actions.FindAction("SpawnObject");
    }

    void Update()
    {
        // Check inputs
        if (spawnObject.WasPressedThisFrame())
        {
            // Instantiate projectile
            GameManager.InstantiateObject(objectPrefab, projectileParentTransform, transform.position, transform.rotation);
        }
    }
}
