using System.Collections;
using UnityEngine;

public class Destroy : MonoBehaviour
{
    [SerializeField] float despawnDelay;

    void Start()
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
