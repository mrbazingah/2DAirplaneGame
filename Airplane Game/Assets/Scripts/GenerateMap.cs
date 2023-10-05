using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenerateMap : MonoBehaviour
{
    [SerializeField] GameObject tilemap;
    [SerializeField] int yPos;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Vector2 spawnPos = new Vector2(transform.position.x, transform.position.y + yPos);
            Instantiate(tilemap, spawnPos, Quaternion.identity);
        }
    }
}
