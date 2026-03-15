using UnityEngine;

public class HowtoPlayDimHandler : MonoBehaviour
{
    [SerializeField] private GameObject dimBackground;

    void OnDisable()
    {
        if (dimBackground != null)
            dimBackground.SetActive(false);
    }
}