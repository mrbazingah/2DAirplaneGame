using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Tank : MonoBehaviour
{
    PlayerMovement player;

    void Awake()
    {
        player = FindObjectOfType<PlayerMovement>();
    }

    void Update()
    {
        transform.LookAt(player.transform);
    }
}
