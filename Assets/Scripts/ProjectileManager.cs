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
    [SerializeField, Range(1,10)] private List<int> objectAppearRate;

    // Ammo list
    private List<GameObject> loadedAmmo;

    // Active buffs
    [SerializeField] private List<GameObject> activeBuffs;


    // Projectile tags (decide what buffs apply to projectiles)
    public enum ThrowableObjectTags
    {
        metal,
        container
        // Add new tags at the bottom, doing otherwise will shuffle tags on existing objects
    }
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
        repeatAmount = objectAppearRate[0];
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

            repeatAmount = objectAppearRate[throwCount] - 1;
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
                PlayerBuff buffScript = buff.GetComponent<PlayerBuff>();

                foreach (ThrowableObjectTags buffTag in buffScript.GetApplicableTags())
                {
                    ThrowableObject projectileScript = selectedPrefab.GetComponent<ThrowableObject>();

                    if (buffScript.GetBuffTarget() == PlayerBuff.BuffTarget.Projectile && projectileScript.GetTags().Contains(buffTag))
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

    public void AddBuff(GameObject buffPrefab)
    {
        activeBuffs.Add(buffPrefab);

        // Apply buff to player
        if (buffPrefab.GetComponent<PlayerBuff>().GetBuffTarget() == PlayerBuff.BuffTarget.Player)
            AddPlayerBuff(buffPrefab);
    }

    private void AddPlayerBuff(GameObject buffPrefab)
    {
        Transform playerTransform = GameManager.FindSceneObject("Player").transform;

        // Apply buff to projectile
        Instantiate(buffPrefab, playerTransform);
    }

    public float GetReloadCooldown() { return ammoReloadCooldown; }

    public void SetReloadCooldown(float value) { ammoReloadCooldown = value; }
}