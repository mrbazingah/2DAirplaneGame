using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VFXManager : MonoBehaviour
{
    #region Variables
    [SerializeField] GameObject explosionPrefab;
    [SerializeField] GameObject nonMovingExplosionPrefab;
    [SerializeField] GameObject bigExplosionPrefab;

    AudioManager audioManager;
    #endregion

    void Awake()
    {
        audioManager = FindObjectOfType<AudioManager>();
    }

    public void SpawnExplosion(Vector2 spawnPos)
    {
        Instantiate(explosionPrefab, spawnPos, Quaternion.identity);
        audioManager?.PLayExplosionSFX();
    }

    public void SpawnNonMovingExplosion(Vector2 spawnPos)
    {
        Instantiate(nonMovingExplosionPrefab, spawnPos, Quaternion.identity);
        audioManager?.PLayExplosionSFX();
    }

    public void SpawnBigExplosion(Vector2 spawnPos)
    {
        Instantiate(bigExplosionPrefab, spawnPos, Quaternion.identity);
        audioManager?.PLayExplosionSFX();
    }
}
