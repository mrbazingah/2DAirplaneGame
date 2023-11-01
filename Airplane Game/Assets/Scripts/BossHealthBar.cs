using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossHealthBar : MonoBehaviour
{
    [SerializeField] float health;

    Slider healthSlider;

    void Start()
    {
        healthSlider = GetComponent<Slider>();
    }

    void Update()
    {
        healthSlider.value = health;
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
    }

    public float GetHealth()
    {
        return health;
    }
}
