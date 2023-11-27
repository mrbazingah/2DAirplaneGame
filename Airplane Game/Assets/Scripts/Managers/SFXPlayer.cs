using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SFXPlayer : MonoBehaviour
{
    [SerializeField] AudioClip PlaneSFX;
    [SerializeField] AudioClip explosionSFX;

    float mainVolume;
    bool gameStarted;

    GameManager gameManager;
    AudioSource myAudioSource;

    void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
        myAudioSource = GetComponent<AudioSource>();

        mainVolume = PlayerPrefs.GetFloat("Volume");
    }

    void Update()
    {
        gameStarted = gameManager.GetGameStarted();
        if (!gameStarted)
        {
            myAudioSource.Stop();
        }
    }

    public void PlayPlaneSFX()
    {
        if (!myAudioSource.isPlaying)
        {
            myAudioSource.PlayOneShot(PlaneSFX, mainVolume);
        }
    }

    public void PLayExplosionSFX()
    {
        myAudioSource.PlayOneShot(explosionSFX, mainVolume);
    }
}
