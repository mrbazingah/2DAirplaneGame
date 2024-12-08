using UnityEngine;
using UnityEngine.UI;

public class StaffanHealthBar : MonoBehaviour
{
    [SerializeField] float health;

    Slider healthSlider;
    Staffan staffan;

    void Start()
    {
        staffan = FindObjectOfType<Staffan>();
        healthSlider = GetComponent<Slider>();
        healthSlider.maxValue = health;
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        healthSlider.value = health;

        if (health <= 0)
        {
            StartCoroutine(staffan.ProccessDeath());
        }
    }
}
