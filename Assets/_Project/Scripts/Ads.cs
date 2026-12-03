using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;

public class Ads : MonoBehaviour
{
    [SerializeField] string rewardedUnitId = "ca-app-pub-3940256099942544/5224354917";
    [SerializeField] string interstitialUnitId = "ca-app-pub-3940256099942544/1033173712";
    [SerializeField] float minSecondsBetweenAds = 180f;

    public static Ads Instance { get; private set; }
    public bool IsReady { get; private set; }
    public bool RewardReady => rewarded != null && rewarded.CanShowAd();

    RewardedAd rewarded;
    InterstitialAd interstitial;
    Action afterInterstitial;
    bool loadingRewarded;
    bool loadingInterstitial;
    float lastAdTime = float.NegativeInfinity;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        MobileAds.Initialize(status => MobileAdsEventExecutor.ExecuteInUpdate(OnInitialized));
    }

    void OnInitialized()
    {
        IsReady = true;
        LoadMissingAds();
    }

    public void LoadMissingAds()
    {
        if (!IsReady) return;

        if (rewarded == null && !loadingRewarded) LoadRewarded();
        if (interstitial == null && !loadingInterstitial) LoadInterstitial();
    }

    void LoadRewarded()
    {
        loadingRewarded = true;
        RewardedAd.Load(rewardedUnitId, new AdRequest(), (ad, error) =>
            MobileAdsEventExecutor.ExecuteInUpdate(() => OnRewardedLoaded(ad, error)));
    }

    void OnRewardedLoaded(RewardedAd ad, LoadAdError error)
    {
        loadingRewarded = false;
        if (error != null || ad == null)
        {
            Debug.LogWarning("Rewarded ad not loaded: " + error);
            return;
        }

        rewarded = ad;
        rewarded.OnAdFullScreenContentClosed += () => MobileAdsEventExecutor.ExecuteInUpdate(ReplaceRewarded);
        rewarded.OnAdFullScreenContentFailed += showError => MobileAdsEventExecutor.ExecuteInUpdate(ReplaceRewarded);
    }

    void ReplaceRewarded()
    {
        if (rewarded != null) rewarded.Destroy();
        rewarded = null;
        LoadMissingAds();
    }

    public void ShowRewarded(Action giveReward)
    {
        if (!RewardReady) return;

        lastAdTime = Time.realtimeSinceStartup;
        rewarded.Show(reward => MobileAdsEventExecutor.ExecuteInUpdate(giveReward));
    }

    void LoadInterstitial()
    {
        loadingInterstitial = true;
        InterstitialAd.Load(interstitialUnitId, new AdRequest(), (ad, error) =>
            MobileAdsEventExecutor.ExecuteInUpdate(() => OnInterstitialLoaded(ad, error)));
    }

    void OnInterstitialLoaded(InterstitialAd ad, LoadAdError error)
    {
        loadingInterstitial = false;
        if (error != null || ad == null)
        {
            Debug.LogWarning("Interstitial ad not loaded: " + error);
            return;
        }

        interstitial = ad;
        interstitial.OnAdFullScreenContentClosed += () => MobileAdsEventExecutor.ExecuteInUpdate(FinishInterstitial);
        interstitial.OnAdFullScreenContentFailed += showError => MobileAdsEventExecutor.ExecuteInUpdate(FinishInterstitial);
    }

    public void ShowInterstitialThen(Action next)
    {
        bool cooledDown = Time.realtimeSinceStartup - lastAdTime >= minSecondsBetweenAds;
        if (!cooledDown || interstitial == null || !interstitial.CanShowAd())
        {
            LoadMissingAds();
            next();
            return;
        }

        lastAdTime = Time.realtimeSinceStartup;
        afterInterstitial = next;
        interstitial.Show();
    }

    void FinishInterstitial()
    {
        if (interstitial != null) interstitial.Destroy();
        interstitial = null;
        LoadMissingAds();

        Action next = afterInterstitial;
        afterInterstitial = null;
        next?.Invoke();
    }
}
