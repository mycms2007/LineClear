using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class EndManager : MonoBehaviour
{
    public static EndManager Instance;

    PanelManager currentPanelManager;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void AutoCreate()
    {
        if (FindObjectOfType<EndManager>() != null)
            return;

        var go = new GameObject("[Auto] EndManager");
        go.AddComponent<EndManager>();
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        FindPanelManager();
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FindPanelManager();
    }

    void FindPanelManager()
    {
        currentPanelManager = FindObjectOfType<PanelManager>(true);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            HandleEsc();
    }

    void HandleEsc()
    {
        if (currentPanelManager == null)
            FindPanelManager();

        if (currentPanelManager == null)
            return;

        // 게임오버 패널이 떠 있으면 ESC 차단
        if (IsGameOverPanelActive())
            return;

        if (currentPanelManager.HasOpenClosablePanels())
        {
            currentPanelManager.CloseAllClosablePanels();
            return;
        }

        if (currentPanelManager.IsEndPanelOpen())
        {
            currentPanelManager.CloseEndPanel();
            return;
        }

        currentPanelManager.OpenEndPanel();
    }

    bool IsGameOverPanelActive()
    {
        var gameOverManager = FindObjectOfType<GameOverManager>();
        if (gameOverManager == null) return false;

        if (gameOverManager.firstGameOverPanel != null && gameOverManager.firstGameOverPanel.activeSelf)
            return true;
        if (gameOverManager.secondGameOverPanel != null && gameOverManager.secondGameOverPanel.activeSelf)
            return true;
        if (gameOverManager.purchasedGameOverPanel != null && gameOverManager.purchasedGameOverPanel.activeSelf)
            return true;
        if (gameOverManager.purchasedSecondGameOverPanel != null && gameOverManager.purchasedSecondGameOverPanel.activeSelf)
            return true;
        if (gameOverManager.thankYouPanel != null && gameOverManager.thankYouPanel.activeSelf)
            return true;

        return false;
    }
}