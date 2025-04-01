using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float movementSpeed;

    [SerializeField] private float enemyHealth;
    [SerializeField] private float maxEnemyHealth = 20f;

    private float standingPlayerDamage = 10f;

    [SerializeField] private GameObject enemyDeathVfx;

    private void Start()
    {
        enemyHealth = maxEnemyHealth;

    }

    private void Update()
    {
        if (transform.position.z < -35f) // Adjust based on your game logic
        {
            Deactivate();
        }
        EnemyMoveForward();

    }

    private void EnemyMoveForward()
    {
        transform.position += Vector3.back * movementSpeed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            playerHealth.DamagePlayer(standingPlayerDamage);
        }
    }

    public void TakeDamage(float projectileDamage)
    {
        enemyHealth -= projectileDamage;
        if (enemyHealth <= 0)
        {
            Instantiate(enemyDeathVfx, transform.position, transform.rotation);
            // Destroy(this.gameObject);¸
            Deactivate();

        }
    }

    [Obsolete]
    private void OnDisable()
    {
        // Recycle the enemy when it is deactivated

        EnemySpawner.EnemySpawnerInstance?.RecycleEnemy(this); ;

    }


    public void Deactivate()
    {
        // Deactivate the enemy (e.g., after being defeated)
        gameObject.SetActive(false);
    }

}