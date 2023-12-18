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
    [SerializeField] float spawnIncreaseProcent;
    [SerializeField] bool spawnEnemy;
    [Space]
    [SerializeField] float timeIncreaments;
    [SerializeField] float increaseInTimeIncreaments;
    [SerializeField] float minutesIncreasingTimeIncreament;

    float currentSpawnDelay;
    float spawnIncrease;
    float timeCheck;
    bool gameStarted;
    float elapsedTime;

    GameManager gameManager;
    TimerManager timerManager;
    EffectSpawner effectSpawner;
    #endregion

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        timerManager = FindObjectOfType<TimerManager>();
        effectSpawner = FindObjectOfType<EffectSpawner>();

        spawnIncreaseProcent /= 100;

        timeCheck = timeIncreaments;
        minutesIncreasingTimeIncreament *= 60;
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
        if (timerManager != null)
        {
            elapsedTime = timerManager.GetElapsedTime();
        }

        if (elapsedTime >= timeCheck)
        {
            if (elapsedTime >= minutesIncreasingTimeIncreament)
            {
                timeIncreaments = increaseInTimeIncreaments;
            }

            timeCheck += timeIncreaments;

            spawnIncrease = spawnDelay;
            spawnIncrease *= spawnIncreaseProcent;
            spawnDelay -= spawnIncrease;
        }
    }

    void SpawnShip()
    {
        if (currentSpawnDelay <= 0)
        {
            Vector2 spawnPos = new Vector2(Random.Range(minSpawnPosX, maxSpawnPosX), spawnPosY);
            Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
            currentSpawnDelay = spawnDelay;
        }
        else if (currentSpawnDelay > 0)
        {
            currentSpawnDelay -= Time.deltaTime;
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
