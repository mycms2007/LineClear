using UnityEngine;
using UnityEngine.UI;

public class GenderButton : MonoBehaviour
{
    public bool isMaleButton = true;

    private Button button;

    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        PlayerManager.Instance.SetGender(isMaleButton);
    }
}