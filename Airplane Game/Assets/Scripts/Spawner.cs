using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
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
    [SerializeField] float spawnDelay;
    [SerializeField] float timeIncrements;
    [SerializeField] float spawnIncrease;

    bool isSpawningEnemy;
    bool gameStarted;

    GameManager gameManager;
    TimerManager timerManager;
    #endregion

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        timerManager = FindObjectOfType<TimerManager>();
    }

    void Update()
    {
        gameStarted = gameManager.ReturnGameStarted();
        if (!gameStarted) { return; }

        if (!isSpawningEnemy && spawnEnemy)
        {
            StartCoroutine(SpawnEnemy());
        }

        IncreaseSpawing();
    }

    void IncreaseSpawing()
    {
        float elapsedTime = timerManager.ReturnTime();

        if (elapsedTime >= timeIncrements)
        {
            timeIncrements += timeIncrements;
            spawnDelay -= spawnIncrease;
        }
    }

    IEnumerator SpawnEnemy()
    {
        isSpawningEnemy = true;

        Vector2 spawnPos = new Vector2(Random.Range(minSpawnPosX, maxSpawnPosX + 1), spawnPosY);
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

        yield return new WaitForSeconds(spawnDelay);

        isSpawningEnemy = false;
    }
}
