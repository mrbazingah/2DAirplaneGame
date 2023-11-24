using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Tank : MonoBehaviour
{
    [Header("Rotation")]
    [SerializeField] float rotationSpeed;
    [SerializeField] float rotationModifier;
    [Header("Shooting")]
    [SerializeField] float shootingDelay;
    [SerializeField] float shootForce;
    [SerializeField] GameObject bulletPrefab;
    
    bool isShooting;
    float angle;

    PlayerMovement player;
    Rigidbody2D myRigidbody;
    
    void Awake()
    {
        player = FindObjectOfType<PlayerMovement>();
        myRigidbody = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        Rotate();
        Shoot();
    }

    void Rotate()
    {
        Vector2 playerDir = player.transform.position - this.transform.position;
        angle = (Mathf.Atan2(playerDir.y, playerDir.x) * Mathf.Rad2Deg);
        myRigidbody.rotation = Mathf.Lerp(myRigidbody.rotation, angle, rotationSpeed);
    }

    void Shoot()
    {
        if (!isShooting)
        {
            StartCoroutine(Shooting());
        }
    }

    IEnumerator Shooting()
    {
        isShooting = true;

        GameObject spawnedBullet = Instantiate(bulletPrefab, transform.position, Quaternion.Euler(0, 0, angle));

        yield return new WaitForSeconds(shootingDelay);

        isShooting = false;
    }
}
