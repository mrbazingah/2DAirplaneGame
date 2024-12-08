using System.Collections;
using UnityEngine;

public class Staffan : MonoBehaviour
{
    [SerializeField] float damage;


    VFXManager effectSpawner;
    AudioManager audioManager;
    StaffanHealthBar healthBar;
    SceneLoader sceneLoader;
    StaffanPhase1 phase1;
    StaffanPhase2 phase2;

    void Awake()
    {
        healthBar = FindObjectOfType<StaffanHealthBar>();
        effectSpawner = FindObjectOfType<VFXManager>();
        audioManager = FindObjectOfType<AudioManager>();
        sceneLoader = FindObjectOfType<SceneLoader>();
        phase1 = FindObjectOfType<StaffanPhase1>();
        phase2 = FindObjectOfType<StaffanPhase2>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            healthBar.TakeDamage(damage);
            Destroy(other.gameObject);
        }
    }

    public IEnumerator ProccessDeath()
    {
        phase1.StartPhase(false);
        phase2.StartPhase(false);

        PlayerPrefs.SetInt("StaffanKilled", 0);

        yield return new WaitForSeconds(1f);

        effectSpawner.SpawnBigExplosion(new Vector2(transform.position.x + 1.5f, transform.position.y));

        yield return new WaitForSeconds(1f);

        effectSpawner.SpawnBigExplosion(new Vector2(transform.position.x - 1.5f, transform.position.y));

        yield return new WaitForSeconds(1f);

        effectSpawner.SpawnBigExplosion(transform.position);

        yield return new WaitForSeconds(0.2f);

        SpriteRenderer mySpriteRenderer = GetComponent<SpriteRenderer>();
        mySpriteRenderer.enabled = false;

        yield return new WaitForSeconds(1.5f);

        audioManager?.DestroyOnLoad();
        sceneLoader.LoadDynaimcScene("Start");
    }
}
