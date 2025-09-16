using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DroneSounds : MonoBehaviour
{
    private AudioSource audioSource;

    [SerializeField] private AudioClip attackSfx;


    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayAttackSfx()
    {
        RandomizePitch();
        audioSource.PlayOneShot(attackSfx);
    }

    private void RandomizePitch()
    {
        audioSource.pitch = Random.Range(0.9f, 2f);
    }

    private void ResetPitch()
    {
        audioSource.pitch = 1;
    }
}
