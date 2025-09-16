using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UISounds : MonoBehaviour
{
    private AudioSource audioSource;

    [SerializeField] private AudioClip buttonHover;
    [SerializeField] private AudioClip buttonPressed;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayButtonHover()
    {
        audioSource.PlayOneShot(buttonHover);
    }

    public void PlayButtonPress()
    {
        audioSource.PlayOneShot(buttonPressed);
    }
}
