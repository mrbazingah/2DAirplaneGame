using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MoveDown : MonoBehaviour
{
    [SerializeField] float speed;

    bool gameStarted = true;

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
        else if (gameManager == null)
        {
            gameStarted = true;
        }

        myRigidbody.velocity = new Vector2(myRigidbody.velocity.x, -speed);
    }
}
