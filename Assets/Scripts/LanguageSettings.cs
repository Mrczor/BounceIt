using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class LanguageSettings : MonoBehaviour
{

    public List<TextMeshProUGUI> AllOfText;
    public List<Translation> Translations;
    void Start()
    {
        foreach (TextMeshProUGUI items in Resources.FindObjectsOfTypeAll(typeof(TextMeshProUGUI)))
        {
            AllOfText.Add(items);
        }
        if(PlayerPrefs.GetString("Language") == "English")
        {
            ChangeLanguage("English");
        }
        else if (PlayerPrefs.GetString("Language") == "Turkish")
        {
            ChangeLanguage("Turkish");
        }
        else if (PlayerPrefs.GetString("Language") == "French")
        {
            ChangeLanguage("French");
        }
    }

    public void Translate(string LanguageOfTranslate)
    {
        for (int i = 0; i < Translations.Count; i++)
        {

            for (int s = 0; s < AllOfText.Count; s++)
            {
                if (LanguageOfTranslate == "Turkish")
                {
                    if (Translations[i].English == AllOfText[s].text || Translations[i].French == AllOfText[s].text)
                    {
                        AllOfText[s].text = Translations[i].Turkish;
                        PlayerPrefs.SetString("Language", "Turkish");
                    }
                }
                else if (LanguageOfTranslate == "English")
                {
                    if (Translations[i].Turkish == AllOfText[s].text || Translations[i].French == AllOfText[s].text)
                    {
                        AllOfText[s].text = Translations[i].English;
                        PlayerPrefs.SetString("Language", "English");
                    }
                }
                else if (LanguageOfTranslate == "French")
                {
                    if (Translations[i].English == AllOfText[s].text || Translations[i].Turkish == AllOfText[s].text)
                    {
                        AllOfText[s].text = Translations[i].French;
                        PlayerPrefs.SetString("Language", "French");
                    }
                }


            }
        }
    }
    public void ChangeLanguage(string Language)
    {
        Translate(Language);
    }
}
[System.Serializable]
public class Translation
{
    public string English;
    public string French;
    public string Turkish;

    public Translation( string english, string french, string turkish)
    {
        English = english;
        French = french;
        Turkish = turkish;
    }
}
