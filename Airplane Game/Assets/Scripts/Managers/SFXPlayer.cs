using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SFXPlayer : MonoBehaviour
{
    [SerializeField] AudioClip PlaneSFX;
    [SerializeField] AudioClip explosionSFX;

    float mainVolume;

    void Awake()
    {
        mainVolume = PlayerPrefs.GetFloat("Volume");
    }

    public void PlayPlaneSFX(AudioSource myAudioSource)
    {
        if (!myAudioSource.isPlaying)
        {
            myAudioSource.PlayOneShot(PlaneSFX, mainVolume);
        }
    }

    public void PLayExplosionSFX(AudioSource myAudioSource)
    {
        myAudioSource.PlayOneShot(explosionSFX, mainVolume);
    }
}
