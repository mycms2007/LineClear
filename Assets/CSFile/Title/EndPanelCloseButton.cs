using UnityEngine;

public class EndPanelCloseButton : MonoBehaviour
{
    PanelManager panelManager;

    void Awake()
    {
        panelManager = FindObjectOfType<PanelManager>(true);
    }

    public void OnClickClose()
    {
        if (panelManager == null)
            panelManager = FindObjectOfType<PanelManager>(true);

        if (panelManager != null)
            panelManager.CloseEndPanel();
    }
}
