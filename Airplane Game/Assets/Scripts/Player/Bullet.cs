using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] float bulletSpeed = 20f;

    bool gameStarted;

    Rigidbody2D myRigidbody;
    GameManager gameManager;

    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        gameManager = FindObjectOfType<GameManager>();
    }

    void Update()
    {
        gameStarted = gameManager.GetGameStarted();
        if (!gameStarted)
        {
            myRigidbody.velocity = Vector3.zero;
            return;
        }

        myRigidbody.velocity = new Vector2(0, bulletSpeed);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("ResetBulletCollider"))
        {
            Destroy(gameObject);
        }
    }
}
