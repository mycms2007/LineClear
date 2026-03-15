using UnityEngine;

public class TestReturnToLobby : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (GameManager.Instance != null)
                GameManager.Instance.ReturnToLobby();
        }

        if (Input.GetMouseButtonDown(1))
        {
            if (GameManager.Instance != null)
                GameManager.Instance.ReturnToLobby();
        }
    }
}