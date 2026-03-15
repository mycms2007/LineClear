using UnityEngine;
using System.Collections;

public class EndPanel1AcceptController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject endPanel1;
    public GameObject endPanel2;

    [Header("Animation Times")]
    public float endPanel1CloseTime = 0.5f;
    public float endPanel2OpenTime = 0.5f;
    public float endPanel2WaitTime = 2f;
    public float endPanel2CloseTime = 0.5f;

    bool isProcessing = false;

    public void OnAccept()
    {
        if (isProcessing) return;
        isProcessing = true;

        var endManager = EndManager.Instance;
        if (endManager != null)
        {
            endManager.StartCoroutine(ExitFlow());
        }
        else
        {
            StartCoroutine(ExitFlow());
        }
    }

    IEnumerator ExitFlow()
    {
        // 1. EndPanel1 닫기
        if (endPanel1 != null)
        {
            var anim1 = endPanel1.GetComponent<HowtoPlayCloseAnimation>();
            if (anim1 != null)
            {
                anim1.CloseWithAnimation();
                yield return new WaitForSecondsRealtime(endPanel1CloseTime);
            }
            endPanel1.SetActive(false);
        }

        // 2. EndPanel2 열기
        if (endPanel2 != null)
        {
            var anim2 = endPanel2.GetComponent<HowtoPlayCloseAnimation>();
            var rect2 = endPanel2.GetComponent<RectTransform>();
            var cg2 = endPanel2.GetComponent<CanvasGroup>();

            if (rect2 != null) rect2.localScale = new Vector3(0.9f, 0.9f, 1f);
            if (cg2 != null)
            {
                cg2.alpha = 0f;
                cg2.interactable = true;
                cg2.blocksRaycasts = true;
            }

            endPanel2.SetActive(true);

            if (anim2 != null)
            {
                anim2.OpenWithAnimation();
                yield return new WaitForSecondsRealtime(endPanel2OpenTime);
            }
            else
            {
                if (cg2 != null) cg2.alpha = 1f;
                if (rect2 != null) rect2.localScale = Vector3.one;
            }

            yield return new WaitForSecondsRealtime(endPanel2WaitTime);

            if (anim2 != null)
            {
                anim2.CloseWithAnimation();
                yield return new WaitForSecondsRealtime(endPanel2CloseTime);
            }
            else
            {
                if (cg2 != null) cg2.alpha = 0f;
            }

            endPanel2.SetActive(false);
        }

        // 3. 종료
        var exitSettings = ExitSettings.Instance;
        if (exitSettings != null && exitSettings.developerMode)
        {
            // 개발자 모드 - 실제 종료 안 함
        }
        else
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}