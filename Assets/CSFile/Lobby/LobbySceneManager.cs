using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class LobbySceneManager : MonoBehaviour
{
    public float fadeInDuration = 1.5f;
    public float expAnimationDuration = 5f;

    [Header("경험치 애니메이션 UI")]
    public TextMeshProUGUI earnedExpText;

    [Header("페이드인 UI")]
    public Image blackPanel;

    void Awake()
    {
        if (PlayerManager.Instance != null)
            PlayerManager.Instance.StopDialogueLoop();

        // LevelUpEffectManager UI 재연결 (Start보다 먼저)
        if (LevelUpEffectManager.Instance != null)
        {
            GameObject panelsObj = GameObject.Find("Panels");
            if (panelsObj != null)
            {
                Transform levelUpTransform = panelsObj.transform.Find("LevelUp");
                Transform evolutionTransform = panelsObj.transform.Find("Evolution");

                if (levelUpTransform != null)
                    LevelUpEffectManager.Instance.levelUpUI = levelUpTransform.gameObject;

                if (evolutionTransform != null)
                    LevelUpEffectManager.Instance.evolutionUI = evolutionTransform.gameObject;
            }
        }

        // Pending EXP가 있을 때만 시작 상태 설정
        if (PlayerManager.Instance != null && PlayerManager.Instance.GetPendingExp() > 0)
        {
            int earnedExp = PlayerManager.Instance.GetPendingExp();
            int targetLevel = PlayerManager.Instance.currentLevel;
            int targetExp = PlayerManager.Instance.currentExp;

            int startExp = targetExp - earnedExp;
            int startLevel = targetLevel;

            if (startExp < 0)
            {
                startLevel = targetLevel - 1;
                if (startLevel < 1) startLevel = 1;

                int prevMaxExp = PlayerManager.Instance.GetRequiredExpForLevel(startLevel);
                startExp = prevMaxExp + startExp;
            }

            // 경험치 바를 시작 경험치로 설정
            GameObject fillObj = GameObject.Find("Fill");
            if (fillObj != null)
            {
                Image fill = fillObj.GetComponent<Image>();
                if (fill != null)
                {
                    UnityEngine.UI.Slider slider = fill.GetComponentInParent<UnityEngine.UI.Slider>();
                    if (slider != null)
                    {
                        int maxExp = PlayerManager.Instance.GetRequiredExpForLevel(startLevel);
                        slider.maxValue = 100f;
                        slider.value = ((float)startExp / maxExp) * 100f;
                    }
                }
            }

            GameObject characterImageObj = GameObject.Find("CharacterImage");
            if (characterImageObj != null)
            {
                Image characterImage = characterImageObj.GetComponent<Image>();
                if (characterImage != null)
                {
                    int spriteIndex = PlayerManager.Instance.GetSpriteIndexForLevel(startLevel);
                    bool isMale = PlayerManager.Instance.isMale;
                    UnityEngine.Sprite[] sprites = isMale ?
                        PlayerManager.Instance.maleCharacterSprites :
                        PlayerManager.Instance.femaleCharacterSprites;

                    if (spriteIndex < sprites.Length)
                        characterImage.sprite = sprites[spriteIndex];
                }
            }

            GameObject levelTextObj = GameObject.Find("accountLev");
            if (levelTextObj != null)
            {
                TextMeshProUGUI levelText = levelTextObj.GetComponent<TextMeshProUGUI>();
                if (levelText != null)
                    levelText.text = startLevel.ToString();
            }
        }
    }

    void Start()
    {
        if (blackPanel != null)
        {
            blackPanel.gameObject.SetActive(true);
            blackPanel.color = Color.black;
        }

        if (PlayerManager.Instance != null)
        {
            GameObject characterImageObj = GameObject.Find("CharacterImage");
            GameObject fillObj = GameObject.Find("Fill");
            GameObject levelTextObj = GameObject.Find("accountLev");

            if (characterImageObj != null)
                PlayerManager.Instance.characterImage = characterImageObj.GetComponent<Image>();
            if (fillObj != null)
                PlayerManager.Instance.expBarFill = fillObj.GetComponent<Image>();
            if (levelTextObj != null)
                PlayerManager.Instance.levelText = levelTextObj.GetComponent<TextMeshProUGUI>();

            if (PlayerManager.Instance.GetPendingExp() <= 0)
                PlayerManager.Instance.UpdateUIOnly();
            else
                PlayerManager.Instance.FindUIReferences();
        }

        if (DailyScoreManager.Instance != null)
            DailyScoreManager.Instance.RefreshUI();

        if (PlayerManager.Instance != null && PlayerManager.Instance.GetPendingExp() > 0)
            StartCoroutine(AnimateExpGainAndStartDialogue());
        else
            StartCoroutine(WaitForFadeInAndStartDialogue());

        StartCoroutine(InitializeLobby());
    }

    IEnumerator InitializeLobby()
    {
        if (blackPanel != null)
            yield return StartCoroutine(FadeInCoroutine());
        else
            yield return new WaitForSeconds(fadeInDuration);
    }

    IEnumerator AnimateExpGainAndStartDialogue()
    {
        yield return StartCoroutine(AnimateExpGain());

        if (PlayerManager.Instance != null)
            PlayerManager.Instance.UpdateUI();

        if (PlayerManager.Instance != null)
            PlayerManager.Instance.StartDialogueLoop();

        if (PlayerManager.Instance != null &&
            LevelUpEffectManager.Instance != null &&
            LevelUpEffectManager.Instance.levelUpUI != null)
        {
            PlayerManager.Instance.ShowPendingLevelUpEffects();
        }
    }

    IEnumerator WaitForFadeInAndStartDialogue()
    {
        yield return new WaitForSeconds(fadeInDuration);

        if (PlayerManager.Instance != null)
            PlayerManager.Instance.StartDialogueLoop();
    }

    IEnumerator FadeInCoroutine()
    {
        float elapsed = 0f;

        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = 1f - (elapsed / fadeInDuration);
            blackPanel.color = new Color(0, 0, 0, alpha);
            yield return null;
        }

        blackPanel.color = new Color(0, 0, 0, 0);
        blackPanel.gameObject.SetActive(false);
    }

    IEnumerator AnimateExpGain()
    {
        int earnedExp = PlayerManager.Instance.GetPendingExp();

        if (earnedExp <= 0)
            yield break;

        if (earnedExpText != null)
        {
            earnedExpText.gameObject.SetActive(true);
            earnedExpText.text = $"+{earnedExp} EXP";
        }

        int targetLevel = PlayerManager.Instance.currentLevel;
        int targetExp = PlayerManager.Instance.currentExp;

        int startLevel = targetLevel;
        int startExp = targetExp - earnedExp;

        if (startExp < 0)
        {
            startLevel = targetLevel - 1;
            if (startLevel < 1) startLevel = 1;

            int prevMaxExp = PlayerManager.Instance.GetRequiredExpForLevel(startLevel);
            startExp = prevMaxExp + startExp;
        }

        Image expBarFill = PlayerManager.Instance.expBarFill;
        TextMeshProUGUI levelText = PlayerManager.Instance.levelText;
        Image characterImage = PlayerManager.Instance.characterImage;

        if (expBarFill == null)
            yield break;

        UnityEngine.UI.Slider slider = expBarFill.GetComponentInParent<UnityEngine.UI.Slider>();
        if (slider != null)
            slider.maxValue = 100f;

        if (levelText != null)
            levelText.text = startLevel.ToString();

        if (characterImage != null && startLevel != targetLevel)
        {
            int spriteIndex = PlayerManager.Instance.GetSpriteIndexForLevel(startLevel);
            bool isMale = PlayerManager.Instance.isMale;
            UnityEngine.Sprite[] sprites = isMale ?
                PlayerManager.Instance.maleCharacterSprites :
                PlayerManager.Instance.femaleCharacterSprites;

            if (spriteIndex < sprites.Length)
                characterImage.sprite = sprites[spriteIndex];
        }

        yield return new WaitForSeconds(0.3f);

        float elapsed = 0f;
        int currentLevel = startLevel;
        float currentExpFloat = startExp;

        while (elapsed < expAnimationDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / expAnimationDuration;

            float totalExpGained = earnedExp * t;
            currentExpFloat = startExp + totalExpGained;
            currentLevel = startLevel;

            while (currentExpFloat >= PlayerManager.Instance.GetRequiredExpForLevel(currentLevel))
            {
                int maxExp = PlayerManager.Instance.GetRequiredExpForLevel(currentLevel);
                currentExpFloat -= maxExp;
                currentLevel++;

                if (levelText != null)
                    levelText.text = currentLevel.ToString();

                if (characterImage != null)
                {
                    int spriteIndex = PlayerManager.Instance.GetSpriteIndexForLevel(currentLevel);
                    bool isMale = PlayerManager.Instance.isMale;
                    UnityEngine.Sprite[] sprites = isMale ?
                        PlayerManager.Instance.maleCharacterSprites :
                        PlayerManager.Instance.femaleCharacterSprites;

                    if (spriteIndex < sprites.Length)
                        characterImage.sprite = sprites[spriteIndex];
                }
            }

            int currentMaxExp = PlayerManager.Instance.GetRequiredExpForLevel(currentLevel);
            float currentPercent = (currentExpFloat / currentMaxExp) * 100f;

            if (slider != null)
                slider.value = currentPercent;

            yield return null;
        }

        int finalMaxExp = PlayerManager.Instance.GetRequiredExpForLevel(targetLevel);
        float finalPercent = ((float)targetExp / finalMaxExp) * 100f;

        if (slider != null)
            slider.value = finalPercent;

        if (levelText != null)
            levelText.text = targetLevel.ToString();

        if (earnedExpText != null)
        {
            yield return new WaitForSeconds(0.5f);
            earnedExpText.gameObject.SetActive(false);
        }

        PlayerManager.Instance.ClearPendingExp();
    }
}