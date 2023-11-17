using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    #region Variables
    [Header("Enemy")]
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] bool spawnEnemy;
    [Header("Position")]
    [SerializeField] float maxSpawnPosX;
    [SerializeField] float minSpawnPosX;
    [SerializeField] float spawnPosY;
    [Header("Spawn")]
    [SerializeField] float[] spawnDelays;
    [SerializeField] float[] spawnIncreases;
    [SerializeField] float timeIncrement;

    [SerializeField] float spawnDelay;
    [SerializeField] float spawnIncrease;
    float timeIncrementAtStart;

    bool isSpawningEnemy;
    bool gameStarted;
    float elapsedTime;
    int difficulty;

    GameManager gameManager;
    TimerManager timerManager;
    EffectSpawner effectSpawner;
    #endregion

    void Start()
    {
        ManageDifficulty();

        timeIncrementAtStart = timeIncrement;

        gameManager = FindObjectOfType<GameManager>();
        timerManager = FindObjectOfType<TimerManager>();
        effectSpawner = FindObjectOfType<EffectSpawner>();
    }

    void ManageDifficulty()
    {
        difficulty = PlayerPrefs.GetInt("Difficulty");

        Debug.Log(difficulty.ToString());

        spawnDelay = spawnDelays[difficulty];
        spawnIncrease = spawnIncreases[difficulty];
    }

    void Update()
    {
        gameStarted = gameManager.GetGameStarted();
        if (!gameStarted) { return; }

        if (!isSpawningEnemy && spawnEnemy)
        {
            StartCoroutine(SpawnEnemy());
        }

        IncreaseSpawing();
        DestroyEnemies();
    }

    void IncreaseSpawing()
    {
        elapsedTime = timerManager.GetElapsedTime();

        if (elapsedTime >= timeIncrement)
        {
            timeIncrement += timeIncrement;
            spawnDelay -= spawnIncrease;
        }
    }

    IEnumerator SpawnEnemy()
    {
        isSpawningEnemy = true;

        Vector2 spawnPos = new Vector2(Random.Range(minSpawnPosX, maxSpawnPosX), spawnPosY);
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

        yield return new WaitForSeconds(spawnDelay);

        isSpawningEnemy = false;
    }

    void DestroyEnemies()
    {
        if (elapsedTime >= 300)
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
