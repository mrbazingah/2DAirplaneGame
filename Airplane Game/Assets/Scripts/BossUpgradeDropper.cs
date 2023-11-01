using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossUpgradeDropper : MonoBehaviour
{
    [SerializeField] GameObject powerUp;

    bool hasDropped;

    Player player;
    BossHealthBar bossHealthBar;

    void Awake()
    {
        bossHealthBar = FindObjectOfType<BossHealthBar>();
        player = FindObjectOfType<Player>();
    }

    void Update()
    {
        float health = bossHealthBar.GetHealth();
        if (health <= 50 && !hasDropped)
        {
            Instantiate(powerUp, player.transform.position, Quaternion.identity);
            hasDropped = true;
        }
    }
}
