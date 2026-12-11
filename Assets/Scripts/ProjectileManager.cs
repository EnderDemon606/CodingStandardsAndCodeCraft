using UnityEngine;
using System.Collections.Generic;

public class ProjectileManager : MonoBehaviour
{
    // Adjustable variables
    [SerializeField] private int startAmmoAmount;
    [SerializeField] private float ammoReloadCooldown;
    [SerializeField] private int maxAmmo;

    // Unadjustable variables
    private int throwCount;
    private int repeatAmount;
    private float ammoCooldownTimer;

    // Objects
    [SerializeField] private List<GameObject> objectPrefabs;
    [SerializeField] private List<int> objectRepeatWeight;

    // Ammo list
    private List<GameObject> loadedAmmo;

    // Projectile tags (decide what buffs apply to projectiles)
    public enum ThrowableObjectTags
    {
        metal,
        container
        // Add new tags at the bottom, doing otherwise will shuffle tags on existing objects
    }

    // Active buffs
    [SerializeField] private List<GameObject> activeBuffs;

    void Awake()
    {
        // Subscribe to scene
        GameManager.SubscribeToScene(gameObject);

        // Bind inputs
        InputManager.onPlayerThrow += OnThrow;

        // Subscribe update function
        GameManager.onGameUpdate += OnUpdate;

        // Set values
        loadedAmmo = new List<GameObject>();
        repeatAmount = objectRepeatWeight[0];
    }

    private void Start()
    {
        // Load ammo
        for (int i = 0; i < startAmmoAmount; i++)
        {
            LoadAmmo();
        }

        // Initialize UI display
        GameManager.SetDisplayMaxAmmo(maxAmmo);

        ReloadAmmoUI();
    }

    private void OnDestroy()
    {
        // Unsubscribe from update
        GameManager.UnsubscribeToScene(gameObject);

        // Unsubscribe from inputt
        InputManager.onPlayerThrow -= OnThrow;
    }

    private void OnUpdate()
    {
        // Reload ammo
        ammoCooldownTimer += Time.deltaTime;

        if (ammoCooldownTimer > ammoReloadCooldown)
        {
            ammoCooldownTimer -= ammoReloadCooldown;

            if (loadedAmmo.Count < maxAmmo) LoadAmmo();
        }
    }

    private void LoadAmmo()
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

        loadedAmmo.Add(selectedPrefab);

        ReloadAmmoUI();
    }

    private void OnThrow()
    {
        if (loadedAmmo.Count > 0)
        {
            // Throw loaded ammo
            GameObject selectedPrefab = loadedAmmo[0];

            GameObject instantiatedObj = GameManager.InstantiateObject(selectedPrefab, transform, transform.position, transform.rotation);

            // Apply projectile buffs
            foreach (GameObject buff in activeBuffs)
            {
                foreach (ThrowableObjectTags buffTag in buff.GetComponent<ProjectileBuff>().GetApplicableTags())
                {
                    if (selectedPrefab.GetComponent<ThrowableObject>().GetTags().Contains(buffTag))
                    {
                        // Apply buff to projectile
                        Instantiate(buff, instantiatedObj.transform);
                        break;
                    }
                }
            }

            // Remove ammo from lists
            loadedAmmo.RemoveAt(0);

            ReloadAmmoUI();
        }
    }

    private void ReloadAmmoUI()
    {
        // Reload ammo UI
        List<Sprite> spriteList = new List<Sprite>();

        for (int i = 0; i < loadedAmmo.Count; i++)
        {
            spriteList.Add(loadedAmmo[i].GetComponent<ThrowableObject>().GetSprite());
        }

        GameManager.ReloadAmmoDisplay(spriteList);
    }
}