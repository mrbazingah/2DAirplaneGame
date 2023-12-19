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
    [SerializeField] AudioClip countdownSFX;
    [SerializeField] AudioClip explosionSFX;
    [SerializeField] AudioClip PlaneSFX;
    [SerializeField] AudioClip playerShootingSFX;
    [SerializeField] AudioClip enemyShootingSFX;
    [Space]
    [SerializeField] float countdownSFXDelay;

    float mainVolume;
    bool gameStarted;
    bool isPlayingCountdown;

    GameManager gameManager;
    AudioSource myAudioSource;

    void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
        myAudioSource = GetComponent<AudioSource>();

        mainVolume = PlayerPrefs.GetFloat("Volume");
        myAudioSource.volume = mainVolume;

        StartCoroutine(PlayCountdownSFX());
    }

    void Update()
    {
        gameStarted = gameManager.GetGameStarted();
        if (!gameStarted && !isPlayingCountdown)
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
    IEnumerator PlayCountdownSFX()
    {
        isPlayingCountdown = true;

        yield return new WaitForSeconds(countdownSFXDelay);

        myAudioSource.PlayOneShot(countdownSFX);

        yield return new WaitForSeconds(4.5f);

        isPlayingCountdown = false;
    }

    void PLayExplosionSFX()
    {
        myAudioSource.PlayOneShot(explosionSFX);
    }

    public void PlayPlayerShootingSFX()
    {
        myAudioSource.clip = playerShootingSFX;
        myAudioSource.Play();
    }

    public void StopAudioSource()
    {
        myAudioSource.Stop();
    }

    public void PlayEnemyShootingSFX()
    {

    }

    public void PlayPlaneSFX()
    {
        if (!myAudioSource.isPlaying)
        {
            myAudioSource.PlayOneShot(PlaneSFX);
        }
    }
    #endregion
}
