using UnityEngine;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    // Components
    private Transform projectileParentTransform;

    // Objects
    [SerializeField] private GameObject objectPrefab;

    void Start()
    {
        // Get components
        projectileParentTransform = GameManager.FindSceneObject("ProjectileManager").transform;

        // Bind inputs
        InputManager.onPlayerThrow += OnPlayerThrow;

        // Subscribe update function
        GameManager.onGameUpdate += OnUpdate;
    }

    void OnUpdate()
    {

    }

    void OnPlayerThrow()
    {
        // Instantiate projectile
        GameManager.InstantiateObject(objectPrefab, projectileParentTransform, transform.position, transform.rotation);
    }
}
