using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PerkSounds : MonoBehaviour
{
    private AudioSource audioSource;

    [SerializeField] private AudioClip showPerks;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayShowPerks()
    {
        audioSource.PlayOneShot(showPerks);
    }

    
}
