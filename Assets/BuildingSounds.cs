using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingSounds : MonoBehaviour
{
    private AudioSource audioSource;

    [SerializeField] private AudioClip getHitSfx;
    [SerializeField] private AudioClip repairSfx;
    [SerializeField] private AudioClip buildSfx;


    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void PlayGetHitSfx()
    {
        RandomizePitch();
        audioSource.PlayOneShot(getHitSfx);

    }

    public void PlayRepairSfx()
    {
        RandomizePitch();
        audioSource.PlayOneShot(getHitSfx);

    }

    public void PlayBuildSfx()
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
