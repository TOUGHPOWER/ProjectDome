using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickableSounds : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;

    [SerializeField] private AudioClip pickUpSfx;


    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void PlayPickUpSfx()
    {
        RandomizePitch();
        audioSource.PlayOneShot(pickUpSfx);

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
