using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    private int numberOfLevels = 18;
    public int currentLevel = 1;
    private WinUI _winUI;

    private InterstitialAd _interstitialAd;


    void Start()
    {
        _winUI = GetComponent<WinUI>();
        PlayerPrefs.GetInt("Level",1);
        if (!PlayerPrefs.HasKey("AdShowCount"))
        {
            PlayerPrefs.SetInt("AdShowCount", 0);
        }
        _interstitialAd = GameObject.FindWithTag("AdManager").GetComponent<InterstitialAd>();
    }

    public void StartGame()
    {
        PlayerPrefs.SetInt("AdShowCount", PlayerPrefs.GetInt("AdShowCount") + 1);
        if (PlayerPrefs.HasKey("Level"))
        {
            SceneManager.LoadScene("Level" + PlayerPrefs.GetInt("Level"));
        }
        else
        {
            SceneManager.LoadScene("Level1");
        }
        
    }
    public void LoadNextLevel()
    {
        if (PlayerPrefs.GetInt("Level") < currentLevel)
        {
            PlayerPrefs.SetInt("Level", currentLevel);
        }


        if (currentLevel > numberOfLevels)
        {
            Debug.Log("You have completed all levels!");
            _winUI.WonGame();
        }
        else
        {
            SceneManager.LoadScene("Level" + currentLevel);
        }
    }
    public void RestartLevel()
    {
        PlayerPrefs.SetInt("AdShowCount", PlayerPrefs.GetInt("AdShowCount") + 1);
#if ADS_ENABLED
        if (PlayerPrefs.GetInt("AdShowCount") % 7 == 0)
        {
            _interstitialAd.ShowAd();
            _interstitialAd.LoadAd();
            return;
        }
#endif

        SceneManager.LoadScene("Level" + currentLevel); 
    }
}
