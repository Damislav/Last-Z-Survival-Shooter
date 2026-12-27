using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShooter : MonoBehaviour
{

    // Events for shooting speed changes
    public static Action<float, float> onShootSpeedChanged;
    // Events for projectile changes
    public static Action<float, float> onShootProjectileChanged;
    // Events for projectile damage changes
    public static Action<float, float> onShootProjectileDamageChanged;
    // Event for shot fired
    public static Action onShotFired;

    [Header("Weapons")]

    
    [SerializeField] private List<GameObject> weapons; // List of weapons
    // Current weapon index
    [SerializeField] private int currentWeaponIndex = 0; // Index of the currently equipped weapon
    // Current weapon component
    [SerializeField] private Weapon currentWeapon;


    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private Transform weaponMuzzleVFX;
    [SerializeField] private Transform firePoint;

    [Header("Defaults")]
    [SerializeField] private float defaultShotsPerSecond = 2f; // Corrected fire rate
    [SerializeField] private float defaultProjectileDamage = 10f; // Default player damage
    [SerializeField] private float defaultProjectileSpeed = 25f;

    [Space]
    [Header("Preview only")]
    [SerializeField] private float currentShotsPerSecond;
    [SerializeField] private float currentProjectileDamage;
    [SerializeField] private float currentProjectileSpeed;

    private float nextShotTime = 0f;

    private void Awake()
    {
        //reset all weapons to inactive state
        weapons.ForEach(weapon => weapon.SetActive(false));



        // Activate the current weapon based on the index
        currentWeapon = weapons[currentWeaponIndex].GetComponent<Weapon>();
        currentWeapon.gameObject.SetActive(true);
        PlayerAnimationController.Instance.ResetAnimationBools();
        PlayerAnimationController.Instance.animator.SetBool(currentWeapon.name, true);

    }

    private void Start()
    {
        // Set default values
        currentShotsPerSecond = defaultShotsPerSecond;
        currentProjectileDamage = defaultProjectileDamage;
        currentProjectileSpeed = defaultProjectileSpeed;

        // Subscribe to events
        onShootSpeedChanged += OnShootSpeedChanged;
        onShootProjectileChanged += OnShootProjectile;
        onShootProjectileDamageChanged += OnShootProjectileDamageChanged;
        onShotFired += OnShotFired;

        // Subscribe to pickup events
        Pickup.onPickupCollected += HandlePickupCollected;
    }

    private void HandlePickupCollected(Pickup.PickupType pickupType)
    {
        switch (pickupType)
        {
            case Pickup.PickupType.Pistol:
                SwitchWeapon((int)Pickup.PickupType.Pistol);
                // Debug.Log($"Collected {pickupType} pickup.");
                break;
            case Pickup.PickupType.Shotgun:
                SwitchWeapon((int)Pickup.PickupType.Shotgun);
                // Debug.Log($"Collected {pickupType} pickup.");
                break;
            case Pickup.PickupType.Rifle:
                SwitchWeapon((int)Pickup.PickupType.Rifle);
                // Debug.Log($"Collected {pickupType} pickup.");
                break;
            case Pickup.PickupType.Health:
                // Handle health pickup logic
                // Debug.Log($"Collected {pickupType} pickup.");
                break;
            default:
                Debug.LogWarning("Unknown pickup type!");
                break;
        }
    }

    private void Update()
    {
        if (Time.time >= nextShotTime)
        {
            if (Input.GetMouseButton(0)) // Hold for auto-fire
            {
                Shoot();
                nextShotTime = Time.time + (1f / currentShotsPerSecond); // Correct fire rate
            }
        }
    }

    private void Shoot()
    {
        if (projectilePrefab != null)
        {
            // Instantiate projectile at firePoint
            // Projectile newProjectile = Instantiate(projectilePrefab, transform.position, projectilePrefab.transform.rotation);       

            Transform spawnedTransform = AmmoManager.AmmoManagerSingleton.SpawnAmmo(firePoint.position, projectilePrefab.transform.rotation);
            Projectile newProjectile = spawnedTransform.GetComponent<Projectile>();

            weaponMuzzleVFX.GetComponent<ParticleSystem>().Play();
            newProjectile.IsPlayer = true;
            newProjectile.SetDamage(currentProjectileDamage); // Assign damage
            newProjectile.SetSpeed(currentProjectileSpeed);

        }
    }

    private void OnShootSpeedChanged(float speedMultiplier, float duration)
    {
        currentProjectileSpeed *= speedMultiplier;
        Invoke(nameof(ResetProjectileSpeed), duration);
    }

    private void OnShootProjectile(float shotsPerSecondMultiplier, float duration)
    {
        currentShotsPerSecond *= shotsPerSecondMultiplier;
        Invoke(nameof(ResetShotProjectile), duration);
    }

    private void OnShootProjectileDamageChanged(float damageMultiplier, float duration)
    {
        currentProjectileDamage *= damageMultiplier;
        Invoke(nameof(ResetProjectileDamage), duration);
    }

    private void OnShotFired()
    {
        // AudioManager.Instance.ShotFired(gunShot);
    }

    private void ResetProjectileSpeed()
    {
        currentProjectileSpeed = defaultProjectileSpeed;
    }

    private void ResetShotProjectile()
    {
        currentShotsPerSecond = defaultShotsPerSecond;
    }

    private void ResetProjectileDamage()
    {
        currentProjectileDamage = defaultProjectileDamage;
    }

    private void SwitchWeapon(int index)
    {


        weapons.ForEach(weapon => weapon.SetActive(false));
        currentWeaponIndex = index;
        currentWeapon = weapons[index].GetComponent<Weapon>();
        currentWeapon.gameObject.SetActive(true);

        Debug.Log($"Switched to weapon: {currentWeapon.name}");

        // Reset animation states
        PlayerAnimationController.Instance.ResetAnimationBools();
        // Set the animation bool for the current weapon
        PlayerAnimationController.Instance.animator.SetBool(currentWeapon.name, true);
    }



    private void OnDestroy()
    {
        // Unsubscribe to prevent memory leaks
        onShootSpeedChanged -= OnShootSpeedChanged;
        onShootProjectileChanged -= OnShootProjectile;
        onShootProjectileDamageChanged -= OnShootProjectileDamageChanged;
        onShotFired -= OnShotFired;
        Pickup.onPickupCollected -= HandlePickupCollected;
    }
}
