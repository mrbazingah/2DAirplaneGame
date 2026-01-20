using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    #region Variables
    [Header("Audio Sources")]
    [SerializeField] AudioSource musicAudioSource;
    [SerializeField] AudioSource SFXAudioSource;
    [SerializeField] AudioSource countdownAudioSource;
    [Header("Music")]
    [SerializeField] AudioClip mainMusic;
    [SerializeField] AudioClip bossMusic;
    [SerializeField] AudioClip menuMusic;
    [Header("Sound Effects")]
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
    [SerializeField] float defaultVolume;

    bool gameStarted;
    bool countingDown;
    float musicVolume;
    float SFXVolume;

    GameManager gameManager;
    AudioSource playerAudioSource;
    #endregion

    void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    void Start()
    {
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

        GetVolume();

        countingDown = true;
    }

    public void GetVolume()
    {
        if (musicAudioSource == null || SFXAudioSource == null)
        {
            musicAudioSource = GameObject.Find("Music").GetComponent<AudioSource>();
            SFXAudioSource = GameObject.Find("SFX").GetComponent<AudioSource>();
        }

        if (PlayerPrefs.HasKey("Music"))
        {
            musicVolume = PlayerPrefs.GetFloat("Music");
            musicAudioSource.volume = musicVolume;

            SFXVolume = PlayerPrefs.GetFloat("SFX");
            SFXAudioSource.volume = SFXVolume;
            countdownAudioSource.volume = SFXVolume;
        }
        else
        {
            musicVolume = defaultVolume;
            SFXVolume = defaultVolume;
            PlayerPrefs.SetFloat("Music", musicVolume);
            PlayerPrefs.SetFloat("SFX", SFXVolume);
        }
    }

    void Update()
    {
        if (musicAudioSource == null)
        {
            musicAudioSource = GameObject.Find("Music").GetComponent<AudioSource>();
        }
        if (countdownAudioSource == null)
        {
            countdownAudioSource = GameObject.Find("Countdown").GetComponent<AudioSource>();
        }
        if (SFXAudioSource == null)
        {
            SFXAudioSource = GameObject.Find("SFX").GetComponent<AudioSource>();
        }

        if (musicAudioSource == null || SFXAudioSource == null || countdownAudioSource == null) return;

        if (gameManager != null)
        {
            gameStarted = gameManager.GetGameStarted();
            if (!gameStarted)
            {
                musicAudioSource?.Pause();

                SFXAudioSource?.Stop();
                SFXAudioSource.enabled = false;

                playerAudioSource?.Pause();

                if (!countingDown)
                {
                    countdownAudioSource?.Stop();
                    countdownAudioSource.enabled = false;
                }
                return;
            }
            else if (gameStarted)
            {
                musicAudioSource.enabled = true;
                SFXAudioSource.enabled = true;
                countdownAudioSource.enabled = true;
            }
        }

        CheckMusic();
    }

    #region Music
    void CheckMusic()
    {
        if (musicAudioSource.isPlaying)
        {
            if ((SceneManager.GetActiveScene().name == "BossBattle" || SceneManager.GetActiveScene().name == "EasterEgg") && musicAudioSource.clip != bossMusic)
            {
                musicAudioSource.Stop();
            }
            else if (SceneManager.GetActiveScene().name == "MainGame" && musicAudioSource.clip != mainMusic)
            {
                musicAudioSource.Stop();
            }
            else if (SceneManager.GetActiveScene().name != "BossBattle" && SceneManager.GetActiveScene().name != "EasterEgg" && SceneManager.GetActiveScene().name != "MainGame" && musicAudioSource.clip != menuMusic)
            {
                musicAudioSource.Stop();
            }
        }

        PlayMusic();
    }
    
    void PlayMusic()
    {
        if (!musicAudioSource.isPlaying)
        {
            if (SceneManager.GetActiveScene().name == "BossBattle" || SceneManager.GetActiveScene().name == "EasterEgg")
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

    void PlayMainMusic()
    {
        musicAudioSource.clip = mainMusic;
        musicAudioSource?.Play();
    }

    void PlayBossMusic()
    {
        musicAudioSource.clip = bossMusic;
        musicAudioSource?.Play();
    }

    void PlayMenuMusic()
    {
        musicAudioSource.clip = menuMusic;
        musicAudioSource?.Play();
    }
    #endregion

    #region SFX
    public IEnumerator PlayCountdownSFX()
    {
        countingDown = true;
        countdownAudioSource.enabled = true;

        yield return new WaitForSeconds(countdownSFXDelay);

        countdownAudioSource.clip = countdownSFX;
        countdownAudioSource?.Play();

        yield return new WaitForSeconds(countdownSFXDuration);

        countingDown = false;
    }

    public void PlayExplosionSFX()
    {
        SFXAudioSource?.PlayOneShot(explosionSFX);
    }

    public void PlayPlayerShootingSFX()
    {
        SFXAudioSource?.PlayOneShot(playerShootingSFX);
    }

    public void PlayEnemyShootingSFX()
    {
        SFXAudioSource?.PlayOneShot(enemyShootingSFX);
    }

    public void PlayPlaneSFX(AudioSource a)
    {
        playerAudioSource = a;
        playerAudioSource.volume = SFXVolume;

        if (!playerAudioSource.isPlaying)
        {
            playerAudioSource.clip = PlaneSFX;
            playerAudioSource?.Play();
        }
    }
    public void PlayButtonClickSFX()
    {
        SFXAudioSource.enabled = true;
        SFXAudioSource?.PlayOneShot(buttonClickSFX);
    }

    public void PlayItemPickupSFX()
    {
        SFXAudioSource?.PlayOneShot(itemPickupSFX);
    }
    #endregion

    public void DestroyOnLoad()
    {
        if (musicAudioSource != null)
        {
            musicAudioSource.Stop();
        }

        if (playerAudioSource != null)
        {
            playerAudioSource.Stop();
        }

        if (countdownAudioSource != null)
        {
            countdownAudioSource.Stop();
        }

        FindObjectOfType<ButtonClick>()?.SetIsLoadingScene();

        gameObject.SetActive(false);
        Destroy(gameObject);
        Destroy(this);
    }
}
