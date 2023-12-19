using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [Header("Shooting")]
    [SerializeField] float shootDelay;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform playerShootTransform;
    [Header("Power Up")]
    [SerializeField] Transform powerUpShootTransform1;
    [SerializeField] Transform powerUpShootTransform2;

    bool isShooting;
    bool hasPowerUp;
    bool gameStarted;
    bool isPlayingShootingSFX;

    GameManager gameManager;
    PlayerUpgrades playerUpgrades;
    EffectSpawner effectSpawner;
    void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
        playerUpgrades = FindObjectOfType<PlayerUpgrades>();
        effectSpawner = FindObjectOfType<EffectSpawner>();
    }

    void Update()
    {
        gameStarted = gameManager.GetGameStarted();
        if (!gameStarted) { return; }

        hasPowerUp = playerUpgrades.GetPowerUp();
        Shooting();
    }

    void Shooting()
    {
        if (Input.GetKey(KeyCode.Space) && !isShooting)
        {
            StartCoroutine(Shoot());
            
            if (!isPlayingShootingSFX)
            {
                effectSpawner.PlayPlayerShootingSFX();
                isPlayingShootingSFX = true;
            }
        }
        else if (!Input.GetKey(KeyCode.Space))
        {
            isPlayingShootingSFX = false;
            effectSpawner.StopAudioSource();
        }
    }

    IEnumerator Shoot()
    {
        isShooting = true;

        if (!hasPowerUp)
        {
            Instantiate(bulletPrefab, playerShootTransform.position, transform.rotation);
        }
        else if (hasPowerUp)
        {
            Instantiate(bulletPrefab, powerUpShootTransform1.position, transform.rotation);
            Instantiate(bulletPrefab, powerUpShootTransform2.position, transform.rotation);
        }

        yield return new WaitForSeconds(shootDelay);

        isShooting = false;
    }

    public bool GetIsPlayingShootingSFX()
    {
        return isPlayingShootingSFX;
    }
}
