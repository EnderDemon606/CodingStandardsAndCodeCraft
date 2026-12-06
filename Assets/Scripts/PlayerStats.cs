using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    // Adjustable variables
    [SerializeField] private int playerHp;

    private void Awake()
    {
        // Subscribe to scene
        GameManager.SubscribeToScene(gameObject);

        // Subscribe to damage event
        GameManager.onPlayerDamage += DamagePlayer;
    }

    // Player damage function
    private void DamagePlayer()
    {
        playerHp -= 1;

        if (playerHp <= 0)
            if (GameManager.onPlayerDeath != null) GameManager.onPlayerDeath.Invoke();
    }
}
