using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAmmoManager : MonoBehaviour
{
    public Ammo enemyAmmoPrefab = null; // Prefab for enemy ammo

    public int PoolSize = 100; // Number of ammo objects in the pool

    private GameObject[] AmmoArray; // Array to hold the ammo objects

    public static EnemyAmmoManager EnemyAmmoManagerInstance = null;

    public Queue<Transform> enemyAmmoQueue = new Queue<Transform>();

    void Awake()
    {
        if (EnemyAmmoManagerInstance != null)
        {
            DestroyImmediate(gameObject);
            return;
        }
        EnemyAmmoManagerInstance = this;

    }

    void Start()
    {
        // Specify array size
        AmmoArray = new GameObject[PoolSize];

        for (int i = 0; i < PoolSize; i++)
        {
            AmmoArray[i] = Instantiate(enemyAmmoPrefab.gameObject, Vector3.zero, Quaternion.identity);

            Transform ObjTransform = AmmoArray[i].GetComponent<Transform>();
            ObjTransform.parent = transform;
            enemyAmmoQueue.Enqueue(ObjTransform);
            AmmoArray[i].SetActive(false);
        }
    }

    public Transform SpawnEnemyAmmo(Vector3 Position, Quaternion Rotation)
    {
        // Get an ammo object from the pool
        Transform SpawnedAmmo = EnemyAmmoManagerInstance.enemyAmmoQueue.Dequeue();

        // Activate and position the ammo
        SpawnedAmmo.gameObject.SetActive(true);
        SpawnedAmmo.position = Position;
        SpawnedAmmo.rotation = Rotation;

        // Enqueue the ammo back to the pool for future use
        EnemyAmmoManagerInstance.enemyAmmoQueue.Enqueue(SpawnedAmmo);

        return SpawnedAmmo;
    }


}
