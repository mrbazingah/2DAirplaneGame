using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SeekingBullet : MonoBehaviour
{
    [SerializeField] float movementSpeed;
    [SerializeField] float rotationSpeed;
    [SerializeField] float rotationModifier;
    [Space]
    [SerializeField] float detonationDelay;

    bool gameStarted;

    PlayerMovement player;
    GameManager gameManager;
    VFXManager vFXManager;

    void Awake()
    {
        player = FindObjectOfType<PlayerMovement>();
        gameManager = FindObjectOfType<GameManager>();
        vFXManager = FindObjectOfType<VFXManager>();

        StartCoroutine(Detonate());
    }

    IEnumerator Detonate()
    {
        yield return new WaitForSeconds(detonationDelay);

        vFXManager.SpawnNonMovingExplosion(transform.position);
        Destroy(gameObject);
    }

    void FixedUpdate()
    {
        if (gameManager == null) { return; }   
        gameStarted = gameManager.GetGameStarted();
        if (!gameStarted) { return; }

        transform.position = Vector3.MoveTowards(transform.position, player.transform.position, movementSpeed);
        Rotate();
    }

    void Rotate()
    {
        if (player != null)
        {
            Vector3 vectorToTarget = player.transform.position - transform.position;
            float angle = Mathf.Atan2(vectorToTarget.y, vectorToTarget.x) * Mathf.Rad2Deg - rotationModifier;
            Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime * rotationSpeed);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            Destroy(gameObject);
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("EnemyBullet"))
        {
            Debug.Log("You're gay");
        }
    }
}
