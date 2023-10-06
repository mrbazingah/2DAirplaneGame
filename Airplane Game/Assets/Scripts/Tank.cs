using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tank : MonoBehaviour
{
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] float shootDelay;
    [SerializeField] float rotationSpeed;
    [SerializeField] float rotationModifier;

    bool isShooting;

    Player player;

    void Start()
    {
        player = FindObjectOfType<Player>();
    }

    private void Update()
    {
        Rotate();

        if (!isShooting)
        {
            StartCoroutine(Shooting());
        }
    }

    IEnumerator Shooting()
    {
        isShooting = true;

        

        Instantiate(bulletPrefab, transform.position, Quaternion.identity);

        yield return new WaitForSeconds(shootDelay);

        isShooting = false;
    }

    void Rotate()
    {
        Vector3 vectorToTarget = player.transform.position - transform.position;
        float angle = Mathf.Atan2(vectorToTarget.y, vectorToTarget.x) * Mathf.Rad2Deg - rotationModifier;
        Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime * rotationSpeed);
    }
}
