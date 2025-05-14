using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    #region Variables
    [Header("Enemy")]
    [SerializeField] GameObject enemyPrefab;
    [Space]
    [SerializeField] GameObject secondEnemyPrefab;
    [Header("Position")]
    [SerializeField] float xSpawnPos;
    [SerializeField] float spawnPosY;
    [Header("Spawn")]
    [SerializeField] float spawnDelay;
    [SerializeField] float spawnIncrease;
    [Space]
    [SerializeField] float secondSpawnDelay;
    [SerializeField] float secondSpawnIncrease;
    [SerializeField] float minToSpawn;
    [Space]
    [SerializeField] bool spawnEnemy;
    [SerializeField] bool spawnSecondEnemy;
    [Space]
    [SerializeField] float timeIncreaments;

    float currentSpawnDelay;
    float secondCurrentSpawnDelay;
    float timeCheck;

    bool spawningSecond;

    bool gameStarted;
    float elapsedTime;

    int dropChance;

    GameManager gameManager;
    TimerManager timerManager;
    VFXManager effectSpawner;
    #endregion

    void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
        timerManager = FindObjectOfType<TimerManager>();
        effectSpawner = FindObjectOfType<VFXManager>();
    }

    void Start()
    {
        spawnIncrease /= 100;
        secondSpawnIncrease /= 100;

        timeCheck = timeIncreaments;
    }

    void Update()
    {
        gameStarted = gameManager.GetGameStarted();
        if (!gameStarted) { return; }

        SpawnShip();
        SpawnSecondShip();
        IncreaseSpawing();
        DestroyEnemies();
    }

    #region Spawn
    void IncreaseSpawing()
    {
        if (timerManager != null)
        {
            elapsedTime = timerManager.GetElapsedTime();

            if (elapsedTime == 4 * 60)
            {
                spawnSecondEnemy = true;
            }
        }

        if (elapsedTime >= timeCheck)
        {
            float timeIncrease = timeIncreaments;
            timeIncrease *= spawnIncrease;
            timeIncreaments += timeIncrease;

            timeCheck += timeIncreaments;

            if (spawnEnemy)
            {
                float spawn = spawnDelay;
                spawn *= spawnIncrease;
                spawnDelay -= spawn;
            }

            if (spawnSecondEnemy)
            {
                float secondSpawn = secondSpawnDelay;
                secondSpawn *= secondSpawnIncrease;
                secondSpawnDelay -= secondSpawn;
            }
        }

        if (!spawningSecond && elapsedTime > minToSpawn * 60f)
        {
            secondSpawnDelay *= 1.7f;
            spawnDelay *= 1.7f;
            timeIncreaments = 30;
            spawningSecond = true;
        }
    }

    void SpawnShip()
    {
        if (currentSpawnDelay <= 0 && spawnEnemy)
        {
            Vector2 spawnPos = new Vector2(Random.Range(-xSpawnPos, xSpawnPos), spawnPosY);
            GameObject spawned = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
            spawned.transform.SetParent(GameObject.Find("Enemies").transform);

            currentSpawnDelay = spawnDelay;
        }
        else if (currentSpawnDelay > 0)
        {
            currentSpawnDelay -= Time.deltaTime;
        }
    }

    void SpawnSecondShip()
    {
        if (elapsedTime < minToSpawn * 60f) { return; }

        if (secondCurrentSpawnDelay <= 0 && spawnSecondEnemy)
        {
            Vector2 secondSpawnPos = new Vector2(0, Random.Range(1, 3) + spawnPosY);
            GameObject spawned = Instantiate(secondEnemyPrefab, secondSpawnPos, Quaternion.identity);
            spawned.transform.SetParent(GameObject.Find("Enemies").transform);

            secondCurrentSpawnDelay = secondSpawnDelay;
        }
        else if (secondCurrentSpawnDelay > 0)
        {
            secondCurrentSpawnDelay -= Time.deltaTime;
        }
    }
    #endregion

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

    public void AddDropChance()
    {
        dropChance++;
    }

    public void ResetDropChance()
    {
        dropChance = 0;
    }

    public int GetDropChance()
    {
        return dropChance;
    }
}
