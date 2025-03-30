using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{

    [SerializeField] public float CurrentHealth { get; private set; }

    private float maxPlayerHealth = 100f;

    private bool isDead = false;

    private void Start()
    {
        CurrentHealth = maxPlayerHealth;
    }

    public void DamagePlayer(float amount)
    {
        if (isDead) return;

        CurrentHealth -= amount;
        if (CurrentHealth <= 0)
        {
            // Trigger death (e.g., animations, sounds, etc.)
            isDead = true;
            HandleDeath();
        }
    }

    private void HandleDeath()
    {
        // You can add death-related actions here (animations, sounds, etc.)
        Debug.Log("Player has died.");

        // Destroy the player object after the death process is handled
        Destroy(gameObject);
    }



}