using System;
using System.Collections.Generic;
using UnityEngine;

public class Pickup : MonoBehaviour
{
    public static Action<PickupType> onPickupCollected;

    public enum PickupType
    {
        Pistol = 0,
        Rifle = 1,
        Shotgun = 2,
        Health = 3,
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
            Debug.Log("Pickup collected!");
            onPickupCollected?.Invoke(pickupType);

            PickUpBy(other.gameObject); // Calls HandleVFX and cleans up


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
