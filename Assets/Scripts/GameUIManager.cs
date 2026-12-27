using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameUIManager : MonoBehaviour
{
    public Button BtnRestart, BtnRestart2, BtnMenu, BtnBackMenu, BtnRestart3, BtnGoat, BtnAds, BtnExitMenu, BtnExitGoat, BtnExitAds;
    private LevelManager _levelManager;
    public GameObject inGameUI, lostUI, menuUI, menu2UI, goatUI, AdsUI;
    public TextMeshProUGUI txtBounce, txtBouncePer;

    void Start()
    {
        _levelManager = GetComponent<LevelManager>();
        SetBindings();
    }
    // Button inputs
    private void SetBindings()
    {
        BtnRestart.onClick.AddListener(call: () =>
        {
            _levelManager.RestartLevel();
        }
        );
        BtnRestart2.onClick.AddListener(call: () =>
        {
            _levelManager.RestartLevel();
        }
        );
        BtnMenu.onClick.AddListener(call: () =>
        {
            menuUI.SetActive(true);
        }
        );        
        BtnExitMenu.onClick.AddListener(call: () =>
        {
            menuUI.SetActive(false);
            inGameUI.SetActive(true);
        }
        );
        BtnBackMenu.onClick.AddListener(call: () =>
        {
            SceneManager.LoadScene("MainMenu");
        }
        );
        BtnRestart3.onClick.AddListener(call: () =>
        {
            _levelManager.RestartLevel();
        }
        );
        BtnGoat.onClick.AddListener(call: () =>
        {
            menu2UI.SetActive(false);
            goatUI.SetActive(true);
        }
        );
        BtnExitGoat.onClick.AddListener(call: () =>
        {
            goatUI.SetActive(false);
            menu2UI.SetActive(true);
        }
        );
        BtnAds.onClick.AddListener(call: () =>
        {
            menu2UI.SetActive(false);
            AdsUI.SetActive(true);
        }
        );
        BtnExitAds.onClick.AddListener(call: () =>
        {
            AdsUI.SetActive(false);
            menu2UI.SetActive(true);
        }
        );

    }
    // Update the level text in the game
    public void UpdateLevelText(int bounceCount,int bounceCountPer)
    {
        txtBounce.text = (bounceCount + "/" + bounceCountPer).ToString();

    }
    // UI change when level is lost
    public void LostLevel()
    {
        inGameUI.SetActive(false);
        lostUI.SetActive(true);
    }
}
