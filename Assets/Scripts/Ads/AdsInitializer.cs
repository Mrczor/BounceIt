#if ADS_ENABLED
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Advertisements;
using UnityEngine.SceneManagement;

public class AdsInitializer : MonoBehaviour , IUnityAdsInitializationListener
{
    // Start is called before the first frame update

    [SerializeField] string _androidGameId;
    [SerializeField] string _iOSGameId;
    [SerializeField] bool _testMode = true;
    private string _gameId;

    private RewardedAd _rewardedAd;
    private InterstitialAd _interstitialAd;
    private BannerAd _bannerAd;

    void Awake()
    {
        InitializeAds();
        _rewardedAd = GetComponent<RewardedAd>();
        _interstitialAd = GetComponent<InterstitialAd>();
        _bannerAd = GetComponent<BannerAd>();

    }

    public void InitializeAds()
    {
#if UNITY_IOS
            _gameId = _iOSGameId;
#elif UNITY_ANDROID
        _gameId = _androidGameId;
#elif UNITY_EDITOR
            _gameId = _androidGameId; //Only for testing the functionality in the Editor
#endif
        
        if (!Advertisement.isInitialized && Advertisement.isSupported)
        {
            Advertisement.Initialize(_gameId, _testMode, this);
        }

    }
    public void OnInitializationComplete()
    {
        Debug.Log("Unity Ads initialization complete.");
        _rewardedAd.LoadAd();
        _interstitialAd.LoadAd();
        if(SceneManager.GetActiveScene().name == "MainMenu" || SceneManager.GetActiveScene().name == "LevelSelect")
        {
            _bannerAd.ShowBannerAd();
        }
        if (SceneManager.GetActiveScene().name != "MainMenu" && SceneManager.GetActiveScene().name != "LevelSelect")
        {
            _bannerAd.HideBannerAd();
        }
    }

    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        Debug.Log($"Unity Ads Initialization Failed: {error.ToString()} - {message}");
    }

    // Update is called once per frame
    void Update()
    {

    }
}
#else
using UnityEngine;

// Reklamlar kapali: sahne ve prefab baglantilari bozulmasin diye bos sinif.
public class AdsInitializer : MonoBehaviour
{
}
#endif
