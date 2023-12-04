using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    #region Variables
    [Header("Enemy")]
    [SerializeField] GameObject enemyPrefab;
    [Header("Position")]
    [SerializeField] float maxSpawnPosX;
    [SerializeField] float minSpawnPosX;
    [SerializeField] float spawnPosY;
    [Header("Spawn")]
    [SerializeField] float spawnDelay;
    [SerializeField] float enemySpawnIncrease;
    [SerializeField] bool spawnEnemy;
    [SerializeField] float timeIncreasement;

    float resetSpawnDelay;
    bool gameStarted;
    float elapsedTime;

    GameManager gameManager;
    TimerManager timerManager;
    EffectSpawner effectSpawner;
    AudioSource myAudioSource;
    #endregion

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        timerManager = FindObjectOfType<TimerManager>();
        effectSpawner = FindObjectOfType<EffectSpawner>();
        myAudioSource = GetComponent<AudioSource>();

        resetSpawnDelay = spawnDelay;
        spawnDelay = 0f;
    }

    void Update()
    {
        gameStarted = gameManager.GetGameStarted();
        if (!gameStarted) { return; }

        if (spawnEnemy)
        {
            SpawnShip();
        }

        IncreaseSpawing();
        DestroyEnemies();
    }

    void IncreaseSpawing()
    {
        elapsedTime = timerManager.GetElapsedTime();

        if (elapsedTime >= timeIncreasement)
        {
            timeIncreasement += timeIncreasement;
            resetSpawnDelay -= enemySpawnIncrease;
        }
    }

    void SpawnShip()
    {
        if (spawnDelay <= 0)
        {
            Vector2 spawnPos = new Vector2(Random.Range(minSpawnPosX, maxSpawnPosX), spawnPosY);
            Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
            spawnDelay = resetSpawnDelay;
        }
        else if (spawnDelay > 0)
        {
            spawnDelay -= Time.deltaTime;
        }
    }

    void DestroyEnemies()
    {
        int gamemode = PlayerPrefs.GetInt("Gamemode");

        if (elapsedTime >= 300 && gamemode == 1)
        {
            spawnEnemy = false;

            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
            for (int i = 0; i < enemies.Length; i++)
            {
                effectSpawner.SpawnExplosion(enemies[i].transform.position);
                Destroy(enemies[i]);
            }

            GameObject[] enemyBullets = GameObject.FindGameObjectsWithTag("EnemyBullet");
            for (int i = 0; i < enemyBullets.Length; i++)
            {
                Destroy(enemyBullets[i]);
            }
        }
    }
}
