using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TimerManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] float elapsedTime;

    TimeSpan timePlaying;
    string timePlayingString;
    bool timerGoing;

    void Start()
    {
        timerText.text = "00:00:00";
        elapsedTime = 0f;
        timerGoing = false;
    }

    private void Update()
    {
        if (SceneManager.GetActiveScene().name == "BossBattle")
        {
            timerText.enabled = false;
        }
        else
        {
            timerText.enabled = true;
        }
    }

    public void BeginTimer()
    {
        if (SceneManager.GetActiveScene().name == "BossBattle") { return; }

        timerGoing = true;

        StartCoroutine(UpdateTimer());
    }

    public void StopTimer()
    {
        timerGoing = false;
        string timePlayingString = timePlaying.ToString("mm':'ss':'ff");
        timerText.text = timePlayingString;
    }

    public void ResetTimer()
    {
        timerText.text = "00:00:00";
    }

    IEnumerator UpdateTimer()
    {
        while (timerGoing)
        {
            //Counting the time
            elapsedTime += Time.deltaTime;

            //Specifing what the timer text should say
            timePlaying = TimeSpan.FromSeconds(elapsedTime);
            timePlayingString = timePlaying.ToString("mm':'ss':'ff");
            timerText.text = timePlayingString;

            yield return null;
        }
    }

    public float GetElapsedTime()
    {
        return elapsedTime;
    }
}
