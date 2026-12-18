using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    // Adjustable variables
    [SerializeField] private int playerHp;
    [SerializeField] private int requiredKillsForLevel;
    [SerializeField] private float killCountReqMultiplier;
    [SerializeField] private int playerLevel;

    // Unadjustable variables
    [SerializeField] private float enemyKillCounter;
    private int maxPlayerHp;

    // Player sprites
    [SerializeField] private List<Sprite> spriteHpStages;

    // Components
    private SpriteRenderer mySpriteRenderer;

    private void Awake()
    {
        // Subscribe
        GameManager.SubscribeToScene(gameObject);

        GameManager.onPlayerDamage += DamagePlayer;
        GameManager.onEnemyKill += OnEnemyKill;

        // Retrieve components
        mySpriteRenderer = GetComponent<SpriteRenderer>();

        // Set values
        maxPlayerHp = playerHp;
    }

    private void OnDestroy()
    {
        // Unsubscribe
        GameManager.UnsubscribeToScene(gameObject);

        GameManager.onPlayerDamage -= DamagePlayer;
        GameManager.onEnemyKill -= OnEnemyKill;
    }

    // Player damage function
    private void DamagePlayer()
    {
        playerHp -= 1;

        if (playerHp <= 0)
            if (GameManager.onPlayerDeath != null) GameManager.onPlayerDeath.Invoke();

        // Update player sprite
        float stageThreshold = (1f / (spriteHpStages.Count - 1)) * 100f;
        float thresholdPercentage = 100;

        foreach (Sprite sprite in spriteHpStages)
        {
            float hpPercentage = ((float)playerHp / (float)maxPlayerHp) * 100f;

            if (hpPercentage >= thresholdPercentage)
            {
                mySpriteRenderer.sprite = sprite;
                break;
            }
            thresholdPercentage -= stageThreshold;
        }
    }

    // Player level up function
    private void OnEnemyKill()
    {
        enemyKillCounter += 1;

        if (enemyKillCounter >= requiredKillsForLevel)
        {
            playerLevel++;
            enemyKillCounter -= requiredKillsForLevel;
            requiredKillsForLevel = (int)Mathf.Round(requiredKillsForLevel * killCountReqMultiplier);

            if (GameManager.onPlayerLevelUp != null) GameManager.onPlayerLevelUp.Invoke();
        }
    }
}