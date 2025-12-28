using UnityEngine;

public class Pickup : MonoBehaviour
{

    public enum PickupType
    {
        Pistol,
        Shotgun,
        Rifle,
        Health,
    }

    public PickupType pickupType;

    [SerializeField]
    private float RotationSpeed = 20f;

    [SerializeField] private float pickupSpeed = 1f; // Speed at which the pickup moves downwards

    private void Update()
    {
        // transform.position -= transform.forward * Time.deltaTime * pickupSpeed; // Ensure the pickup always faces downwards
        transform.Rotate(Vector3.up, RotationSpeed * Time.deltaTime); // Rotate the pickup for visual effect    

        transform.position += Vector3.back * Time.deltaTime * pickupSpeed; // Move the pickup downwards

    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Add the pickup logic here, e.g., increase score, health, etc.
            Debug.Log("Pickup collected!");

            // Optionally destroy the pickup after collection
            Destroy(gameObject);
        }
    }

    protected virtual void PickUpBy(GameObject picker)
    {
        HandleVFX();
    }


    protected virtual void HandleVFX()
    {
        // ¸GetComponent<PickupVFX>().PlayVFX();
        Destroy(this.gameObject);
    }
}
