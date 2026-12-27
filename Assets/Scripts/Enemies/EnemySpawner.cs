using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner EnemySpawnerInstance; // Singleton instance

    [SerializeField] private List<Enemy> enemyPrefabs; // Assign enemy prefabs in Unity Inspector
    [SerializeField] private float spawnInterval = 2f; // Time between spawns

    private readonly float leftEndLimit = -6f;
    private readonly float rightEndLimit = 7f;

    [SerializeField] private bool shouldSpawnEnemies; // Set to true to start spawning
    [SerializeField] private float spawnTimer = 0f;

    private Dictionary<Enemy, Queue<Enemy>> enemyPools = new Dictionary<Enemy, Queue<Enemy>>(); // Pool for each enemy type

    private void Awake()
    {
        if (EnemySpawnerInstance == null)
        {
            EnemySpawnerInstance = this; // Set the singleton instance
        }
        else if (EnemySpawnerInstance != this)
        {
            Destroy(gameObject); // Ensure only one instance exists
        }
    }

    private void Start()
    {
        InitializePools();
    }

    private void Update()
    {
        if (shouldSpawnEnemies)
        {
            spawnTimer += Time.deltaTime;
            if (spawnTimer >= spawnInterval)
            {
                SpawnEnemy();
                spawnTimer = 0f;//spawn timer
            }
        }
    }

    // public void SpawnEnemy()
    // {
    //     if (enemyPrefabs.Count > 0)
    //     {
    //         Enemy randomEnemy = enemyPrefabs[Random.Range(0, enemyPrefabs.Count)];

    //         Renderer transformRenderer = UnityEngine.GameObject.Find("Ground").GetComponent<Renderer>();
    //         float zEndDepth = transformRenderer.bounds.max.z;

    //         Vector3 spawnPosition = new Vector3(Random.Range(leftEndLimit, rightEndLimit), 0, zEndDepth);

    //         //         // Debug.Log(spawnPosition);
    //         Instantiate(randomEnemy, spawnPosition, randomEnemy.transform.rotation);
    //     }
    // }

    private void InitializePools()
    {
        foreach (Enemy enemyPrefab in enemyPrefabs)
        {
            Queue<Enemy> pool = new Queue<Enemy>();

            // Pre-instantiate enemies for the pool
            for (int i = 0; i < 10; i++) // Adjust pool size as needed
            {
                Enemy enemyInstance = Instantiate(enemyPrefab, Vector3.zero, Quaternion.identity);
                enemyInstance.transform.SetParent(this.gameObject.transform);
                enemyInstance.gameObject.SetActive(false); // Deactivate initially
                pool.Enqueue(enemyInstance);
            }

            enemyPools[enemyPrefab] = pool; // Add pool to the dictionary
        }
    }

    public void SpawnEnemy()
    {
        if (enemyPrefabs.Count > 0)
        {
            // Select a random enemy type
            Enemy randomEnemyPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Count)];

            // Get an enemy from the pool
            if (enemyPools[randomEnemyPrefab].Count > 0)
            {
                Enemy enemyToSpawn = enemyPools[randomEnemyPrefab].Dequeue();
                Renderer transformRenderer = GameObject.Find("Ground").GetComponent<Renderer>();
                float zEndDepth = transformRenderer.bounds.max.z;

                Vector3 spawnPosition = new Vector3(Random.Range(leftEndLimit, rightEndLimit), 0, zEndDepth);

                // Activate and position the enemy
                enemyToSpawn.transform.position = spawnPosition;
                enemyToSpawn.transform.rotation = randomEnemyPrefab.transform.rotation;
                enemyToSpawn.gameObject.SetActive(true);
            }
        }
    }

    public void RecycleEnemy(Enemy enemy)
    {
        // Deactivate and return the enemy to its pool
        enemy.gameObject.SetActive(false);

        // Find the correct pool for this enemy type
        foreach (var pool in enemyPools)
        {
            if (pool.Key.GetType() == enemy.GetType())
            {
                pool.Value.Enqueue(enemy);
                break;
            }
        }
    }

    public void StopSpawnEnemy()
    {
        shouldSpawnEnemies = false;
    }




}