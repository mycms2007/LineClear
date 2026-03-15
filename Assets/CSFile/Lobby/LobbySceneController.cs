using UnityEngine;
using UnityEngine.SceneManagement;

public class LobbySceneController : MonoBehaviour
{
    void Start()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        if (currentScene == "LobbyScene")
        {
            CleanupOldCanvases();

            if (BGMManager.Instance != null)
                BGMManager.Instance.PlayLobbyBGM();
        }
    }

    void CleanupOldCanvases()
    {
        Canvas[] allCanvases = FindObjectsOfType<Canvas>(true);
        foreach (Canvas canvas in allCanvases)
        {
            // 로비씬 소속 캔버스는 건드리지 않음
            if (canvas.gameObject.scene.name == "LobbyScene")
                continue;

            // Ripple_Canvas는 보호
            if (canvas.name == "Ripple_Canvas")
                continue;

            if (canvas.gameObject.scene.name == "DontDestroyOnLoad" ||
                string.IsNullOrEmpty(canvas.gameObject.scene.name))
            {
                Destroy(canvas.gameObject);
            }
        }
    }
}