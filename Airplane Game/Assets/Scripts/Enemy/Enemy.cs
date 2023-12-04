using JetBrains.Annotations;
using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    #region Variables
    [Header("Shooting")]
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform enemyShootTransform;
    [SerializeField] float shootDelay;
    [Header("Droping")]
    [SerializeField] GameObject[] upgradeArray;
    [SerializeField] int dropChance;

    bool gameStarted;
    bool hasDropped;
    float shootDelayAtStart;
    Quaternion rot;

    GameManager gameManager;
    EffectSpawner effectSpawner;
    #endregion

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        effectSpawner = FindObjectOfType<EffectSpawner>();

        shootDelayAtStart = shootDelay;

        rot = Quaternion.Euler(0, 0, -180);
        transform.rotation = rot;
    }

    void FixedUpdate()
    {
        gameStarted = gameManager.GetGameStarted();
        if (!gameStarted) 
        {
            return; 
        }

        Shooting();
    }

    //Would use IEnumerators but they still run even if game is paused
    void Shooting()
    {
        if (shootDelay <= 0)
        {
            Instantiate(bulletPrefab, enemyShootTransform.position, Quaternion.identity);
            shootDelay = shootDelayAtStart;
        }
        else if (shootDelay > 0)
        {
            shootDelay -= Time.deltaTime;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            effectSpawner.SpawnExplosion(transform.position);
            RandomDrop();
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
        if (other.CompareTag("ResetColliderBottom"))
        {
            Destroy(gameObject);
        }
    }

    void RandomDrop()
    {
        dropChance = Random.Range(1, dropChance + 1);

        if (dropChance == 1 && !hasDropped)
        {
            //Gets current Gamemode and removes medkits if it is hardcore
            int gamemode = PlayerPrefs.GetInt("Gamemode");
            if (gamemode == 2)
            {
                Instantiate(upgradeArray[Random.Range(0, upgradeArray.Length - 1)], transform.position, Quaternion.identity);
            }
            else
            {
                Instantiate(upgradeArray[Random.Range(0, upgradeArray.Length)], transform.position, Quaternion.identity);
            }

            hasDropped = true;
        }
    }
}
