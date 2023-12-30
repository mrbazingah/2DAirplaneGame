using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    #region Variables
    [Header("Audio Sources")]
    [SerializeField] AudioSource musicAudioSource;
    [SerializeField] AudioSource SFXAudioSource;
    [Space]
    [SerializeField] AudioMixer myMixer;
    [Header("Audio")]
    [SerializeField] AudioClip mainMusic;
    [SerializeField] AudioClip bossMusic;
    [Space]
    [SerializeField] AudioClip countdownSFX;
    [SerializeField] AudioClip explosionSFX;
    [SerializeField] AudioClip PlaneSFX;
    [SerializeField] AudioClip playerShootingSFX;
    [SerializeField] AudioClip enemyShootingSFX;
    [Space]
    [SerializeField] float countdownSFXDelay;

    bool gameStarted;

    GameManager gameManager;
    #endregion

    void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();

        int numbersOfMusicPlayers = FindObjectsOfType<AudioManager>().Length;
        if (numbersOfMusicPlayers > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }

        if (SceneManager.GetActiveScene().name == "MainGame" || SceneManager.GetActiveScene().name == "BossBattle")
        {
            StartCoroutine(PlayCountdownSFX());
        }

    }

    void Update()
    {
        if (gameManager != null)
        {
            gameStarted = gameManager.GetGameStarted();
            if (!gameStarted)
            {
                musicAudioSource.Stop();
                musicAudioSource.enabled = false;
                return;
            }
            else
            {
                musicAudioSource.enabled = true;
            }
        }

        PlayMusic();
    }
    
    void PlayMusic()
    {
        if (musicAudioSource != null && !musicAudioSource.isPlaying)
        {
            if (SceneManager.GetActiveScene().name == "BossBattle")
            {
                PlayBossMusic();
            }
            else
            {
                PlayMainMusic();
            }
        }
    }

    #region Music
    void PlayMainMusic()
    {
        musicAudioSource.clip = mainMusic;
        musicAudioSource.Play();
    }

    void PlayBossMusic()
    {
        musicAudioSource.clip = bossMusic;
        musicAudioSource.Play();
    }
    #endregion

    #region SFX
    IEnumerator PlayCountdownSFX()
    {
        yield return new WaitForSeconds(countdownSFXDelay);

        SFXAudioSource.PlayOneShot(countdownSFX);
    }

    public void PLayExplosionSFX()
    {
        SFXAudioSource.PlayOneShot(explosionSFX);
    }

    public void PlayPlayerShootingSFX()
    {
        SFXAudioSource.PlayOneShot(playerShootingSFX);
    }

    public void PlayEnemyShootingSFX()
    {
        SFXAudioSource.PlayOneShot(enemyShootingSFX);
    }

    public void PlayPlaneSFX(AudioSource playerAudioSource)
    {
        if (!playerAudioSource.isPlaying)
        {
            playerAudioSource.clip = PlaneSFX;
            playerAudioSource.Play();
        }
    }
    #endregion

    public void DestroyOnLoad()
    {
        Destroy(gameObject);
    }
}
