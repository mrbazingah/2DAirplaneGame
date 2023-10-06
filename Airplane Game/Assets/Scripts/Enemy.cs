using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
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
    [SerializeField] int dropChance;

    bool gameStarted;
    bool isShooting;

    Rigidbody2D myRigidbody;
    GameManager gameManager;

    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        gameManager = FindObjectOfType<GameManager>();

        Quaternion rot = Quaternion.Euler(0, 0, -180);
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
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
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
        dropChance = Random.Range(1, 7);

        if (dropChance == 1)
        {
            int which = Random.Range(1, 3);

            if (which == 1)
            {
                Instantiate(medkitPrefab, transform.position, Quaternion.identity);
            }
            else if (which <= 2 && which != 1)
            {
                Instantiate(shieldPrefab, transform.position, Quaternion.identity);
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
