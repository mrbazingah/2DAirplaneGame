using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Staffan : MonoBehaviour
{
    [SerializeField] GameObject arms;
    [SerializeField] GameObject player;

    void FixedUpdate()
    {
        arms.transform.position = new Vector2(arms.transform.position.x, player.transform.position.y);
    }
}
