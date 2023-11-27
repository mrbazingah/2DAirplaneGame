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

    public void SpawnExplosion(Vector2 spawnPos)
    {
        Instantiate(explosionPrefab, spawnPos, Quaternion.identity);
        sfx.PLayExplosionSFX();
    }

    public void SpawnNonMovingExplosion(Vector2 spawnPos)
    {
        Instantiate(nonMovingExplosionPrefab, spawnPos, Quaternion.identity);
        sfx.PLayExplosionSFX();
    }

    public void SpawnBigExplosion(Vector2 spawnPos)
    {
        Instantiate(bigExplosionPrefab, spawnPos, Quaternion.identity);
        sfx.PLayExplosionSFX();
    }
}
