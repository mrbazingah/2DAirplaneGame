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

    float resetSpawnDelay;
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

        resetSpawnDelay = spawnDelay;
        spawnDelay = 0;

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

            spawnIncrease = resetSpawnDelay;
            spawnIncrease *= spawnIncreaseProcent;
            resetSpawnDelay -= spawnIncrease;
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
