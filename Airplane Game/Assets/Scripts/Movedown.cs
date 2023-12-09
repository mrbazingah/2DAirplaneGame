using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MoveDown : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] bool gameStarted = true;

    Rigidbody2D myRigidbody;
    GameManager gameManager;

    void Awake()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        gameManager = FindObjectOfType<GameManager>();
    }

    void FixedUpdate()
    {
        if (gameManager != null && SceneManager.GetActiveScene().name != "GameOver")
        {
            gameStarted = gameManager.GetGameStarted();
            if (!gameStarted)
            {
                myRigidbody.velocity = Vector3.zero;
                return;
            }
        }

        myRigidbody.velocity = new Vector2(myRigidbody.velocity.x, -speed);
    }
}
