using UnityEngine;

public class ExitSettings : MonoBehaviour
{
    public static ExitSettings Instance;

    [Header("개발자 옵션")]
    [Tooltip("켜져 있으면 게임 종료를 실제로 하지 않습니다")]
    public bool developerMode = true;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
