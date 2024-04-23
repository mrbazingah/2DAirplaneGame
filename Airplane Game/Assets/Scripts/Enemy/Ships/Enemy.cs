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
    AudioManager audioManager;
    VFXManager vFXManager;
    EnemySpawner spawner;
    #endregion

    void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
        vFXManager = FindObjectOfType<VFXManager>();
        audioManager = FindObjectOfType<AudioManager>();
        spawner = FindObjectOfType<EnemySpawner>();
    }

    void Start()
    {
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
            audioManager?.PlayEnemyShootingSFX();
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
            vFXManager?.SpawnExplosion(transform.position);
            HandleRandomDrop();
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
        else if (other.CompareTag("ResetEnemyCollider"))
        {
            Destroy(gameObject);
        }
    }

    void HandleRandomDrop()
    {
        int overAllDropChance = spawner.GetDropChance();
        if (overAllDropChance == dropChance)
        {
            Droping();
        }
        else
        {
            dropChance = Random.Range(1, dropChance + 1);

            if (dropChance == 1 && !hasDropped)
            {
                Droping();
            }
            else
            {
                spawner.AddDropChance();
            }
        }
    }

    void Droping()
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

        spawner.ResetDropChance();
        hasDropped = true;
    }
}
