using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MessageManager : MonoBehaviour
{
    [SerializeField] string[] messageArray;

    int textLine = 0;

    TextMeshProUGUI messageText;
    TextWriter.TextWriterSingle textWriterSingle;
    SceneLoader sceneLoader;

    void Awake()
    {
        messageText = transform.Find("Message").Find("MessageText").GetComponent<TextMeshProUGUI>();
        sceneLoader = FindObjectOfType<SceneLoader>();
    }

    void Start()
    {
        OnButtonClick();
        OnButtonClick();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            OnButtonClick();
        }
    }

    public void OnButtonClick()
    {
        if (textWriterSingle != null && textWriterSingle.IsActive())
        {
            textWriterSingle.WriteAllAndDestroy();
        }
        else
        {
            if (textLine >= messageArray.Length)
            {
                if (SceneManager.GetActiveScene().name == "BossBattleLoading")
                {
                    sceneLoader?.LoadDynaimcScene("BossBattle");
                }
                else
                {
                    sceneLoader?.LoadDynaimcScene("EasterEgg");
                }
                return;
            }

            string message = messageArray[textLine];
            textWriterSingle = TextWriter.AddWriterStatic(messageText, message, 0.1f, true, true);
            textLine++;
        }
    }
}
