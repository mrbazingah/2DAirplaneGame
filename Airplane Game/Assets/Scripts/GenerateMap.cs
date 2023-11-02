using System.Collections;
using UnityEngine;

public class GenerateMap : MonoBehaviour
{
    [SerializeField] GameObject tilemap;
    [SerializeField] int yPos;
    [SerializeField] float despawnDelay;

    bool gameStarted;

    GameManager gameManager;

    void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();

        despawnDelay = 32;
    }

    void Update()
    {
        if (gameManager != null)
        {
            gameStarted = gameManager.ReturnGameStarted();
            if (!gameStarted) { return; }
        }

        if (despawnDelay > 0)
        {
            despawnDelay -= Time.deltaTime;
        }
        else if (despawnDelay <= 0)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Vector2 spawnPos = new Vector2(transform.position.x, transform.position.y + yPos);
            Instantiate(tilemap, spawnPos, Quaternion.identity);
        }
    }
}
