using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TextWriter : MonoBehaviour
{
    static TextWriter instance;

    List<TextWriterSingle> textWriterSingleList;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            textWriterSingleList = new List<TextWriterSingle>();
        }
        else
        {
            Debug.LogWarning("Multiple TextWriter instances detected. Ensure there's only one active TextWriter in the scene.");
            Destroy(gameObject);
        }
    }

    void Start()
    {
        instance = this;
        textWriterSingleList = new List<TextWriterSingle>();
    }

    public static TextWriterSingle AddWriterStatic(TextMeshProUGUI uiText, string textToWrite, float timePerCharacter, bool invisibleCharacters, bool remmoveWriterBeforeAdd)
    {
        if (remmoveWriterBeforeAdd)
        {
            instance.RemoveWriter(uiText);
        }

        return instance.AddWriter(uiText, textToWrite, timePerCharacter, invisibleCharacters);
    }

    TextWriterSingle AddWriter(TextMeshProUGUI uiText, string textToWrite, float timePerCharacter, bool invisibleCharacters)
    {
        TextWriterSingle textWriterSingle = new TextWriterSingle(uiText, textToWrite, timePerCharacter, invisibleCharacters);
        textWriterSingleList.Add(textWriterSingle);
        return textWriterSingle;
    
    }

    public static void RemoveWriterStatic(TextMeshProUGUI uiText)
    {
        instance.RemoveWriter(uiText);
    }

    void RemoveWriter(TextMeshProUGUI uiText)
    {
        for (int i = 0; i < textWriterSingleList.Count; i++)
        {
            if (textWriterSingleList[i].GetUIText() == uiText)
            {
                textWriterSingleList.RemoveAt(i);
                i--;
            }
        }
    }

    void Update()
    {
        for (int i = 0; i < textWriterSingleList.Count; i++)
        {
            bool desroyInstance = textWriterSingleList[i].Update();
            if (desroyInstance)
            {
                textWriterSingleList.RemoveAt(i);
                i--;
            }
        }
    }

    public class TextWriterSingle
    {
        TextMeshProUGUI uiText;
        string textToWrite;
        int characterIndex;
        float timePerCharacter;
        float timer;
        bool invisibleCharacters;

        public TextWriterSingle(TextMeshProUGUI uiText, string textToWrite, float timePerCharacter, bool invisibleCharacters)
        {
            this.uiText = uiText;
            this.textToWrite = textToWrite;
            this.timePerCharacter = timePerCharacter;
            this.invisibleCharacters = invisibleCharacters;
            characterIndex = 0;
        }

        //Returns true on complete 
        public bool Update()
        {
            timer -= Time.deltaTime;
            while (timer <= 0)
            {
                //Display next charater
                timer += timePerCharacter;
                characterIndex++;
                string text = textToWrite.Substring(0, characterIndex);
                if (invisibleCharacters)
                {
                    text += "<color=#00000000>" + textToWrite.Substring(characterIndex) + "</color>";
                }
                uiText.text = text;

                if (characterIndex >= textToWrite.Length)
                {
                    //Entire string displayed
                    uiText = null;
                    return true;
                }
            }

            return false;
        }
        public TextMeshProUGUI GetUIText()
        {
            return uiText;
        }

        public bool IsActive()
        {
            return characterIndex < textToWrite.Length;
        }

        public void WriteAllAndDestroy()
        {
            uiText.text = textToWrite;
            characterIndex = textToWrite.Length;
            TextWriter.RemoveWriterStatic(uiText);
        }
    }
}

    
