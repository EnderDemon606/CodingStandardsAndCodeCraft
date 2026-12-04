using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    // ------------------------------------------------------------------------------------------------
    // Declarations
    // ------------------------------------------------------------------------------------------------

    // Variables
    public static float score { get; private set; }

    // Object list
    private static List<GameObject> sceneObjects = new List<GameObject>();

    // Delegates / Events
    public delegate void OnInstantiate();
    public static OnInstantiate onInstantiate;

    // ------------------------------------------------------------------------------------------------
    // Scene management
    // ------------------------------------------------------------------------------------------------

    // Scene objects list management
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

    public static void SubscribeToScene(GameObject obj) { sceneObjects.Add(obj); }
    public static void UnsubscribeToScene(GameObject obj) { sceneObjects.Remove(obj); }

    public static GameObject FindGameObject(string name)
    {
        GameObject returnValue = null;
        bool isDuplicate = false;

        foreach (GameObject obj in sceneObjects)
        {
            if (obj.name == name)
            {
                returnValue = obj;

                if (isDuplicate)
                {
                    Debug.LogError("Multiple objects with target name found, use FindAllGameObjects instead");

                    return null;
                }
                else
                {
                    isDuplicate = true;
                }
            }
        }

        return returnValue;
    }

    // ------------------------------------------------------------------------------------------------
    // Remaining functions
    // ------------------------------------------------------------------------------------------------

    // Score add function
    public static void AddScore(float value) { score += value; }
}