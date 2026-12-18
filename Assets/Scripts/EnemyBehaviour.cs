using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{
    // Adjustable variables
    [SerializeField] private Vector2 targetPos;
    [SerializeField] private float moveSpeed;
    [SerializeField] private int health;

    // Unadjustable variables
    private float deathTimer;
    private float deathAniDuration;

    // States
    enum EnemyState
    {
        Active,
        Dead
    }
    private EnemyState state;

    // Components
    private ParticleSystem myParticleSystem;

    void Start()
    {
        // Subscribe to update
        GameManager.onGameUpdate += OnUpdate;

        // Retrieve components
        myParticleSystem = GetComponent<ParticleSystem>();
    }

    public void SetupStats(Vector2 targetPos, float moveSpeed)
    {
        // Set state
        state = EnemyState.Active;

        // Set values
        this.targetPos = targetPos;
        this.moveSpeed = moveSpeed;
    }

    private void OnUpdate()
    {
        // Point to target position
        RotateObject();

        // State machine
        switch (state)
        {
            case EnemyState.Active:

                // Calculate distance
                Vector2 myPos = transform.position;
                float targetDis = Mathf.Sqrt(Mathf.Pow(myPos.x - targetPos.x, 2) + Mathf.Pow(myPos.y - targetPos.y, 2));

                // Calculate movement distance
                Vector2 posDiff = targetPos - myPos;
                Vector3 moveValue = posDiff / targetDis * moveSpeed * Time.deltaTime;

                // Move enemy
                transform.position += moveValue;

                break;

            case EnemyState.Dead:

                // Check death animaton timer
                deathTimer += Time.deltaTime;

                // Delete enemy
                if (deathTimer >= deathAniDuration)
                    GameManager.DestroyObject(gameObject);

                break;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (state == EnemyState.Active)
        {
            // Damage player if collision with player activates
            if (collision.transform.tag == "Player")
            {
                GameManager.onPlayerDamage.Invoke();

                StartEnemyDeath();
            }

            // Damage enemy if collision with player weapon activates
            if (collision.transform.tag == "PlayerWeapon")
            {
                health -= 1;

                if (health <= 0) StartEnemyDeath();

                collision.transform.parent.GetComponent<ThrowableObject>().OnHit();
            }
        }
    }

    private void StartEnemyDeath()
    {
        // Switch states
        state = EnemyState.Dead;

        // Play death animation particles
        myParticleSystem.Play();
        GetComponent<SpriteRenderer>().enabled = false;

        // Set death animation duration
        deathAniDuration = myParticleSystem.main.duration;

        // Initiate death event
        if (GameManager.onEnemyKill != null) GameManager.onEnemyKill.Invoke();
    }

    private void OnDestroy()
    {
        // Unsubscribe from update
        GameManager.onGameUpdate -= OnUpdate;
    }

    private void RotateObject()
    {
        // Source: https://discussions.unity.com/t/how-do-i-rotate-a-2d-object-to-face-another-object/187072
        Vector3 objectPos = transform.position;
        targetPos.x = targetPos.x - objectPos.x;
        targetPos.y = targetPos.y - objectPos.y;

        float angle = Mathf.Atan2(targetPos.y, targetPos.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle + 90f));
    }
}