using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Staffan : MonoBehaviour
{
    [SerializeField] GameObject arm1;
    [SerializeField] GameObject arm2;
    [SerializeField] float offset;
    [SerializeField] float damping;
    [Space]
    [SerializeField] GameObject player;
    [SerializeField] float invisibleTimer;
    [SerializeField] Color invisibleColor;

    float currentInvisibleTimer;
    Color normalColor;

    Vector2 vector = Vector2.zero;

    SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        normalColor = spriteRenderer.color;
    }

    void FixedUpdate()
    {
        Vector2 targetPosition = new Vector2(offset, player.transform.position.y);
        arm1.transform.position = Vector2.SmoothDamp(arm1.transform.position, targetPosition, ref vector , damping);

        arm2.transform.position = new Vector2(-arm1.transform.position.x, arm1.transform.position.y);

        InvisibleTimer();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            currentInvisibleTimer = invisibleTimer;
        }
    }

    void InvisibleTimer()
    {
        if (currentInvisibleTimer <= 0)
        {
            spriteRenderer.color = normalColor;
        }
        else
        {
            spriteRenderer.color = invisibleColor;
            currentInvisibleTimer -= Time.deltaTime;
        }
    }
}
