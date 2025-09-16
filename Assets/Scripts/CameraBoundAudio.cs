using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraBoundAudio : MonoBehaviour
{
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnBecameVisible()
    {
        audioSource.mute = false;

    }

    private void OnBecameInvisible()
    {
        audioSource.mute = true;
    }
}
