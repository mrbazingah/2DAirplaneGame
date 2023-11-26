using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectSpawner : MonoBehaviour
{
    [SerializeField] GameObject explosionPrefab;
    [SerializeField] GameObject nonMovingExplosionPrefab;
    [SerializeField] GameObject bigExplosionPrefab;

    SFXPlayer sfx;

    void Awake()
    {
        sfx = FindObjectOfType<SFXPlayer>();
    }

    public void SpawnExplosion(Vector2 spawnPos, AudioSource myAudioSource)
    {
        Instantiate(explosionPrefab, spawnPos, Quaternion.identity);
        sfx.PLayExplosionSFX(myAudioSource);
    }

    public void SpawnNonMovingExplosion(Vector2 spawnPos, AudioSource myAudioSource)
    {
        Instantiate(nonMovingExplosionPrefab, spawnPos, Quaternion.identity);
        sfx.PLayExplosionSFX(myAudioSource);
    }

    public void SpawnBigExplosion(Vector2 spawnPos, AudioSource myAudioSource)
    {
        Instantiate(bigExplosionPrefab, spawnPos, Quaternion.identity);
        sfx.PLayExplosionSFX(myAudioSource);
    }
}
