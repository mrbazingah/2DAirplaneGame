using System.Collections;
using UnityEngine;

public class GenerateMap : MonoBehaviour
{
    [SerializeField] GameObject tilemap;
    [SerializeField] int yPos;

    bool gameStarted;

    GameManager gameManager;

    void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    void Update()
    {
        if (gameManager != null)
        {
            gameStarted = gameManager.GetGameStarted();
            if (!gameStarted) { return; }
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
