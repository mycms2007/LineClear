using UnityEngine;

public class WatchAdButton : MonoBehaviour
{
    public void OnWatchAdClick()
    {
        if (AdManager.Instance != null)
            AdManager.Instance.ShowRewardedAd(OnAdComplete);
        else
            OnAdComplete();
    }

    private void OnAdComplete()
    {
        GameManager.Instance.gameOverManager.CloseFirstPanelAndApplyBonus();
    }
}