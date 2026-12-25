using UnityEngine;
using ChartboostSDK;
using System;
using GoogleMobileAds.Api;
using System.Collections.Generic;
using System.Collections;

public class AdsScript : MonoBehaviour {

    //Chartboost
    private static bool isChartboostLoaded;

   //Admob
    InterstitialAd AdMobInterstitial;
    BannerView bannerView;
    [Header("IOS ID's")]
    public string chartboostIdiOS;
    public string chartboostSecretiOS;
    public string admobInterstialIDiOS;
    public string admobbanneriOS;
    [Header("Android ID's")]
    public string chartboostIdAndroid;
    public string chartboostSecretAndroid;
    public string admobInterstialIDAndroid;
    public string admobbannerAndroid;

    public bool containRewardedVideoAds = false;
    //Singelton Pattern
    public static AdsScript instance;

    private void Initialize()
    {

#if UNITY_IPHONE
        if(admobInterstialIDiOS!=null)
        {
            RequestAdMobInterstitial();
        }
         if (admobbanneriOS != null)
        {
            RequestAdMobBanner();
        }
            if (chartboostIdiOS != null && chartboostSecretiOS != null)
        {
            ChartboostSDK.CBSettings.setAppId(chartboostIdiOS, chartboostSecretiOS);
            Chartboost.setAutoCacheAds(true);
            Chartboost.cacheInterstitial(CBLocation.Default);
            if (containRewardedVideoAds) {
                Chartboost.cacheRewardedVideo(CBLocation.Default);
            }
        }
#elif UNITY_ANDROID

        if (admobInterstialIDAndroid != null)
        {
            RequestAdMobInterstitial();
        }
        if (admobbannerAndroid!=null) {
            RequestAdMobBanner();
        }
       
        if (chartboostIdAndroid != null && chartboostSecretAndroid != null)
        {
            ChartboostSDK.CBSettings.setAppId(chartboostIdAndroid, chartboostSecretAndroid);
            Chartboost.setAutoCacheAds(true);
            Chartboost.cacheInterstitial(CBLocation.Default);
            if (containRewardedVideoAds) {
                Chartboost.cacheRewardedVideo(CBLocation.Default);
            }
        }
        #endif
        
    }

    public void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);

        }
       
    }

    private void Start()
    {
        Initialize();
    }
   
    private void OnEnable()
    {
        SetupChartboostDelegates();
    }

    private void OnDisable()
    {
       DeattachChartboostDelegates();
    }
    
    public void ShowBanner()
    {
        if (bannerView != null)
        {
            bannerView.Show();
        }
        else
        {
            RequestAdMobBanner();
        }
    }
    public void HideBanner()
    {
        if (bannerView != null)
        {
            bannerView.Hide();
        }
    }
    public void ShowInterstitialAd(float timeDelay=2f) {

        Debug.Log("iNTERSTTITAL Called");
        StartCoroutine(ShowInterstitialAfterDelay(timeDelay));

    }

    IEnumerator ShowInterstitialAfterDelay(float timeDelay) {

        yield return new WaitForSeconds(timeDelay);

        if (AdMobInterstitial.IsLoaded())
        {
            AdMobInterstitial.Show();

            Debug.Log("Loading Admob");
        }
        else if (Chartboost.hasInterstitial(CBLocation.Default))
        {

            Chartboost.showInterstitial(CBLocation.Default);


            RequestAdMobInterstitial();
        }
        else
        {
            RequestAdMobInterstitial();
        }
    }
   

    //********************//
    //   Chartboost Code
    //********************//
    void SetupChartboostDelegates() {
        Chartboost.didDismissInterstitial += didDismissInterstitial;
        Chartboost.didCacheInterstitial += didCacheInterstitial;
        Chartboost.didFailToLoadInterstitial += didFailToLoadInterstitial;
    }

    void DeattachChartboostDelegates() {
        Chartboost.didDismissInterstitial -= didDismissInterstitial;
        Chartboost.didCacheInterstitial -= didCacheInterstitial;
        Chartboost.didFailToLoadInterstitial -= didFailToLoadInterstitial;
    }

    void didDismissInterstitial(CBLocation location) {
    }

    void didCacheInterstitial(CBLocation location)
    {
    }

    void didFailToLoadInterstitial(CBLocation location, CBImpressionError error)
    {
    }


    /***************/
    //ADMOB Code
    /***************/

    private void RequestAdMobInterstitial()
    {
#if UNITY_ANDROID
        string adUnitId = admobInterstialIDAndroid;
#elif UNITY_IPHONE
		string adUnitId = admobInterstialIDiOS;
#else
		string adUnitId = "unexpected_platform";
#endif

        // Create an interstitial.
        AdMobInterstitial = new InterstitialAd(adUnitId);
        // Register for ad events.
        AdMobInterstitial.OnAdFailedToLoad += HandleInterstitialFailedToLoad;
        AdMobInterstitial.OnAdOpening += HandleInterstitialOpened;
        AdMobInterstitial.OnAdClosed += HandleInterstitialClosed;
        // Load an interstitial ad.
        AdMobInterstitial.LoadAd(createAdRequest());
    }
    public void RequestAdMobBanner()
    {
        #if UNITY_ANDROID
                string bannerID = admobbannerAndroid;
        #elif UNITY_IPHONE
		                  string bannerID = admobbanneriOS;
        #else
		                        string bannerID = "unexpected_platform";
        #endif

        // Create a 320x50 banner at the top of the screen.
        bannerView = new BannerView(bannerID, AdSize.SmartBanner, AdPosition.Bottom);
        // Register for ad events.
        bannerView.OnAdLoaded += HandleBannerAdLoaded;
        bannerView.OnAdFailedToLoad += HandleBannerAdFailedToLoad;
        // Load a banner ad.
        bannerView.LoadAd(createAdRequest());
    }

    // Returns an ad request with custom ad targeting.
    private AdRequest createAdRequest()
    {
        return new AdRequest.Builder()
            .Build();

    }
    public void ShowAdMob()
    {
        if (AdMobInterstitial.IsLoaded())
        {
            AdMobInterstitial.Show();
        }
    }

    //ADMOB INTERSTITIAL CALL BACKS

    public void HandleInterstitialFailedToLoad(object sender, AdFailedToLoadEventArgs args)
    {
        print("HandleInterstitialFailedToLoad event received with message: " + args.Message);
    }

    public void HandleInterstitialOpened(object sender, EventArgs args)
    {
        print("HandleInterstitialOpened event received");
    }

    public void HandleInterstitialClosed(object sender, EventArgs args)
    {
        print("HandleInterstitialClosed event received");

    }

    //ADMob Banner Call Back
    public void HandleBannerAdLoaded(object sender, EventArgs args)
    {

        Debug.Log("HandleBannerAdLoaded event received.");
    }

    public void HandleBannerAdFailedToLoad(object sender, AdFailedToLoadEventArgs args)
    {
            Debug.Log("HandleBannerAdFailedToLoad event received with message: " + args.Message);
    }
}
