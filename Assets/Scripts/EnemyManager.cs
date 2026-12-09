using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    // Adjustable variables
    [SerializeField] private bool enableEnemySpawn;
    [SerializeField] private Vector2 spawnIntervalRange;
    [SerializeField] private float spawnDistance;
    [SerializeField] private Vector2 enemyTargetPos;

    // Unadjustable variables
    private float spawnTimer;
    private float spawnInterval;

    // Objects
    [SerializeField] private GameObject enemyPrefab;

    void Awake()
    {
        // Subscribe to scene
        GameManager.SubscribeToScene(gameObject);

        // Subscribe to update function
        GameManager.onGameUpdate += OnUpdate;
    }

    private void OnUpdate()
    {
        // Enemy spawn
        if (enableEnemySpawn)
            UpdateSpawnTimer();
    }

    private void UpdateSpawnTimer()
    {
        // Update spawn timer
        spawnTimer += Time.deltaTime;

        // Check spawn timer
        if (spawnTimer >= spawnInterval)
        {
            // Reset spawn timer
            spawnTimer -= spawnInterval;
            spawnInterval = Random.Range(spawnIntervalRange.x, spawnIntervalRange.y);

            // Spawn enemy
            SpawnEnemy();
        }
    }

    private void SpawnEnemy()
    {
        // Select random spawn position
        Vector2 randomPos = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f));
        if (randomPos == enemyTargetPos) randomPos = enemyTargetPos + new Vector2(0, 0.1f);

        // Set position to selected distance
        float targetDis = Mathf.Sqrt(Mathf.Pow(randomPos.x, 2) + Mathf.Pow(randomPos.y, 2));
        Vector2 spawnPos = randomPos / targetDis * spawnDistance;

        // Spawn enemy
        GameManager.InstantiateObject(enemyPrefab, transform, spawnPos, transform.rotation);
    }

    private void OnDestroy()
    {
        // Unsubscribe from scene
        GameManager.UnsubscribeToScene(gameObject);
        GameManager.onGameUpdate -= OnUpdate;
    }
}