using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectSpawner : MonoBehaviour
{
    [Header("VFX")]
    [SerializeField] GameObject explosionPrefab;
    [SerializeField] GameObject nonMovingExplosionPrefab;
    [SerializeField] GameObject bigExplosionPrefab;
    [Header("SFX")]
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

    #region VFX
    public void SpawnExplosion(Vector2 spawnPos)
    {
        Instantiate(explosionPrefab, spawnPos, Quaternion.identity);
        PLayExplosionSFX();
    }

    public void SpawnNonMovingExplosion(Vector2 spawnPos)
    {
        Instantiate(nonMovingExplosionPrefab, spawnPos, Quaternion.identity);
        PLayExplosionSFX();
    }

    public void SpawnBigExplosion(Vector2 spawnPos)
    {
        Instantiate(bigExplosionPrefab, spawnPos, Quaternion.identity);
        PLayExplosionSFX();
    }
    #endregion

    #region SFX
    void PLayExplosionSFX()
    {
        myAudioSource.PlayOneShot(explosionSFX, mainVolume);
    }

    public void PlayPlaneSFX()
    {
        if (!myAudioSource.isPlaying)
        {
            myAudioSource.PlayOneShot(PlaneSFX, mainVolume);
        }
    }
    #endregion
}
