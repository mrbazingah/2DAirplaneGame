using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MoveDown : MonoBehaviour
{
    [SerializeField] float speed;

    bool gameStarted;

    Rigidbody2D myRigidbody;
    GameManager gameManager;

    void Awake()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        gameManager = FindObjectOfType<GameManager>();
    }

    void FixedUpdate()
    {
        if (SceneManager.GetActiveScene().name == "Game")
        {
            gameStarted = gameManager.ReturnGameStarted();
            if (!gameStarted) { return; }
        }

        myRigidbody.velocity = new Vector2(myRigidbody.velocity.x, -speed);
    }
}
