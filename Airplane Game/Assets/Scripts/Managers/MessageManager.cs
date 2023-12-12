using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MessageManager : MonoBehaviour
{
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
    }

    private void Update()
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
            string[] messageArray = new string[]
            {
            "So... you managed to deafet my minions",
            "Impressive... most impressive",
            "Now prepare to die!",
            };

            if (textLine >= messageArray.Length)
            {
                sceneLoader?.LoadDynaimcScene("BossBattle");
                return;
            }

            string message = messageArray[textLine];
            textWriterSingle = TextWriter.AddWriterStatic(messageText, message, 0.1f, true, true);
            textLine++;
        }
    }
}
