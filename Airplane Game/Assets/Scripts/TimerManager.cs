using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class TimerManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;

    TimeSpan timePlaying;
    string timePlayingString;
    bool timerGoing;
    float elapsedTime;

    void Start()
    {
        timerText.text = "00:00.00";
        timerGoing = false;
    }

    public void BeginTimer()
    {
        timerGoing = true;
        elapsedTime = 0f;

        StartCoroutine(UpdateTimer());
    }

    public void StopTimer()
    {
        timerGoing = false;
        string timePlayingString = timePlaying.ToString("mm':'ss'.'ff");
        timerText.text = timePlayingString;
    }

    public void ResetTimer()
    {
        timerText.text = "00:00.00";
    }

    IEnumerator UpdateTimer()
    {
        while (timerGoing)
        {
            //Counting the time
            elapsedTime += Time.deltaTime;
            timePlaying = TimeSpan.FromSeconds(elapsedTime);

            //Specifing what the timer text should say
            timePlayingString = timePlaying.ToString("mm':'ss'.'ff");
            timerText.text = timePlayingString;

            yield return null;
        }
    }

    public float ReturnTime()
    {
        return elapsedTime;
    }

    public string ReturnTimePlayingString()
    {
        return timePlayingString;
    }
}
