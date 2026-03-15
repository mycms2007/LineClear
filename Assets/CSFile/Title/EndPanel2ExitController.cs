using UnityEngine;
using System.Collections;

public class EndPanel2ExitController : MonoBehaviour
{
    public float waitTime = 2f;
    public float closeAnimTime = 0.5f;

    HowtoPlayCloseAnimation anim;

    void Awake()
    {
        anim = GetComponent<HowtoPlayCloseAnimation>();
    }

    void OnEnable()
    {
        StartCoroutine(Flow());
    }

    IEnumerator Flow()
    {
        // ⭐ 한 프레임 대기 (Open 애니메이션 보장)
        yield return null;

        // ⭐ n초 대기
        yield return new WaitForSecondsRealtime(waitTime);

        // 닫힘 애니메이션
        if (anim != null)
        {
            anim.CloseWithAnimation();
            yield return new WaitForSecondsRealtime(closeAnimTime);
        }

        // 종료 판정
#if UNITY_EDITOR
        Debug.Log("🛑 EndPanel2 종료 (에디터)");
#else
        Application.Quit();
#endif
    }
}
