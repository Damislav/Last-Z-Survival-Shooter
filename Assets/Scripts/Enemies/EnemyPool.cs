using System.Collections.Generic;
using UnityEngine;

public class EnemyPool : MonoBehaviour
{
    public static EnemyPool EnemyPoolInstance;

    [System.Serializable]
    public class EnemyType
    {
        public string name;
        public GameObject enemyPrefab;
        public int poolSize;
    }

    public List<EnemyType> enemyTypes;
    private Dictionary<string, Queue<GameObject>> poolDictionary;

    void Awake()
    {
        if (EnemyPoolInstance == null)
        {
            EnemyPoolInstance = this;
        }

        poolDictionary = new Dictionary<string, Queue<GameObject>>();

        foreach (var enemyType in enemyTypes)
        {
            Queue<GameObject> enemyQueue = new Queue<GameObject>();
            for (int i = 0; i < enemyType.poolSize; i++)
            {
                GameObject enemy = Instantiate(enemyType.enemyPrefab);
                enemy.SetActive(false);
                enemyQueue.Enqueue(enemy);
            }

            poolDictionary.Add(enemyType.name, enemyQueue);
        }
    }

    public GameObject GetEnemy(string enemyName, Vector3 position, Quaternion rotation)
    {
        if (!poolDictionary.ContainsKey(enemyName) || poolDictionary[enemyName].Count == 0)
        {
            Debug.LogWarning($"No avaiilable enemies of type {enemyName} in the pool.");
            return null;
        }

        GameObject enemy = poolDictionary[enemyName].Dequeue();
        enemy.transform.position = position;
        enemy.transform.rotation = rotation;
        enemy.SetActive(true);
        return enemy;
    }

    public void ReturnEnemy(string enemyName, GameObject enemy)
    {
        enemy.SetActive(false);
        poolDictionary[enemyName].Enqueue(enemy);
    }


}