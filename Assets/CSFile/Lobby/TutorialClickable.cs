using UnityEngine;
using UnityEngine.EventSystems;

public class TutorialClickable : MonoBehaviour, IPointerClickHandler
{
    public TutorialManager tutorialManager;

    public void OnPointerClick(PointerEventData eventData)
    {
        tutorialManager.NextPanel();
    }
}