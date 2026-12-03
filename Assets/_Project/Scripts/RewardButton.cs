using UnityEngine;
using UnityEngine.UI;

public class RewardButton : MonoBehaviour
{
    [SerializeField] Button button;
    [SerializeField] Lives lives;
    [SerializeField] int rewardFlames = 1;

    void OnEnable()
    {
        button.onClick.AddListener(ShowAd);
        Ads.Instance.LoadMissingAds();
        Refresh();
    }

    void OnDisable()
    {
        button.onClick.RemoveListener(ShowAd);
    }

    void Update()
    {
        Refresh();
    }

    void Refresh()
    {
        button.gameObject.SetActive(Ads.Instance.RewardReady && !lives.IsFull);
    }

    void ShowAd()
    {
        Ads.Instance.ShowRewarded(GiveReward);
    }

    void GiveReward()
    {
        lives.Heal(rewardFlames);
        SaveSystem.Save();
    }
}
