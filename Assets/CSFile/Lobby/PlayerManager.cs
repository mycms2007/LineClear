using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance;

    [Header("UI 요소")]
    public Image characterImage;
    public Image expBarFill;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI dialogueText;

    [Header("남자 캐릭터 스프라이트 (5단계 진화)")]
    public Sprite[] maleCharacterSprites;

    [Header("여자 캐릭터 스프라이트 (5단계 진화)")]
    public Sprite[] femaleCharacterSprites;

    [Header("대사 (레벨별)")]
    public string[] level1_5Dialogues;
    public string[] level6_10Dialogues;
    public string[] level11_15Dialogues;
    public string[] level16_20Dialogues;
    public string[] level21_30Dialogues;

    [Header("타이핑 효과")]
    public float typingSpeed = 0.05f;
    public float dialogueChangeInterval = 7f;

    [Header("개발자 모드")]
    public bool devMode = false;
    public int devLevel = 1;
    public int devExp = 0;

    [Header("사운드 설정")]
    public float sfxVolume = 1f;
    public float bgmVolume = 1f;

    public int currentLevel;
    public int currentExp;
    private int maxExp;
    private const int MAX_LEVEL = 30;
    private Coroutine typingCoroutine;
    private Coroutine dialogueLoopCoroutine;
    public bool isMale = true;
    private string lastDialogue = "";
    private bool isDialogueLoopRunning = false;

    private bool shouldShowLevelUpEffect = false;
    private bool shouldShowEvolutionEffect = false;
    private bool shouldShowEndLevelEffect = false;

    public bool hasRemovedAds = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        LoadPlayerData();
        UpdateUI();
        StartDialogueLoop();
    }

    [ContextMenu("Reset All PlayerPrefs")]
    void ResetPlayerPrefs()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        LoadPlayerData();
        UpdateUI();
    }

    void LoadPlayerData()
    {
        if (devMode)
        {
            currentLevel = Mathf.Clamp(devLevel, 1, MAX_LEVEL);
            currentExp = devExp;
        }
        else
        {
            currentLevel = PlayerPrefs.GetInt("PlayerLevel", 1);
            currentExp = PlayerPrefs.GetInt("PlayerExp", 0);
            isMale = PlayerPrefs.GetInt("IsMale", 1) == 1;
            hasRemovedAds = PlayerPrefs.GetInt("HasRemovedAds", 0) == 1;
            sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
            bgmVolume = PlayerPrefs.GetFloat("BGMVolume", 1f);
        }

        maxExp = GetRequiredExpForLevel(currentLevel);

        if (SFXManager.Instance != null)
            SFXManager.Instance.SetMasterVolume(sfxVolume);

        if (BGMManager.Instance != null)
            BGMManager.Instance.SetMasterVolume(bgmVolume);
    }

    void SavePlayerData()
    {
        if (!devMode)
        {
            PlayerPrefs.SetInt("PlayerLevel", currentLevel);
            PlayerPrefs.SetInt("PlayerExp", currentExp);
            PlayerPrefs.SetInt("IsMale", isMale ? 1 : 0);
            PlayerPrefs.SetInt("HasRemovedAds", hasRemovedAds ? 1 : 0);
            PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
            PlayerPrefs.SetFloat("BGMVolume", bgmVolume);
            PlayerPrefs.Save();
        }
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (SFXManager.Instance != null)
            SFXManager.Instance.SetMasterVolume(sfxVolume);
        SavePlayerData();
    }

    public void SetBGMVolume(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);
        if (BGMManager.Instance != null)
            BGMManager.Instance.SetMasterVolume(bgmVolume);
        SavePlayerData();
    }

    public int GetRequiredExpForLevel(int level)
    {
        if (level == 1) return 15;
        if (level == 2) return 25;
        if (level == 3) return 35;
        if (level == 4) return 45;
        if (level == 5) return 55;
        if (level == 6) return 70;
        if (level == 7) return 80;
        if (level == 8) return 90;
        if (level == 9) return 100;
        if (level == 10) return 110;
        if (level == 11) return 130;
        if (level == 12) return 150;
        if (level == 13) return 170;
        if (level == 14) return 190;
        if (level == 15) return 210;
        if (level == 16) return 250;
        if (level == 17) return 280;
        if (level == 18) return 310;
        if (level == 19) return 340;
        if (level == 20) return 370;
        if (level == 21) return 500;
        if (level == 22) return 550;
        if (level == 23) return 600;
        if (level == 24) return 650;
        if (level == 25) return 800;
        if (level == 26) return 900;
        if (level == 27) return 1000;
        if (level == 28) return 1100;
        if (level == 29) return 1200;
        return 1200;
    }

    public int CalculateExpFromScore(int score, float playTimeSeconds)
    {
        if (score == 0) return 0;

        int earnedExp = 0;
        int scoreExp = score / 1000;

        if (currentLevel >= 1 && currentLevel <= 20)
            earnedExp = Mathf.Max(15, 15 + scoreExp);
        else if (currentLevel >= 21 && currentLevel <= 25)
            earnedExp = 30 + scoreExp;
        else if (currentLevel >= 26 && currentLevel <= 30)
            earnedExp = 50 + scoreExp;

        return earnedExp;
    }

    private int pendingExpToAdd = 0;

    public void AddExpFromGame(int finalScore, float playTimeSeconds)
    {
        if (currentLevel >= MAX_LEVEL)
        {
            pendingExpToAdd = 0;
            return;
        }

        int earnedExp = CalculateExpFromScore(finalScore, playTimeSeconds);
        pendingExpToAdd = earnedExp;
        AddExpSilent(earnedExp);
    }

    public int GetPendingExp() => pendingExpToAdd;

    public void ClearPendingExp() => pendingExpToAdd = 0;

    void AddExpSilent(int amount)
    {
        if (currentLevel >= MAX_LEVEL)
        {
            pendingExpToAdd = 0;
            return;
        }

        currentExp += amount;
        bool hasLeveledUp = false;
        bool hasEvolved = false;
        bool hasReachedMaxLevel = false;

        while (currentExp >= maxExp && currentLevel < MAX_LEVEL)
        {
            currentExp -= maxExp;
            currentLevel++;
            maxExp = GetRequiredExpForLevel(currentLevel);
            hasLeveledUp = true;

            if (currentLevel >= MAX_LEVEL)
            {
                currentLevel = MAX_LEVEL;
                currentExp = 0;
                maxExp = GetRequiredExpForLevel(MAX_LEVEL);
                hasReachedMaxLevel = true;
            }
            else if (currentLevel == 6 || currentLevel == 11 || currentLevel == 16 || currentLevel == 21)
            {
                hasEvolved = true;
            }
        }

        SavePlayerData();
        lastDialogue = "";

        if (hasLeveledUp)
        {
            if (hasReachedMaxLevel)
                shouldShowEndLevelEffect = true;
            else if (hasEvolved)
                shouldShowEvolutionEffect = true;
            else
                shouldShowLevelUpEffect = true;
        }
    }

    public void ShowPendingLevelUpEffects()
    {
        if (shouldShowEndLevelEffect)
        {
            shouldShowEndLevelEffect = false;
            if (LevelUpEffectManager.Instance != null)
                LevelUpEffectManager.Instance.ShowEndLevelEffect();
        }
        else if (shouldShowEvolutionEffect)
        {
            shouldShowEvolutionEffect = false;
            if (LevelUpEffectManager.Instance != null)
                LevelUpEffectManager.Instance.ShowEvolutionEffect();
        }
        else if (shouldShowLevelUpEffect)
        {
            shouldShowLevelUpEffect = false;
            if (LevelUpEffectManager.Instance != null)
                LevelUpEffectManager.Instance.ShowLevelUpEffect();
        }
    }

    public void AddExp(int amount)
    {
        if (currentLevel >= MAX_LEVEL) return;

        currentExp += amount;
        bool hasLeveledUp = false;
        bool hasEvolved = false;
        bool hasReachedMaxLevel = false;

        while (currentExp >= maxExp && currentLevel < MAX_LEVEL)
        {
            currentExp -= maxExp;
            currentLevel++;
            maxExp = GetRequiredExpForLevel(currentLevel);
            hasLeveledUp = true;

            if (currentLevel >= MAX_LEVEL)
            {
                currentLevel = MAX_LEVEL;
                currentExp = 0;
                maxExp = GetRequiredExpForLevel(MAX_LEVEL);
                hasReachedMaxLevel = true;
            }
            else if (currentLevel == 6 || currentLevel == 11 || currentLevel == 16 || currentLevel == 21)
            {
                hasEvolved = true;
            }
        }

        SavePlayerData();
        UpdateUI();
        lastDialogue = "";

        if (hasLeveledUp)
        {
            if (hasReachedMaxLevel)
            {
                if (LevelUpEffectManager.Instance != null)
                    LevelUpEffectManager.Instance.ShowEndLevelEffect();
            }
            else if (hasEvolved)
            {
                if (LevelUpEffectManager.Instance != null)
                    LevelUpEffectManager.Instance.ShowEvolutionEffect();
            }
            else
            {
                if (LevelUpEffectManager.Instance != null)
                    LevelUpEffectManager.Instance.ShowLevelUpEffect();
            }
        }
    }

    public void SetGender(bool male)
    {
        isMale = male;
        SavePlayerData();
        UpdateUI();
        lastDialogue = "";
    }

    public bool ShouldShowAd() => !hasRemovedAds;

    public void PurchaseAdRemoval()
    {
        hasRemovedAds = true;
        SavePlayerData();
    }

    public void UpdateUI()
    {
        if (levelText == null || expBarFill == null || characterImage == null) return;

        levelText.text = currentLevel.ToString();

        Slider slider = expBarFill.GetComponentInParent<Slider>();
        if (slider != null)
        {
            slider.interactable = false;
            slider.maxValue = 100f;
            slider.value = currentLevel >= MAX_LEVEL ? 100f : ((float)currentExp / maxExp) * 100f;
        }

        int spriteIndex = GetSpriteIndexForLevel(currentLevel);
        Sprite[] sprites = isMale ? maleCharacterSprites : femaleCharacterSprites;

        if (spriteIndex < sprites.Length)
            characterImage.sprite = sprites[spriteIndex];
    }

    public void UpdateUIWithoutExpBar()
    {
        if (levelText == null || characterImage == null) return;

        levelText.text = currentLevel.ToString();

        int spriteIndex = GetSpriteIndexForLevel(currentLevel);
        Sprite[] sprites = isMale ? maleCharacterSprites : femaleCharacterSprites;

        if (spriteIndex < sprites.Length)
            characterImage.sprite = sprites[spriteIndex];
    }

    public int GetSpriteIndexForLevel(int level)
    {
        if (level <= 5) return 0;
        else if (level <= 10) return 1;
        else if (level <= 15) return 2;
        else if (level <= 20) return 3;
        else return 4;
    }

    IEnumerator DialogueLoopRoutine()
    {
        while (true)
        {
            ShowRandomDialogue();
            yield return new WaitForSeconds(dialogueChangeInterval);
        }
    }

    void ShowRandomDialogue()
    {
        if (dialogueText == null) return;

        string[] dialogues = GetDialoguesForLevel(currentLevel);
        if (dialogues.Length == 0) return;

        string newDialogue;

        if (dialogues.Length == 1)
        {
            newDialogue = dialogues[0];
        }
        else
        {
            bool lastDialogueExists = System.Array.Exists(dialogues, d => d == lastDialogue);

            if (lastDialogueExists)
            {
                do
                {
                    newDialogue = dialogues[Random.Range(0, dialogues.Length)];
                }
                while (newDialogue == lastDialogue);
            }
            else
            {
                newDialogue = dialogues[Random.Range(0, dialogues.Length)];
            }
        }

        lastDialogue = newDialogue;

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeText(newDialogue));
    }

    IEnumerator TypeText(string text)
    {
        dialogueText.text = "";

        foreach (char c in text)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
    }

    string[] GetDialoguesForLevel(int level)
    {
        if (level <= 5) return level1_5Dialogues;
        else if (level <= 10) return level6_10Dialogues;
        else if (level <= 15) return level11_15Dialogues;
        else if (level <= 20) return level16_20Dialogues;
        else return level21_30Dialogues;
    }

    [ContextMenu("테스트: 경험치 +50")]
    void TestAddExp() => AddExp(50);

    [ContextMenu("테스트: 레벨업")]
    void TestLevelUp() => AddExp(maxExp);

    [ContextMenu("테스트: 1000점 게임 완료 (3분)")]
    void TestGame1000() => AddExpFromGame(1000, 180f);

    [ContextMenu("테스트: 5000점 게임 완료 (2분)")]
    void TestGame5000() => AddExpFromGame(5000, 120f);

    [ContextMenu("테스트: 레벨 5로 점프 (진화 테스트)")]
    void TestJumpTo5()
    {
        currentLevel = 5;
        currentExp = 0;
        maxExp = GetRequiredExpForLevel(currentLevel);
        SavePlayerData();
        UpdateUI();
        lastDialogue = "";
    }

    [ContextMenu("테스트: 레벨 29, 경험치 1119 (만렙 직전)")]
    void TestLevel29_Exp1119()
    {
        currentLevel = 29;
        currentExp = 1199;
        maxExp = GetRequiredExpForLevel(currentLevel);
        pendingExpToAdd = 0;
        SavePlayerData();
        UpdateUI();
        lastDialogue = "";
    }

    [ContextMenu("테스트: 남자로 변경")]
    void TestSetMale() => SetGender(true);

    [ContextMenu("테스트: 여자로 변경")]
    void TestSetFemale() => SetGender(false);

    [ContextMenu("데이터 초기화")]
    void ResetData()
    {
        PlayerPrefs.DeleteAll();
        currentLevel = 1;
        currentExp = 0;
        maxExp = GetRequiredExpForLevel(1);
        isMale = true;
        lastDialogue = "";
        shouldShowLevelUpEffect = false;
        shouldShowEvolutionEffect = false;
        shouldShowEndLevelEffect = false;
        hasRemovedAds = false;
        sfxVolume = 1f;
        bgmVolume = 1f;
        SavePlayerData();
        UpdateUI();
    }

    public void UpdateUIOnly()
    {
        FindUIReferences();
        LoadPlayerData();
        UpdateUI();
    }

    public void StartDialogueLoop()
    {
        if (isDialogueLoopRunning) return;
        if (dialogueText == null) return;

        lastDialogue = "";

        if (dialogueLoopCoroutine != null)
            StopCoroutine(dialogueLoopCoroutine);

        dialogueLoopCoroutine = StartCoroutine(DialogueLoopRoutine());
        isDialogueLoopRunning = true;
    }

    public void StopDialogueLoop()
    {
        if (dialogueLoopCoroutine != null)
        {
            StopCoroutine(dialogueLoopCoroutine);
            dialogueLoopCoroutine = null;
        }
        isDialogueLoopRunning = false;
    }

    public void RefreshUI()
    {
        UpdateUIOnly();
        StartDialogueLoop();
    }

    public void FindUIReferences()
    {
        GameObject characterImageObj = GameObject.Find("CharacterImage");
        if (characterImageObj != null)
            characterImage = characterImageObj.GetComponent<Image>();

        GameObject fillObj = GameObject.Find("Fill");
        if (fillObj != null)
            expBarFill = fillObj.GetComponent<Image>();

        GameObject levelTextObj = GameObject.Find("accountLev");
        if (levelTextObj != null)
            levelText = levelTextObj.GetComponent<TextMeshProUGUI>();

        GameObject dialogueTextObj = GameObject.Find("CharacterChat");
        if (dialogueTextObj != null)
            dialogueText = dialogueTextObj.GetComponent<TextMeshProUGUI>();
    }

    [ContextMenu("테스트: 레벨 5, 경험치 50으로 설정")]
    public void SetTestLevel5_50()
    {
        currentLevel = 5;
        currentExp = 50;
        maxExp = GetRequiredExpForLevel(currentLevel);
        SavePlayerData();
        UpdateUI();
    }

    [ContextMenu("테스트: 레벨 1, 경험치 0으로 초기화")]
    public void ResetToLevel1()
    {
        currentLevel = 1;
        currentExp = 0;
        maxExp = GetRequiredExpForLevel(currentLevel);
        pendingExpToAdd = 0;
        SavePlayerData();
        UpdateUI();
    }

    [ContextMenu("테스트: Pending EXP 20 추가")]
    public void AddTestPendingExp20() => AddExpSilent(20);
}