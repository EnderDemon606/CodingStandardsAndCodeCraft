using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    // ------------------------------------------------------------------------------------------------
    // Duplication check
    // ------------------------------------------------------------------------------------------------

    private static GameManager instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogError("Multiple GameManager instances detected, duplicate interation destroyed");

            Destroy(gameObject);
        }

        instance = this;
    }

    // ------------------------------------------------------------------------------------------------
    // Declarations
    // ------------------------------------------------------------------------------------------------

    // Adjustable variables
    [SerializeField] public static int playerHp;

    // Unadjustable variables
    public static float score { get; private set; }

    // Object list
    private static List<GameObject> sceneObjects = new List<GameObject>();

    // Delegates / Events
    public delegate void OnInstantiate();
    public static OnInstantiate onInstantiate;

    public delegate void OnUpdate();
    public static event OnUpdate onGameUpdate;

    public delegate void OnPlayerInteraction();
    public static OnPlayerInteraction onPlayerDamage;
    public static OnPlayerInteraction onPlayerDeath;

    // ------------------------------------------------------------------------------------------------
    // Scene management
    // ------------------------------------------------------------------------------------------------

    // Time management
    private void Update() { if (onGameUpdate != null) onGameUpdate.Invoke(); }

    // Scene objects management
    public static void InstantiateObject(GameObject obj, Transform parent, Vector3 position, Quaternion rotation)
    {
        GameObject instantiatedObj = Instantiate(obj, position, rotation, parent);

        SubscribeToScene(instantiatedObj);
    }

    public static void DestroyObject(GameObject obj)
    {
        UnsubscribeToScene(obj);

        Destroy(obj);
    }

    // Subscribe functions
    public static void SubscribeToScene(GameObject obj) { sceneObjects.Add(obj); }
    public static void UnsubscribeToScene(GameObject obj) { sceneObjects.Remove(obj); }

    // List search functions
    public static GameObject FindSceneObject(string name)
    {
        GameObject returnValue = null;

        foreach (GameObject obj in sceneObjects)
        {
            if (obj.name == name)
            {
                if (returnValue != null)
                {
                    Debug.LogError("Multiple objects with target name found, only first selected instance sent"); // Function not added yet

                    break;
                }
                else
                {
                    returnValue = obj;
                }
            }
        }

        return returnValue;
    }

    public static List<GameObject> GetSceneObjectList() { return sceneObjects; }

    // Clear list
    private void OnApplicationQuit() { sceneObjects.Clear(); }

    // ------------------------------------------------------------------------------------------------
    // Remaining functions
    // ------------------------------------------------------------------------------------------------

    // Score add function
    public static void AddScore(float amount) { score += amount; }
}