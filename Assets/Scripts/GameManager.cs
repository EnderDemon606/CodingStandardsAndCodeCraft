public static class GameManager
{
    // Variables
    private static float score;

    // Delegates / Events
    public delegate void OnEnemyDeath();
    public static OnEnemyDeath onEnemyDeath;

    public static void AddScore(float value)
    {
        score += value;
    }
}