using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] float xSpawnPos;
    [SerializeField] float ySpawnPos;
    [SerializeField] float spawnDelay;

    bool isSpawningEnemy;

    void Update()
    {
        if (!isSpawningEnemy)
        {
            StartCoroutine(SpawnEnemy());
        }
    }

    IEnumerator SpawnEnemy()
    {
        isSpawningEnemy = true;

        Vector2 spawnPos = new Vector2(Random.Range(xSpawnPos, -xSpawnPos), ySpawnPos);
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

        yield return new WaitForSeconds(spawnDelay);

        isSpawningEnemy = false;
    }
}
