using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    #region Variables
    [Header("Enemy")]
    [SerializeField] GameObject enemyPrefab;
    [Space]
    [SerializeField] GameObject tankPrefab;
    [Header("Position")]
    [SerializeField] float maxSpawnPosX;
    [SerializeField] float minSpawnPosX;
    [SerializeField] float spawnPosY;
    [Header("Spawn")]
    [SerializeField] float enemyShipSpawnDelay;
    [SerializeField] float enemyShipSpawnIncrease;
    [SerializeField] bool spawnEnemyShip;
    [Space]
    [SerializeField] float enemyTankSpawnDelay;
    [SerializeField] float enemyTankSpawnIncrease;
    [SerializeField] bool spawnEnemyTank;
    [Space]
    [SerializeField] float timeIncreasement;

    bool isSpawningEnemyShip;
    bool isSpawningEnemyTank;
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
    }

    void Update()
    {
        gameStarted = gameManager.GetGameStarted();
        if (!gameStarted) { return; }

        if (!isSpawningEnemyShip && spawnEnemyShip)
        {
            StartCoroutine(SpawnShip());
        }
        if (!isSpawningEnemyTank && spawnEnemyTank)
        {
            StartCoroutine(SpawnTank());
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
            enemyShipSpawnDelay -= enemyShipSpawnIncrease;
            enemyTankSpawnDelay -= enemyTankSpawnIncrease;
        }
    }

    IEnumerator SpawnShip()
    {
        isSpawningEnemyShip = true;

        Vector2 spawnPos = new Vector2(Random.Range(minSpawnPosX, maxSpawnPosX), spawnPosY);
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

        yield return new WaitForSeconds(enemyShipSpawnDelay);

        isSpawningEnemyShip = false;
    }

    IEnumerator SpawnTank()
    {
        isSpawningEnemyTank = true;

        Vector2 spawnPos = new Vector2(Random.Range(minSpawnPosX, maxSpawnPosX), spawnPosY);
        Instantiate(tankPrefab, spawnPos, Quaternion.identity);

        yield return new WaitForSeconds(enemyTankSpawnDelay);

        isSpawningEnemyTank = false;
    }

    void DestroyEnemies()
    {
        int gamemode = PlayerPrefs.GetInt("Gamemode");

        if (elapsedTime >= 300 && gamemode == 1)
        {
            spawnEnemyShip = false;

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

            GameObject[] enemyTanks = GameObject.FindGameObjectsWithTag("Tank");
            for (int i = 0;i < enemyTanks.Length; i++)
            {
                effectSpawner.SpawnExplosion(enemies[i].transform.position);
                Destroy(enemyTanks[i]);
            }
        }
    }
}
