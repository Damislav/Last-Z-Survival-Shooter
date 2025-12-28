using System;
using UnityEngine;

public class Projectile : MonoBehaviour
{

    [SerializeField] private float projectileSpeed = 10f;

    private float damage; // Damage is now set dynamically

    [SerializeField] private float timeToLive = 0f;

    [SerializeField] public bool IsPlayer;



    void Update()
    {
        // Accumulate elapsed time
        timeToLive += Time.deltaTime;

        if (IsPlayer)
        {
            // Move forward at projectileSpeed
            transform.position += Vector3.forward * projectileSpeed * Time.deltaTime;
        }
        else
        {
            transform.position += Vector3.back * projectileSpeed * Time.deltaTime;
        }
    }

    public void SetDamage(float newDamage)
    {
        damage = newDamage;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerHealth>()?.DamagePlayer(damage);
            HandleHit();
        }
        if (other.CompareTag("Boost"))
        {
            other.GetComponent<Boost>()?.DamageBoost(damage);

            HandleHit();
        }
        if (other.CompareTag("Enemy"))
        {
            other.GetComponent<Enemy>()?.TakeDamage(damage);
            HandleHit();

        }
    }



    private void HandleHit()
    {
        Die();
    }

    //change projectile speed from enemy attack script
    public void SetSpeed(float projectileSpeed)
    {
        this.projectileSpeed = projectileSpeed;
    }

    private void Die()
    {
        CancelInvoke();
        gameObject.SetActive(false);
    }

}
