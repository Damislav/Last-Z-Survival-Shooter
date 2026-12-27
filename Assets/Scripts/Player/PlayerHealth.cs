using System;
using UnityEngine;


public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance; // Singleton instance

    // Current player health
    public float CurrentHealth { get; private set; }

    // Reference to the HealthUI component
    [SerializeField] private PlayerHealthUI healthUI;

    // Maximum player health
    [SerializeField] private float maxPlayerHealth = 100f;

    // Track if player is dead
    private bool isDead = false;

    private void Start()
    {
        // Initialize singleton instance
        if (healthUI == null)
        {
            Debug.LogError("HealthUI instance is not set in the scene.");
        }
        else
        {
            // Initialize player health
            CurrentHealth = maxPlayerHealth;
            // Update health UI
            healthUI.UpdateText(CurrentHealth);
        }
    }

    /// <summary>
    /// Damages the player by the specified amount
    /// </summary>
    /// <param name="amount">Amount of damage to deal</param>
    /// <returns>True if the player died, false otherwise</returns>

    public void AddHealth(float amount)
    {
        // Check if player is already dead
        if (isDead) return;

        // Increase health
        this.CurrentHealth += amount;

        // Clamp health to maxPlayerHealth
        if (CurrentHealth > maxPlayerHealth)
        {
            CurrentHealth = maxPlayerHealth;
        }

        // Update UI with new health value
        healthUI.UpdateText(CurrentHealth);
    }

    public float GetPlayerHealth()
    {
        if (!isDead)
        {
            return CurrentHealth;
        }
        else
        {
            return 0f; // Return 0 if the player is dead
        }
    }

    public void DamagePlayer(float amount)
    {
        // Check if player is already dead
        if (isDead) return;

        // Reduce health
        this.CurrentHealth -= amount;

        // Update UI with new health value
        healthUI.UpdateText(CurrentHealth);

        // Check if player is dead
        if (CurrentHealth <= 0)
        {
            // Trigger death (e.g., animations, sounds, etc.)
            isDead = true;
            HandleDeath();
        }
    }

    public void HandleDeath()
    {
        // You can add death-related actions here (animations, sounds, etc.)
        Debug.Log("Player has died.");

        // Destroy the player object after the death process is handled
        Destroy(gameObject);


    }



}