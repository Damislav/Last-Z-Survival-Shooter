using UnityEngine;

public class AmmoGenerator : MonoBehaviour
{

    public void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            AmmoManager.AmmoManagerSingleton.SpawnAmmo(transform.position, transform.rotation);
        }
    }
}

