using UnityEngine;
using System.Collections.Generic;

public class ProjectileManager : MonoBehaviour
{
    // Unadjustable variables
    private int throwCount;
    private int repeatAmount;

    // Objects
    [SerializeField] private List<GameObject> objectPrefabs;
    [SerializeField] private List<int> objectRepeatWeight;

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
        // Check if current prefab repeats
        if (repeatAmount > 0)
        {
            repeatAmount--;
        }
        else
        {
            throwCount++;
            if (throwCount >= objectPrefabs.Count) throwCount = 0;

            repeatAmount = objectRepeatWeight[throwCount];
        }

        // Select prefab
        GameObject selectedPrefab;

        selectedPrefab = objectPrefabs[throwCount];

        // Instantiate projectile
        GameManager.InstantiateObject(selectedPrefab, transform, transform.position, transform.rotation);
    }
}