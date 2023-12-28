using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicPlayer : MonoBehaviour
{
    [SerializeField] AudioClip mainMusic;
    [SerializeField] AudioClip bossMusic;

    float mainVolume;
    bool gameStarted;

    AudioSource myAudioSource;
    GameManager gameManager;

    void Awake()
    {
        myAudioSource = GetComponent<AudioSource>();
        gameManager = FindObjectOfType<GameManager>();

        mainVolume = PlayerPrefs.GetFloat("Volume");
        myAudioSource.volume = mainVolume;

        int numbersOfMusicPlayers = FindObjectsOfType<MusicPlayer>().Length;
        if (numbersOfMusicPlayers > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    void Update()
    {
        if (gameManager != null)
        {
            gameStarted = gameManager.GetGameStarted();
            if (!gameStarted)
            {
                myAudioSource.Stop();
                myAudioSource.enabled = false;
                return;
            }
            else 
            {
                myAudioSource.enabled = true;
            }
        }

        if (myAudioSource != null && !myAudioSource.isPlaying)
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

    void PlayMainMusic()
    {
        myAudioSource.clip = mainMusic;
        myAudioSource.Play();
    }

    void PlayBossMusic()
    {
        myAudioSource.clip = bossMusic;
        myAudioSource.Play();
    }

    public void DestroyOnLoad()
    {
        Destroy(gameObject);
    }
}
