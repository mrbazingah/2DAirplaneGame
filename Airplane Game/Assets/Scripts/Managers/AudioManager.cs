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
    [SerializeField] AudioSource countdownAudioSource;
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
    [SerializeField] float countdownSFXDuration;

    bool gameStarted;
    float musicVolume;
    float SFXVolume;

    GameManager gameManager;
    #endregion

    void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();

        int numberOfAudioManagers = FindObjectsOfType<AudioManager>().Length;
        if (numberOfAudioManagers > 1)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }

        VolumeOnChange();
    }

    public void VolumeOnChange()
    {
        musicVolume = PlayerPrefs.GetFloat("Music");
        musicAudioSource.volume = musicVolume;

        SFXVolume = PlayerPrefs.GetFloat("SFX");
        SFXAudioSource.volume = SFXVolume;
        countdownAudioSource.volume = SFXVolume;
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

                SFXAudioSource.Stop();
                SFXAudioSource.enabled = false;

                countdownAudioSource.Stop();
                countdownAudioSource.enabled = false;
                return;
            }
            else if (gameStarted)
            {
                musicAudioSource.enabled = true;
                SFXAudioSource.enabled = true;
                countdownAudioSource.enabled = true;
            }
        }
        else
        {
            musicAudioSource.enabled = true;
            SFXAudioSource.enabled = true;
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
    public IEnumerator PlayCountdownSFX()
    {
        yield return new WaitForSeconds(countdownSFXDelay);

        countdownAudioSource.enabled = true;
        countdownAudioSource.clip = countdownSFX;
        countdownAudioSource.Play();

        Debug.Log("Countdown Played");

        yield return new WaitForSeconds(countdownSFXDuration);

        countdownAudioSource.enabled = false;
        countdownAudioSource.Stop();
    }

    public void PlayExplosionSFX()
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

    public void PlayItemPickupSFX()
    {
        SFXAudioSource.PlayOneShot(itemPickupSFX);
    }
    #endregion

    public void DestroyOnLoad()
    {
        Destroy(gameObject);
    }
}
