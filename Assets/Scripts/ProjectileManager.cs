using UnityEngine;

public class ProjectileManager : MonoBehaviour
{
    // Objects
    [SerializeField] private GameObject objectPrefab;

    void Awake()
    {
        // Subscribe to scene
        GameManager.SubscribeToScene(gameObject);

        // Bind inputs
        InputManager.onPlayerThrow += OnThrow;
    }
    private void OnDestroy()
    {
        // Unsubscribe from update
        GameManager.UnsubscribeToScene(gameObject);

        // Unsubscribe from inputt
        InputManager.onPlayerThrow -= OnThrow;
    }

    void OnThrow()
    {
        // Instantiate projectile
        GameManager.InstantiateObject(objectPrefab, transform, transform.position, transform.rotation);
    }
}