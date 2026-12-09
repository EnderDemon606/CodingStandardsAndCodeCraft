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

            GameManager.InstantiateObject(selectedPrefab, transform, transform.position, transform.rotation);

            // Remove ammo from lists
            loadedAmmo.RemoveAt(0);

            ReloadAmmoUI();
        }
    }

    private void ReloadAmmoUI()
    {
        List<Sprite> spriteList = new List<Sprite>();

        foreach (GameObject ammo in loadedAmmo)
        {
            spriteList.Add(ammo.GetComponent<ThrowableObject>().GetSprite());
        }

        GameManager.ReloadAmmoDisplay(spriteList);
    }
}