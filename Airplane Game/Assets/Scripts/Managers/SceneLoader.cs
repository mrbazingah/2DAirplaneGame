using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] float transitionSpeed = 1f;
    [SerializeField] Image fadeImage;

    Color fadeImageColor = Color.black;
    bool startTransition;  
    bool openingTransition;
    string sceneName;

    AudioManager audioManager;

    void Start()
    {
        if (fadeImage == null)
        {
            fadeImage = GameObject.Find("FadeImage").GetComponent<Image>();
        }

        fadeImageColor.a = 1;
        fadeImage.color = fadeImageColor;
        fadeImage.gameObject.SetActive(true);

        openingTransition = true;
    }

    public void LoadDynaimcScene(string newSceneName)
    {
        startTransition = true;
        sceneName = newSceneName;
        fadeImage.gameObject.SetActive(true);

        fadeImageColor.a = 0;
        fadeImage.color = fadeImageColor;
    }

    void Update()
    {
        ClosingTrasition();
        OpeningTransition();
    }

    void ClosingTrasition()
    {
        if (!startTransition) return;

        Debug.Log("Closing transition started");

        if (fadeImageColor.a < 1)
        {
            fadeImageColor.a += transitionSpeed * Time.deltaTime;
            fadeImage.color = fadeImageColor;
        }
        else
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    void OpeningTransition()
    {
        if (!openingTransition) return;

        if (fadeImageColor.a > 0)
        {
            fadeImageColor.a -= transitionSpeed * Time.deltaTime;
            fadeImage.color = fadeImageColor;
        }
        else
        {
            openingTransition = false;
            fadeImage.gameObject.SetActive(false);
        }
    }

    public void DestroyAudioManager()
    {
        audioManager = FindObjectOfType<AudioManager>();
        audioManager?.DestroyOnLoad();
    }

    public void ResetGame(GameManager gameManager)
    {
        gameManager = FindObjectOfType<GameManager>();

        gameManager?.ResetLives();
        gameManager?.ResetCountdown();
    }

    public void Quit()
    {
        Application.Quit();
    }
}
