using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EasterEgg : MonoBehaviour
{
    [SerializeField] float timeBeforeCancel;

    bool firstKeyPressed;
    bool secondKeyPressed;
    bool thirdKeyPressed;
    bool fourthKeyPressed;
    float currentTimeBeforeCancel;

    AudioManager audioManager;

    void Awake()
    {
        audioManager = FindObjectOfType<AudioManager>();
    }

    void Start()
    {
        currentTimeBeforeCancel = timeBeforeCancel;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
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
                if (Input.GetKeyDown(KeyCode.E))
                {
                    secondKeyPressed = true;
                    currentTimeBeforeCancel = timeBeforeCancel;
                }
            }
            if (secondKeyPressed)
            {
                if (Input.GetKeyDown(KeyCode.O))
                {
                    thirdKeyPressed = true;
                    currentTimeBeforeCancel = timeBeforeCancel;
                }
            }
            if (thirdKeyPressed)
            {
                if (Input.GetKeyDown(KeyCode.W))
                {
                    fourthKeyPressed = true;
                    currentTimeBeforeCancel = timeBeforeCancel;
                }
            }

            currentTimeBeforeCancel -= Time.deltaTime;
        }
    }
}
