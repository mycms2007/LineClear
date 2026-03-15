using UnityEngine;
using GoogleMobileAds.Api;
using System.Collections;

public class AdManager : MonoBehaviour
{
    public static AdManager Instance;
    private RewardedAd rewardedAd;
    private string adUnitId = "ca-app-pub-4581836492520243/2688540211";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        MobileAds.Initialize(initStatus =>
        {
            LoadRewardedAd();
        });
    }

    public void LoadRewardedAd()
    {
        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        var adRequest = new AdRequest();
        RewardedAd.Load(adUnitId, adRequest, (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                return;
            }
            rewardedAd = ad;
            RegisterAdEvents(rewardedAd);
        });
    }

    private void RegisterAdEvents(RewardedAd ad)
    {
        ad.OnAdFullScreenContentClosed += () =>
        {
            LoadRewardedAd();
        };
        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            LoadRewardedAd();
        };
    }

    public void ShowRewardedAd(System.Action onAdWatched)
    {
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show((Reward reward) =>
            {
                onAdWatched?.Invoke();
            });
        }
        else
        {
            onAdWatched?.Invoke();
        }
    }

    public bool IsAdReady()
    {
        return rewardedAd != null && rewardedAd.CanShowAd();
    }
}