using System.Collections.Generic;
using UnityEngine;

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
    private float oldDeltaTime;

    // State enum
    public enum GameState
    {
        Playing,
        Selecting
    }
    private static GameState gameState;

    // Object list
    private static List<GameObject> sceneObjects = new List<GameObject>();

    // Delegates / Events
    public delegate void OnInstantiate();
    public static OnInstantiate onInstantiate;

    public delegate void OnUpdate();
    public static event OnUpdate onGameUpdate;
    public static event OnUpdate onSelectUpdate;

    public delegate void OnPlayerInteraction();
    public static OnPlayerInteraction onPlayerDamage;
    public static OnPlayerInteraction onPlayerDeath;
    public static OnPlayerInteraction onPlayerLevelUp;

    public delegate void OnEnemyInteraction();
    public static OnEnemyInteraction onEnemyKill;

    // ------------------------------------------------------------------------------------------------
    // Time management
    // ------------------------------------------------------------------------------------------------

    private void Start()
    {
        // Set start state
        gameState = GameState.Playing;
    }

    // Time management
    private void Update()
    {
        // Prevent the game from invoking update multiple times per frame
        if (Time.deltaTime != oldDeltaTime)
        {
            switch (gameState)
            {
                case GameState.Playing:
                    if (onGameUpdate != null) onGameUpdate.Invoke();
                    break;
                case GameState.Selecting:
                    if (onSelectUpdate != null) onSelectUpdate.Invoke();
                    break;
            }
        }

        oldDeltaTime = Time.deltaTime;
    }

    // State management
    public static void SetGameState(GameState state)
    { 
        gameState = state;

        // Pause projectiles
        foreach (GameObject projectile in FindAllSceneObjects("PlayerWeapon"))
        {
            bool pause = state != GameState.Playing;
            projectile.GetComponent<ThrowableObject>().PauseAnimation(pause);
        }
    }

    // ------------------------------------------------------------------------------------------------
    // Scene management
    // ------------------------------------------------------------------------------------------------

    // Scene objects management
    public static GameObject InstantiateObject(GameObject obj, Transform parent, Vector3 position, Quaternion rotation)
    {
        GameObject instantiatedObj = Instantiate(obj, position, rotation, parent);

        SubscribeToScene(instantiatedObj);

        return instantiatedObj;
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
    public static GameObject FindSceneObject(string tag)
    {
        GameObject returnValue = null;

        foreach (GameObject obj in sceneObjects)
        {
            if (obj.tag == tag)
            {
                if (returnValue != null)
                {
                    Debug.LogError("Multiple objects with target tag found, only first selected instance sent");

                    break;
                }
                else
                {
                    returnValue = obj;
                }
            }
        }

        if (returnValue == null) Debug.LogError("No instance with tag " + tag + " subscribed to current scene");

        return returnValue;
    }

    public static List<GameObject> FindAllSceneObjects(string tag)
    {
        List<GameObject> returnList = new List<GameObject>();

        foreach (GameObject obj in sceneObjects)
        {
            if (obj.tag == tag)
            {
                returnList.Add(obj);
            }
        }

        return returnList;
    }

    public static List<GameObject> GetSceneObjectList() { return sceneObjects; }

    // Clear list
    private void OnApplicationQuit() { sceneObjects.Clear(); }

    // ------------------------------------------------------------------------------------------------
    // Remaining functions
    // ------------------------------------------------------------------------------------------------

    // Score add function
    public static void AddScore(float amount) { score += amount; }

    // Ammo display functions
    public static void SetDisplayMaxAmmo(int value)
    {
        FindSceneObject("AmmoUIDisplay").GetComponent<AmmoDisplay>().SetMaxAmmo(value);
    }

    public static void ReloadAmmoDisplay(List<Sprite> spriteList)
    {
        FindSceneObject("AmmoUIDisplay").GetComponent<AmmoDisplay>().ReloadDisplay(spriteList);
    }

    // Buff functions
    public static void AddBuff(GameObject buffPrefab)
    {
        FindSceneObject("ProjectileManager").GetComponent<ProjectileManager>().AddBuff(buffPrefab);
    }
}