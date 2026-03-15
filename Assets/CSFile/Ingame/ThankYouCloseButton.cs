using UnityEngine;
using UnityEngine.UI;

public class ThankYouCloseButton : MonoBehaviour
{
    private Button button;

    void Awake()
    {
        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(OnClick);
        }
    }

    void OnClick()
    {

        if (GameManager.Instance != null && GameManager.Instance.gameOverManager != null)
        {
            GameManager.Instance.gameOverManager.OnThankYouConfirmClick();
        }
    }
}