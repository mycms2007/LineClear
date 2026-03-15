using UnityEngine;
using UnityEngine.UI;

public class SkipAdStartButton : MonoBehaviour
{
    private Button button;

    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnButtonClick);
    }

    void OnButtonClick()
    {
        GameOverManager gameOverManager = FindObjectOfType<GameOverManager>();
        if (gameOverManager != null)
            gameOverManager.ClosePurchasedPanelAndApplyBonus();
    }
}