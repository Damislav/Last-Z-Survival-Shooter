using System;
using UnityEngine;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    [SerializeField] AudioSource audioSource;

    [SerializeField] private AudioClip playerShoot;
    [SerializeField] private AudioClip enemyShoot;


    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void ShotFired(AudioClip gunSound)
    {
        audioSource.PlayOneShot(gunSound);
    }
}
