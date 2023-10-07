using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField] float bulletSpeed = 20f;

    Rigidbody2D myRigidbody;

    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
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
