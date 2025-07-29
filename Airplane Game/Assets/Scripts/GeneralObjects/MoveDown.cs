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
                Debug.Log("Game not started, stopping movement.");
                return;
            }
        }

        myRigidbody.velocity = new Vector2(myRigidbody.velocity.x, -speed);
    }
}
