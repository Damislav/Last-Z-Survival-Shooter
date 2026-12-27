using UnityEngine;

public class GameManager : MonoBehaviour
{


    [Header("Components")]
    [Space]
    [SerializeField] private BoostSpawner boostSpawner;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerShooter playerShooter;
    [SerializeField] private WorldScroller worldScroller;

    [Header("Game State")]
    [Space]
    [SerializeField] private bool isGameOver = false;

    private void Start()
    {
        StartGame();
    }

    private void Update()
    {
        if (!isGameOver && playerHealth.CurrentHealth <= 0)
        {
            GameOver();
        }
    }

    private void StartGame()
    {
        isGameOver = false;
        // Debug.Log("Game Started!");

        // Example: Start spawning enemies and boosts

        // boostSpawner?.SpawnBoost();
        // enemySpawner?.SpawnEnemy();
    }

    public void GameOver()
    {
        isGameOver = true;
        Debug.Log("Game Over!");

        // Stop enemy and boost spawning
        if (boostSpawner != null) boostSpawner.StopSpawnBoost();
        if (enemySpawner != null) enemySpawner.StopSpawnEnemy();

        // Stop the world from scrolling (ground, enemies, boosts, pickups)
        if (worldScroller != null) worldScroller.Stop();

        // Disable player shooting
        if (playerShooter != null) playerShooter.enabled = false;

        // Handle player death
        playerHealth.HandleDeath();
    }


}
