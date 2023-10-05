using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] float moveSpeed = 1f;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform playerShootTransform;
    [SerializeField] float xMinMax;
    [SerializeField] float yMinMax;

    Vector2 moveInput;
    bool isDead = false;

    Rigidbody2D myRigidbody;
    GameManager gameSession;

    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        gameSession = FindObjectOfType<GameManager>();
    }

    void FixedUpdate()
    {
        if (isDead) { return; }

        myRigidbody.velocity = new Vector2(0, 10);
        //myRigidbody.MovePosition(myRigidbody.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }

    void OnMove(InputValue value)
    {
        if (isDead) { return; }

        moveInput = value.Get<Vector2>();
    }

    void OnFire(InputValue value)
    {
        if (isDead) { return; }

        Instantiate(bulletPrefab, playerShootTransform.position, transform.rotation);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("EnemyBullet") || other.CompareTag("Enemy"))
        {
            gameSession.LoseLife();
            Destroy(other.gameObject);
        }
    }
}
