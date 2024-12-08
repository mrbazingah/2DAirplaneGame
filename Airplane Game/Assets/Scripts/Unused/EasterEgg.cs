using UnityEngine;
using UnityEngine.SceneManagement;

public class EasterEgg : MonoBehaviour
{
    [SerializeField] float timeBeforeCancel;
    [SerializeField] KeyCode[] keys;
    [SerializeField] GameObject cheatButton;

    bool firstKeyPressed;
    bool secondKeyPressed;
    bool thirdKeyPressed;
    bool fourthKeyPressed;

    bool hasAlreadyKilled;

    float currentTimeBeforeCancel;

    AudioManager audioManager;

    void Awake()
    {
        audioManager = FindObjectOfType<AudioManager>();
    }

    void Start()
    {
        currentTimeBeforeCancel = timeBeforeCancel;
        hasAlreadyKilled = PlayerPrefs.HasKey("StaffanKilled");
        cheatButton.SetActive(hasAlreadyKilled);
    }

    void Update()
    {
        if (hasAlreadyKilled) { return; }

        if (Input.GetKeyDown(keys[0]))
        {
            firstKeyPressed = true;
            currentTimeBeforeCancel = timeBeforeCancel;
        }

        GetKeyCode();

        if (firstKeyPressed && secondKeyPressed && thirdKeyPressed && fourthKeyPressed)
        {
            SceneManager.LoadScene("EasterEggLoading");
            audioManager.DestroyOnLoad();
        }
    }

    void GetKeyCode()
    {
        if (currentTimeBeforeCancel <= 0)
        {
            firstKeyPressed = false;
            secondKeyPressed = false;
            thirdKeyPressed = false;
            fourthKeyPressed = false;
        }
        else
        {
            if (firstKeyPressed)
            {
                if (Input.GetKeyDown(keys[1]))
                {
                    secondKeyPressed = true;
                    currentTimeBeforeCancel = timeBeforeCancel;
                }
            }
            if (secondKeyPressed)
            {
                if (Input.GetKeyDown(keys[2]))
                {
                    thirdKeyPressed = true;
                    currentTimeBeforeCancel = timeBeforeCancel;
                }
            }
            if (thirdKeyPressed)
            {
                if (Input.GetKeyDown(keys[3]))
                {
                    fourthKeyPressed = true;
                    currentTimeBeforeCancel = timeBeforeCancel;
                }
            }

            currentTimeBeforeCancel -= Time.deltaTime;
        }
    }
}
