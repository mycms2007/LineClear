using UnityEngine;
using UnityEngine.SceneManagement;

public class GoToMainButton : MonoBehaviour
{
    public void GoToMain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LobbyScene");
    }
}