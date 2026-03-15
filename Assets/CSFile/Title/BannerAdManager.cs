using UnityEngine;
using GoogleMobileAds.Api;

public class BannerAdManager : MonoBehaviour
{
    private BannerView bannerView;
    private string adUnitId = "ca-app-pub-4581836492520243/9250948560";

    void Start()
    {
        MobileAds.Initialize(initStatus =>
        {
            LoadBannerAd();
        });
    }

    void LoadBannerAd()
    {
        if (bannerView != null)
        {
            bannerView.Destroy();
            bannerView = null;
        }

        AdSize adSize = AdSize.Banner;
        bannerView = new BannerView(adUnitId, adSize, AdPosition.Top);

        bannerView.OnBannerAdLoaded += () => { };
        bannerView.OnBannerAdLoadFailed += (LoadAdError error) => { };

        AdRequest request = new AdRequest();
        bannerView.LoadAd(request);
    }

    void OnDestroy()
    {
        if (bannerView != null)
        {
            bannerView.Destroy();
        }
    }
}