using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField] float bulletSpeed = 20f;

    Rigidbody2D myRigidbody;
    GameManager gameSession;

    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        gameSession = FindObjectOfType<GameManager>();
    }

    void Update()
    {
        myRigidbody.velocity = new Vector2(0, -bulletSpeed);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("ResetCollider"))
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
