using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Tooltip("Extra speed on top of the world speed. 0 = moves with the world.")]
    [SerializeField] private float extraSpeed;

    [SerializeField] private float enemyHealth;
    [SerializeField] private float maxEnemyHealth = 20f;

    private float standingPlayerDamage = 10f;

    //##TODO [SerializeField] private GameObject enemyDeathVfx;
    [SerializeField] private GameObject enemyHitVfx;

    private void Start()
    {
        enemyHealth = maxEnemyHealth;
    }

    private void Update()
    {
        if (transform.position.z < -35f) // Adjust based on your game logic
        {
            // Enemy has moved past the player, deactivate it
            Deactivate();
        }

        // Move the enemy forward based on the world speed and extra speed
        EnemyMoveForward();
    }

    private void EnemyMoveForward()
    {
        // Move the enemy forward based on the world speed and extra speed
        transform.position += Vector3.back * (WorldScroller.Speed + extraSpeed) * Time.deltaTime;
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
            //##TODO     Instantiate(enemyDeathVfx, transform.position, transform.rotation);
            // Destroy(this.gameObject);¸
            Deactivate();
        }

        // Instantiate hit VFX at the enemy's position
        GameObject vfxGO = Instantiate(enemyHitVfx, transform.position, Quaternion.identity);
        // Destroy the hit VFX after a short duration to avoid cluttering the scene
        Destroy(vfxGO, 2f);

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