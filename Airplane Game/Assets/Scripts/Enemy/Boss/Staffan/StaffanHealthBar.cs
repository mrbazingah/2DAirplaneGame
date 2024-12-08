using UnityEngine;
using UnityEngine.UI;

public class StaffanHealthBar : MonoBehaviour
{
    [SerializeField] float health;
    [SerializeField] float damage;

    Slider healthSlider;

    void Start()
    {
        healthSlider = GetComponent<Slider>();
        healthSlider.maxValue = health;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            TakeDamage(damage);
            healthSlider.value = health;
        }
    }

    void TakeDamage(float damage)
    {
        health -= damage;
    }
}
