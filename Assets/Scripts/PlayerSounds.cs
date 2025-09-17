using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSounds : MonoBehaviour
{
    private AudioSource audioSource;
    [SerializeField] private AudioClip depositingSfx;

    [SerializeField] private AudioClip getHitSfx;


    // Start is called before the first frame update
    void Start()
    {
       audioSource = GetComponent<AudioSource>(); 
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayDepositSfx()
    {
        audioSource.PlayOneShot(depositingSfx);
        
    }

    public void StopDepositSfx()
    {
        audioSource.Stop();
    }

    public void PlayGetHitSfx()
    {
        RandomizePitch();
        audioSource.PlayOneShot(getHitSfx);
        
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
