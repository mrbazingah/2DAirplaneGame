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
    [SerializeField] GameObject explosioPrefab;

    bool isSpawningEnemy;
    bool gameStarted;
    float elapsedTime;
    GameObject spawned;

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

        if (elapsedTime >= 300)
        {
            spawnEnemy = false;

            if (spawned != null)
            {
                Instantiate(explosioPrefab, spawned.transform.position, Quaternion.identity);
                Destroy(spawned);

            }
        }

        IncreaseSpawing();
    }

    void IncreaseSpawing()
    {
        elapsedTime = timerManager.ReturnTime();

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
        spawned = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

        yield return new WaitForSeconds(spawnDelay);

        isSpawningEnemy = false;
    }
}
