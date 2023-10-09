using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    #region Variables
    [Header("Movement")]
    [SerializeField] float enemySpeed;
    [Header("Shooting")]
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform enemyShootTransform;
    [SerializeField] float shootDelay = 2;
    [SerializeField] GameObject explosionPrefab;
    [Header("Droping")]
    [SerializeField] GameObject medkitPrefab;
    [SerializeField] GameObject shieldPrefab;
    [SerializeField] GameObject powerUpPrefab;
    [SerializeField] int dropChance;

    bool gameStarted;
    bool isShooting;
    Quaternion rot;

    Rigidbody2D myRigidbody;
    GameManager gameManager;
    #endregion

    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        gameManager = FindObjectOfType<GameManager>();

        rot = Quaternion.Euler(0, 0, -180);
        transform.rotation = rot;
    }

    void FixedUpdate()
    {
        gameStarted = gameManager.ReturnGameStarted();
        if (!gameStarted ) { return; }

        myRigidbody.velocity = new Vector2(myRigidbody.velocity.x, -enemySpeed);

        if (!isShooting)
        {
            StartCoroutine(Shooting());
        }
    }
    

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            Instantiate(explosionPrefab, transform.position, rot);
            RandomDrop();
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
        if (other.CompareTag("ResetColliderBottom"))
        {
            Destroy(gameObject);
        }
    }

    void RandomDrop()
    {
        dropChance = Random.Range(1, dropChance + 1);

        if (dropChance == 1)
        {
            int which = Random.Range(1, 4);

            if (which == 1)
            {
                Instantiate(medkitPrefab, transform.position, Quaternion.identity);
            }
            else if (which == 2)
            {
                Instantiate(shieldPrefab, transform.position, Quaternion.identity);
            }
            else if (which == 3)
            {
                Instantiate(powerUpPrefab, transform.position, Quaternion.identity);
            }
        }
    }

    IEnumerator Shooting()
    {
        isShooting = true;

        Instantiate(bulletPrefab, enemyShootTransform.position, Quaternion.identity);

        yield return new WaitForSeconds(shootDelay);

        isShooting = false;
    }
}
