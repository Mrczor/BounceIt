using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Button BtnStart, BtnShop, BtnSettings, BtnLevels, BtnClose, BtnClose2, BtnSound, BtnNotification, BtnHelp,  LanguageEN, LanguageTR, LanguageFR;
    public Image SoundOn, SoundOff, NotificationOn, NotificationOff;
    private LevelManager _levelManager;
    //private AdMobBanner _adMobBanner;
    public GameObject mainUI, shopUI, settingsUI;


    void Start()
    {
        if (!PlayerPrefs.HasKey("Language"))
        {
            PlayerPrefs.SetString("Language", "English");
        }

        if (!PlayerPrefs.HasKey("Sounds"))
        {
            PlayerPrefs.SetInt("Sounds", 1);
        }

        if (PlayerPrefs.GetInt("Sounds") == 1)
        {
            SoundOff.gameObject.SetActive(false);
            SoundOn.gameObject.SetActive(true);
        }
        else if (PlayerPrefs.GetInt("Sounds") == 0)
        {
            SoundOn.gameObject.SetActive(false);
            SoundOff.gameObject.SetActive(true);
        }
        _levelManager = GetComponent<LevelManager>();
        //_adMobBanner = GetComponent<AdMobBanner>();

        SetBindings();
    }
    // Button inputs
    public void SetBindings()
    {
        BtnStart.onClick.AddListener(call: () =>
        {
            try
            {
                //_adMobBanner.DestroyBannerAd();
                Debug.Log("Banner Ad Destroyed");
                _levelManager.StartGame();
            }
            catch (Exception)
            {
                _levelManager.StartGame();
            }
        }
        );
        BtnShop.onClick.AddListener(call: () =>
        {
            mainUI.SetActive(false);
            shopUI.SetActive(true);
        }
        );
        BtnSettings.onClick.AddListener(call: () =>
        {
            mainUI.SetActive(false);
            settingsUI.SetActive(true);
        }
        );
        BtnLevels.onClick.AddListener(call: () =>
        {
            SceneManager.LoadScene("LevelSelect");
        }
);
        BtnClose.onClick.AddListener(call: () =>
        {
            settingsUI.SetActive(false);
            mainUI.SetActive(true);
        }
        );
        BtnClose2.onClick.AddListener(call: () =>
        {
            shopUI.SetActive(false);
            mainUI.SetActive(true);
        }
);
        BtnSound.onClick.AddListener(call: () =>
        {
            if(PlayerPrefs.GetInt("Sounds") == 1)
            {
                SoundOn.gameObject.SetActive(false);
                SoundOff.gameObject.SetActive(true);
                PlayerPrefs.SetInt("Sounds", 0);
            }
            else if(PlayerPrefs.GetInt("Sounds") == 0)
            {
                SoundOff.gameObject.SetActive(false);
                SoundOn.gameObject.SetActive(true);
                PlayerPrefs.SetInt("Sounds", 1);
            }
        }
        );
        BtnNotification.onClick.AddListener(call: () =>
        {

        }
        );
        BtnHelp.onClick.AddListener(call: () =>
        {
            Application.OpenURL("https://discord.gg/Yk2uk2UwUd");
        }
        );
        LanguageEN.onClick.AddListener(call: () =>
        {
            PlayerPrefs.SetString("Language", "English");
        }
        );
        LanguageTR.onClick.AddListener(call: () =>
        {
            PlayerPrefs.SetString("Language", "Turkish");
        }
        );
        LanguageFR.onClick.AddListener(call: () =>
        {
            PlayerPrefs.SetString("Language", "French");
        }
        );
    }
}

