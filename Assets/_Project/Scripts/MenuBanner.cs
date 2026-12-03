using System.Collections;
using GoogleMobileAds.Api;
using UnityEngine;

public class MenuBanner : MonoBehaviour
{
    [SerializeField] string bannerUnitId = "ca-app-pub-3940256099942544/6300978111";
    [SerializeField] AdPosition position = AdPosition.Bottom;

    BannerView banner;

    IEnumerator Start()
    {
        yield return new WaitUntil(() => Ads.Instance != null && Ads.Instance.IsReady);

        banner = new BannerView(bannerUnitId, AdSize.Banner, position);
        banner.LoadAd(new AdRequest());
    }

    void OnDestroy()
    {
        if (banner != null) banner.Destroy();
    }
}
