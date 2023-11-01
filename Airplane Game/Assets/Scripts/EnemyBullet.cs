using UnityEngine;

public class EnemyBullet : MonoBehaviour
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
        gameStarted = gameManager.ReturnGameStarted();
        if (!gameStarted)
        {
            myRigidbody.velocity = Vector3.zero;
            return;
        }

        myRigidbody.velocity = new Vector2(0, -bulletSpeed);

        Quaternion rot = Quaternion.Euler(0, 0, -180);
        transform.rotation = rot;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("ResetColliderBottom"))
        {
            Destroy(gameObject);
        }
        if (other.CompareTag("Bullet"))
        {
            Destroy(gameObject);
            Destroy(other.gameObject);
        }
    }
}
