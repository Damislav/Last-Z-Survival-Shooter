using System.Collections;
using UnityEngine;
using TMPro;

public class Boost : MonoBehaviour
{

    public enum BoostType
    {
        None,
        Speed,
        Strength,
    }


    [SerializeField] private BoostType boostType; // ✅ Will appear in 

    [Header("Boost Player Stats")]
    [Space]
    [SerializeField] private float boostPlayerSpeed = 5f;
    [SerializeField] private float boostPlayerShootSpeed;
    [SerializeField] private float boostPlayerShotsPerSecond = 5f;
    [SerializeField] private float boostPlayerShootDamage;

    [Header("Boost own stats")]
    [Space]
    [SerializeField] private float BoostHealth;
    [SerializeField] private float maxBoostHealth = 20f;
    [SerializeField] private float boostDamage = 20f;
    [SerializeField] private float boostDuration;

    [Tooltip("Added to the world speed. Negative = slower than the world.")]
    [SerializeField] private float extraSpeed;

    //Boots own UI
    [Header("Boost UI")]
    [Space]
    [SerializeField] TextMeshPro healthUI;

    [Header("VFX")]
    [SerializeField] private GameObject deathVFX;
    [SerializeField] private GameObject hitVFX;

    private void Start()
    {
        BoostHealth = maxBoostHealth;
        healthUI.text = BoostHealth.ToString();

    }

    private void Update()
    {

        BoostLifeHealth();
        MoveForward();
    }

    private void MoveForward()
    {
        // World speed plus this boost's own extra speed
        transform.position += Vector3.back * (WorldScroller.Speed + extraSpeed) * Time.deltaTime;
    }

    // Method to handle the boost's health and destruction
    private void BoostLifeHealth()
    {
        if (BoostHealth <= 0)
        {

            Destroy(this.gameObject);
            //#### instantiate death vfx // pooling later to implm
            Instantiate(deathVFX);
        }
    }


    // Method to handle collision with the player
    void OnTriggerEnter(Collider other)
    {
        //this only happens if player enters boost
        // Checking if the other object is tagged as "Player"
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player has hit me");
            PlayerHealth.Instance.DamagePlayer(boostDamage);
        }
    }

    // Method to handle damage taken by the boost
    public void DamageBoost(float damage)
    {
        //damage myself
        BoostHealth -= damage;

        //update ui
        UpdateBoostUI();

        //hit vfx
        GameObject vfxGO = Instantiate(hitVFX, transform.position, Quaternion.identity);
        Destroy(vfxGO, 1f);

        // Check if the boost's health has reached zero
        if (BoostHealth <= 0)
        {
            //check what type of boost it is
            switch (boostType)
            {
                case BoostType.Speed:
                    SpeedBoost();
                    break;


                case BoostType.Strength:
                    StrengthBoost();
                    break;

                case BoostType.None:
                    Debug.Log($"Generic boost destroyed");
                    UpdateBoostUI();
                    Destroy(gameObject); // Destroy Boost if health reaches zero

                    GameObject deathVFXGo = Instantiate(deathVFX, transform.position, Quaternion.identity);
                    Destroy(deathVFXGo, 1f);

                    break;
            }
        }
    }

    public void SpeedBoost()
    {
        Debug.Log($"Give me Speed boost");

        // Invoke the event to change player speed, shoot speed, and shots per second
        PlayerController.onChangePlayerSpeed?.Invoke(boostPlayerSpeed, boostDuration);
        PlayerShooter.onShootSpeedChanged?.Invoke(boostPlayerShootSpeed, boostDuration);
        PlayerShooter.onShootProjectileChanged?.Invoke(boostPlayerShotsPerSecond, boostDuration);

        // Update the UI to reflect the boost's health
        UpdateBoostUI();
        Destroy(gameObject); // Destroy Boost if health reaches zero
    }

    public void StrengthBoost()
    {
        Debug.Log($"Give me strength boost");
        // Invoke the event to change player shoot damage
        PlayerShooter.onShootProjectileDamageChanged?.Invoke(boostPlayerShootDamage, boostDuration);
        UpdateBoostUI();
        Destroy(gameObject); // Destroy Boost if health reaches zero
    }

    private void UpdateBoostUI()
    {
        healthUI.text = BoostHealth.ToString();
    }

}
