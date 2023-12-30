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
    [Header("Audio")]
    [SerializeField] AudioClip mainMusic;
    [SerializeField] AudioClip bossMusic;
    [SerializeField] AudioClip menuMusic;
    [Space]
    [SerializeField] AudioClip countdownSFX;
    [SerializeField] AudioClip explosionSFX;
    [SerializeField] AudioClip PlaneSFX;
    [SerializeField] AudioClip playerShootingSFX;
    [SerializeField] AudioClip enemyShootingSFX;
    [SerializeField] AudioClip buttonClickSFX;
    [SerializeField] AudioClip itemPickupSFX;
    [Space]
    [SerializeField] float countdownSFXDelay;

    bool gameStarted;
    float musicVolume;
    float SFXVolume;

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

        VolumeOnChange();
    }

    public void VolumeOnChange()
    {
        musicVolume = PlayerPrefs.GetFloat("Music");
        musicAudioSource.volume = musicVolume;

        SFXVolume = PlayerPrefs.GetFloat("SFX");
        SFXAudioSource.volume = SFXVolume;
    }

    void Update()
    {
        if (gameManager != null)
        {
            gameStarted = gameManager.GetGameStarted();
            if (!gameStarted && gameManager != null)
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
            else if (SceneManager.GetActiveScene().name == "MainGame")
            {
                PlayMainMusic();
            }
            else
            {
                PlayMenuMusic();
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

    void PlayMenuMusic()
    {
        musicAudioSource.clip = menuMusic;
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

    public void PlayButtonClickSFX()
    {
        SFXAudioSource.PlayOneShot(buttonClickSFX);
    }

    public void PLayItemPickupSFX()
    {
        SFXAudioSource.PlayOneShot(itemPickupSFX);
    }
    #endregion

    public void DestroyOnLoad()
    {
        Destroy(gameObject);
    }
}
