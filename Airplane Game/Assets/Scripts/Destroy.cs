using System.Collections;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

public class Destroy : MonoBehaviour
{
    [SerializeField] float despawnDelay;

    void Awake()
    {
        StartCoroutine(StartDestroyTimer());
    }

    IEnumerator StartDestroyTimer()
    {
        yield return new WaitForSeconds(despawnDelay);

        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
