using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] float enemySpeed;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform enemyShootTransform;
    [SerializeField] float shootDelay = 2;

    Rigidbody2D myRigidbody;
    GameManager gameSession;

    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        gameSession = FindObjectOfType<GameManager>();
    }

    void Update()
    {
        shootDelay -= Time.deltaTime;
    }

    void FixedUpdate()
    {
        myRigidbody.velocity = new Vector2(myRigidbody.velocity.x, -enemySpeed);
        Shoot();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            Destroy(gameObject);
            Destroy(other.gameObject);
            gameSession.AddToScore();
        }
        if (other.CompareTag("ResetCollider"))
        {
            Destroy(gameObject);
        }
    }

    void Shoot()
    {
        if (shootDelay < 0)
        {
            Instantiate(bulletPrefab, enemyShootTransform.position, transform.rotation);
            shootDelay = 3;
        }
    }
}
