using System.Collections.Generic;
using UnityEngine;

public class PickupSpawner : MonoBehaviour
{
    [SerializeField] List<GameObject> pickupPrefabs;
    [SerializeField] List<Transform> spawnPoints;

    [SerializeField] bool shouldSpawnPickups = false;


    // private void Start()
    // {
    //     SpawnPickups();
    // }


    private void Update()
    {
        if (shouldSpawnPickups)
        {
            SpawnPickups();

        }
    }

    private void SpawnPickups()
    {
        foreach (Transform spawnPoint in spawnPoints)
        {
            int randomIndex = Random.Range(0, pickupPrefabs.Count);
            GameObject pickup = Instantiate(pickupPrefabs[randomIndex], spawnPoint.position, Quaternion.identity);
            pickup.transform.SetParent(spawnPoint);
        }
        shouldSpawnPickups = false; // Ensure pickups are spawned only once
    }
}