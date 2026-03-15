using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    [Header("그리드 설정")]
    public Transform slotPanel;

    [Header("카드 선택")]
    public CardSelectionPanel selectionPanel;

    [Header("카드 뒤집기 애니메이션")]
    [Range(0.1f, 1f)]
    public float cardFlipDuration = 0.3f;

    [Header("사운드")]
    public AudioClip bonusCardClickSound;

    [Header("보너스 패 애니메이션")]
    [Range(5f, 20f)]
    public float bonusWhiteIntensity = 15f;
    [Range(0.05f, 0.3f)]
    public float bonusPulseDuration = 0.15f;
    [Range(1f, 1.5f)]
    public float bonusScaleMultiplier = 1.2f;
    [Range(0.1f, 0.5f)]
    public float bonusGlowDuration = 0.3f;
    [Range(0.05f, 0.2f)]
    public float bonusTransitionDuration = 0.1f;
    [Range(0.1f, 0.5f)]
    public float bonusFadeDuration = 0.2f;
    [Range(1f, 5f)]
    public float bonusEmissionIntensity = 3f;
    public Color bonusGlowColor = new Color(1f, 0.85f, 0f);

    [Header("줄 클리어 애니메이션")]
    [Range(0f, 0.5f)]
    public float clearHoldTime = 0.2f;
    [Range(0.1f, 1f)]
    public float clearFadeTime = 0.3f;
    [Range(1f, 5f)]
    public float emissionIntensity = 2f;

    public Card[,] grid = new Card[4, 4];
    private Card selectedCard;
    private LineChecker lineChecker;

    void Awake()
    {
        lineChecker = GetComponent<LineChecker>();
        if (lineChecker == null)
        {
            lineChecker = gameObject.AddComponent<LineChecker>();
        }
    }

    public void InitializeGrid()
    {
        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                int index = row * 4 + col;

                if (index >= slotPanel.childCount) continue;

                Transform slotFrame = slotPanel.GetChild(index);

                if (slotFrame.childCount == 0) continue;

                Transform slotCase = slotFrame.GetChild(0);

                Card card = slotCase.GetComponent<Card>();
                if (card == null)
                {
                    card = slotCase.gameObject.AddComponent<Card>();
                }

                int spriteIdx;
                CardData cardData = GetCardDataWithoutDuplicate(row, col, out spriteIdx);

                if (cardData != null)
                {
                    card.Initialize(cardData, row, col, spriteIdx);
                    card.flipDuration = cardFlipDuration;
                    card.bonusCardClickSound = bonusCardClickSound;
                    grid[row, col] = card;
                }
            }
        }

        FixInitialDuplicates();
        CheckLines();
    }

    void FixInitialDuplicates()
    {
        bool hasChanges = true;
        int maxIterations = 10;
        int iteration = 0;

        while (hasChanges && iteration < maxIterations)
        {
            hasChanges = false;
            iteration++;

            for (int row = 0; row < 4; row++)
            {
                HashSet<string> seenInRow = new HashSet<string>();

                for (int col = 0; col < 4; col++)
                {
                    Card card = grid[row, col];
                    if (card == null || card.cardData.isBonus) continue;

                    string key = GetCardKey(card);

                    if (seenInRow.Contains(key))
                    {
                        RegenerateCard(row, col);
                        hasChanges = true;
                    }
                    else
                    {
                        seenInRow.Add(key);
                    }
                }
            }

            for (int col = 0; col < 4; col++)
            {
                HashSet<string> seenInCol = new HashSet<string>();

                for (int row = 0; row < 4; row++)
                {
                    Card card = grid[row, col];
                    if (card == null || card.cardData.isBonus) continue;

                    string key = GetCardKey(card);

                    if (seenInCol.Contains(key))
                    {
                        RegenerateCard(row, col);
                        hasChanges = true;
                    }
                    else
                    {
                        seenInCol.Add(key);
                    }
                }
            }

            Dictionary<string, List<Vector2Int>> cardPositions = new Dictionary<string, List<Vector2Int>>();

            for (int r = 0; r < 4; r++)
            {
                for (int c = 0; c < 4; c++)
                {
                    Card card = grid[r, c];
                    if (card == null || card.cardData.isBonus) continue;

                    string key = GetCardKey(card);
                    if (!cardPositions.ContainsKey(key))
                        cardPositions[key] = new List<Vector2Int>();
                    cardPositions[key].Add(new Vector2Int(r, c));
                }
            }

            foreach (var kvp in cardPositions)
            {
                if (kvp.Value.Count >= 3)
                {
                    Vector2Int pos = kvp.Value[0];
                    RegenerateCard(pos.x, pos.y);
                    hasChanges = true;
                    break;
                }
            }
        }
    }

    CardData GetCardDataWithoutDuplicate(int row, int col, out int selectedSpriteIndex)
    {
        selectedSpriteIndex = -1;

        if (Random.Range(0f, 1f) < GameManager.Instance.cardSpawner.bonusSpawnRate)
        {
            selectedSpriteIndex = 0;
            return GameManager.Instance.cardSpawner.GetRandomBonusCard();
        }

        HashSet<string> usedInRow = new HashSet<string>();
        for (int c = 0; c < col; c++)
        {
            Card existingCard = grid[row, c];
            if (existingCard != null && existingCard.cardData != null && !existingCard.cardData.isBonus)
                usedInRow.Add(GetCardKey(existingCard));
        }

        HashSet<string> usedInCol = new HashSet<string>();
        for (int r = 0; r < row; r++)
        {
            Card existingCard = grid[r, col];
            if (existingCard != null && existingCard.cardData != null && !existingCard.cardData.isBonus)
                usedInCol.Add(GetCardKey(existingCard));
        }

        Dictionary<string, int> globalCount = new Dictionary<string, int>();
        for (int r = 0; r < 4; r++)
        {
            for (int c = 0; c < 4; c++)
            {
                Card existingCard = grid[r, c];
                if (existingCard != null && existingCard.cardData != null && !existingCard.cardData.isBonus)
                {
                    string key = GetCardKey(existingCard);
                    if (!globalCount.ContainsKey(key))
                        globalCount[key] = 0;
                    globalCount[key]++;
                }
            }
        }

        for (int attempt = 0; attempt < 100; attempt++)
        {
            CardData candidate = GameManager.Instance.cardSpawner.GetRandomNormalCardOnly();
            if (candidate == null) continue;

            int spriteIndex = Random.Range(0, candidate.cardSprites.Length);
            string candidateKey = MakeCardKey(candidate, spriteIndex);

            if (usedInRow.Contains(candidateKey) || usedInCol.Contains(candidateKey))
                continue;

            if (globalCount.ContainsKey(candidateKey) && globalCount[candidateKey] >= 2)
                continue;

            selectedSpriteIndex = spriteIndex;
            return candidate;
        }

        CardData fallback = GameManager.Instance.cardSpawner.GetRandomNormalCardOnly();
        if (fallback != null)
            selectedSpriteIndex = Random.Range(0, fallback.cardSprites.Length);
        return fallback;
    }

    string GetCardKey(Card card)
    {
        if (card == null || card.cardImage == null || card.cardData == null)
            return "";

        if (card.cardData.isBonus)
            return "BONUS_" + card.cardData.name;

        Sprite currentSprite = card.cardImage.sprite;
        for (int i = 0; i < card.cardData.cardSprites.Length; i++)
        {
            if (card.cardData.cardSprites[i] == currentSprite)
                return card.cardData.name + "_" + i;
        }

        return card.cardData.name + "_0";
    }

    string MakeCardKey(CardData cardData, int spriteIndex)
    {
        if (cardData == null) return "";
        if (cardData.isBonus) return "BONUS_" + cardData.name;
        return cardData.name + "_" + spriteIndex;
    }

    public void OnCardClicked(Card card)
    {
        if (Time.timeSinceLevelLoad > 1f)
        {
            if (!GameManager.Instance.isGameActive || GameManager.Instance.isGamePaused)
                return;
        }

        if (card.cardData.isBonus)
        {
            ExecuteBonusCard(card);
            return;
        }

        if (selectionPanel != null)
        {
            selectionPanel.ShowPanel(card);
        }
    }

    public void CheckLines()
    {
        if (lineChecker != null)
            lineChecker.CheckLines();
    }

    void ExecuteBonusCard(Card bonusCard)
    {
        float totalAnimationTime = bonusPulseDuration + bonusGlowDuration +
                                   bonusTransitionDuration + bonusFadeDuration + 0.1f;
        bonusCard.BlockClickTemporarily(totalAnimationTime);
        StartCoroutine(BonusCardAnimation(bonusCard));
    }

    IEnumerator BonusCardAnimation(Card bonusCard)
    {
        BonusType bonusType = bonusCard.cardData.bonusType;
        Vector3 originalScale = bonusCard.transform.localScale;

        if (bonusCard.cardImage != null)
            bonusCard.cardImage.color = Color.white * bonusWhiteIntensity;

        float elapsed = 0f;

        while (elapsed < bonusPulseDuration)
        {
            elapsed += Time.deltaTime;
            float scale = Mathf.Lerp(1f, bonusScaleMultiplier, elapsed / bonusPulseDuration);
            bonusCard.transform.localScale = originalScale * scale;
            yield return null;
        }

        yield return new WaitForSeconds(bonusGlowDuration - bonusPulseDuration);

        elapsed = 0f;
        while (elapsed < bonusTransitionDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / bonusTransitionDuration;
            float scale = Mathf.Lerp(bonusScaleMultiplier, 1f, t);
            bonusCard.transform.localScale = originalScale * scale;

            if (bonusCard.cardImage != null)
            {
                float intensity = Mathf.Lerp(bonusWhiteIntensity, bonusEmissionIntensity, t);
                bonusCard.cardImage.color = Color.Lerp(Color.white, bonusGlowColor, t) * intensity;
            }

            yield return null;
        }

        elapsed = 0f;
        while (elapsed < bonusFadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / bonusFadeDuration);

            if (bonusCard.cardImage != null)
            {
                Color color = bonusCard.cardImage.color;
                color.a = alpha;
                bonusCard.cardImage.color = color;
            }

            yield return null;
        }

        bonusCard.transform.localScale = originalScale;

        bool shouldShowParticle = false;

        switch (bonusType)
        {
            case BonusType.TimeAdd:
                GameManager.Instance.timerManager.AddTime(10f);
                if (GameManager.Instance.uiManager != null)
                    GameManager.Instance.uiManager.ShowBonusMessage("시간 +10초!");
                if (JudgementEffectManager.Instance != null)
                    JudgementEffectManager.Instance.ShowBonusEffect(JudgementEffectManager.BonusType.Time);
                break;

            case BonusType.RemoveMinimum:
                RemoveMinimumCards();
                GameManager.Instance.scoreManager.AddScore(500);
                if (GameManager.Instance.uiManager != null)
                    GameManager.Instance.uiManager.ShowBonusMessage("최소 패 제거 +500점!");
                if (JudgementEffectManager.Instance != null)
                    JudgementEffectManager.Instance.ShowBonusEffect(JudgementEffectManager.BonusType.DeleteSome);
                break;

            case BonusType.FeverPlus:
                GameManager.Instance.feverGauge.AddGauge(50);
                GameManager.Instance.scoreManager.AddScore(300);
                if (GameManager.Instance.uiManager != null)
                    GameManager.Instance.uiManager.ShowBonusMessage("피버 +50 +300점!");
                if (JudgementEffectManager.Instance != null)
                    JudgementEffectManager.Instance.ShowBonusEffect(JudgementEffectManager.BonusType.Fever50);
                shouldShowParticle = true;
                break;

            case BonusType.InstantFever:
                GameManager.Instance.feverGauge.AddGauge(100);
                GameManager.Instance.scoreManager.AddScore(300);
                if (GameManager.Instance.uiManager != null)
                    GameManager.Instance.uiManager.ShowBonusMessage("신바람 모드 발동!");
                if (JudgementEffectManager.Instance != null)
                    JudgementEffectManager.Instance.ShowBonusEffect(JudgementEffectManager.BonusType.Fever100);
                shouldShowParticle = true;
                break;

            case BonusType.DoubleScore:
                GameManager.Instance.scoreManager.DoubleScore();
                if (GameManager.Instance.uiManager != null)
                    GameManager.Instance.uiManager.ShowBonusMessage("점수 2배!");
                if (JudgementEffectManager.Instance != null)
                    JudgementEffectManager.Instance.ShowBonusEffect(JudgementEffectManager.BonusType.X2Multiply);
                break;
        }

        if (shouldShowParticle && JudgementEffectManager.Instance != null
            && JudgementEffectManager.Instance.particleEffect != null)
        {
            JudgementEffectManager.Instance.particleEffect.PlayEffect(
                JudgementParticleEffect.JudgementType.Bonus
            );
        }

        GameManager.Instance.judgementGauge.ResetGauge();
        RegenerateCard(bonusCard.row, bonusCard.col);

        if (bonusCard.cardImage != null)
            bonusCard.cardImage.color = Color.white;

        CheckLines();
    }

    public void RemoveMinimumCards()
    {
        Dictionary<int, int> cardCount = new Dictionary<int, int>();

        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                Card card = grid[row, col];
                if (card != null && !card.cardData.isBonus)
                {
                    int monthId = card.cardData.monthId;
                    if (!cardCount.ContainsKey(monthId))
                        cardCount[monthId] = 0;
                    cardCount[monthId]++;
                }
            }
        }

        int minCount = int.MaxValue;
        int minMonthId = -1;

        foreach (var kvp in cardCount)
        {
            if (kvp.Value < minCount)
            {
                minCount = kvp.Value;
                minMonthId = kvp.Key;
            }
        }

        if (minMonthId != -1)
        {
            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    Card card = grid[row, col];
                    if (card != null && !card.cardData.isBonus && card.cardData.monthId == minMonthId)
                        RegenerateCard(row, col);
                }
            }
        }
    }

    public IEnumerator ClearLineCoroutine(List<Card> lineCards)
    {
        if (lineCards == null || lineCards.Count == 0) yield break;
        yield return StartCoroutine(ClearLineAnimation(lineCards));
    }

    IEnumerator ClearLineAnimation(List<Card> lineCards)
    {
        yield return new WaitForSeconds(clearHoldTime);

        foreach (Card card in lineCards)
        {
            if (card != null && card.cardImage != null)
                card.cardImage.color = Color.white * emissionIntensity;
        }

        float elapsed = 0f;
        while (elapsed < clearFadeTime)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / clearFadeTime);

            foreach (Card card in lineCards)
            {
                if (card != null && card.cardImage != null)
                {
                    Color color = card.cardImage.color;
                    color.a = alpha;
                    card.cardImage.color = color;
                }
            }

            yield return null;
        }

        bool isHorizontal = lineCards[0].row == lineCards[1].row;

        if (isHorizontal)
            RegenerateRow(lineCards[0].row);
        else
            RegenerateColumn(lineCards[0].col);

        foreach (Card card in lineCards)
        {
            if (card != null && card.cardImage != null)
                card.cardImage.color = Color.white;
        }
    }

    void RegenerateRow(int row)
    {
        HashSet<string> regeneratedInThisRow = new HashSet<string>();

        for (int col = 0; col < 4; col++)
        {
            Card card = grid[row, col];
            if (card == null) continue;

            bool isBonus = Random.Range(0f, 1f) < GameManager.Instance.cardSpawner.bonusSpawnRate;

            if (isBonus)
            {
                CardData bonusCard = GameManager.Instance.cardSpawner.GetRandomBonusCard();
                if (bonusCard != null)
                    card.ChangeCard(bonusCard, 0, false);
                continue;
            }

            HashSet<string> forbidden = new HashSet<string>();

            foreach (string key in regeneratedInThisRow)
                forbidden.Add(key);

            for (int r = 0; r < 4; r++)
            {
                if (r == row) continue;

                Card otherCard = grid[r, col];
                if (otherCard != null && otherCard.cardData != null && !otherCard.cardData.isBonus)
                    forbidden.Add(GetCardKey(otherCard));
            }

            Dictionary<string, int> globalCount = new Dictionary<string, int>();

            for (int r = 0; r < 4; r++)
            {
                if (r == row) continue;

                for (int c = 0; c < 4; c++)
                {
                    Card otherCard = grid[r, c];
                    if (otherCard != null && otherCard.cardData != null && !otherCard.cardData.isBonus)
                    {
                        string key = GetCardKey(otherCard);
                        if (!globalCount.ContainsKey(key))
                            globalCount[key] = 0;
                        globalCount[key]++;
                    }
                }
            }

            foreach (string key in regeneratedInThisRow)
            {
                if (!globalCount.ContainsKey(key))
                    globalCount[key] = 0;
                globalCount[key]++;
            }

            foreach (var kvp in globalCount)
            {
                if (kvp.Value >= 2)
                    forbidden.Add(kvp.Key);
            }

            CardData newCardData = null;
            int spriteIndex = 0;

            for (int attempt = 0; attempt < 100; attempt++)
            {
                CardData candidate = GameManager.Instance.cardSpawner.GetRandomNormalCardOnly();
                if (candidate == null) continue;

                spriteIndex = Random.Range(0, candidate.cardSprites.Length);
                string candidateKey = MakeCardKey(candidate, spriteIndex);

                if (forbidden.Contains(candidateKey)) continue;

                newCardData = candidate;
                break;
            }

            if (newCardData == null)
            {
                newCardData = GameManager.Instance.cardSpawner.GetRandomNormalCardOnly();
                if (newCardData != null)
                    spriteIndex = Random.Range(0, newCardData.cardSprites.Length);
            }

            if (newCardData != null)
            {
                card.ChangeCard(newCardData, spriteIndex, false);
                string generatedKey = MakeCardKey(newCardData, spriteIndex);
                regeneratedInThisRow.Add(generatedKey);
            }
        }
    }

    void RegenerateColumn(int col)
    {
        HashSet<string> regeneratedInThisCol = new HashSet<string>();

        for (int row = 0; row < 4; row++)
        {
            Card card = grid[row, col];
            if (card == null) continue;

            bool isBonus = Random.Range(0f, 1f) < GameManager.Instance.cardSpawner.bonusSpawnRate;

            if (isBonus)
            {
                CardData bonusCard = GameManager.Instance.cardSpawner.GetRandomBonusCard();
                if (bonusCard != null)
                    card.ChangeCard(bonusCard, 0, false);
                continue;
            }

            HashSet<string> forbidden = new HashSet<string>();

            foreach (string key in regeneratedInThisCol)
                forbidden.Add(key);

            for (int c = 0; c < 4; c++)
            {
                if (c == col) continue;

                Card otherCard = grid[row, c];
                if (otherCard != null && otherCard.cardData != null && !otherCard.cardData.isBonus)
                    forbidden.Add(GetCardKey(otherCard));
            }

            Dictionary<string, int> globalCount = new Dictionary<string, int>();

            for (int c = 0; c < 4; c++)
            {
                if (c == col) continue;

                for (int r = 0; r < 4; r++)
                {
                    Card otherCard = grid[r, c];
                    if (otherCard != null && otherCard.cardData != null && !otherCard.cardData.isBonus)
                    {
                        string key = GetCardKey(otherCard);
                        if (!globalCount.ContainsKey(key))
                            globalCount[key] = 0;
                        globalCount[key]++;
                    }
                }
            }

            foreach (string key in regeneratedInThisCol)
            {
                if (!globalCount.ContainsKey(key))
                    globalCount[key] = 0;
                globalCount[key]++;
            }

            foreach (var kvp in globalCount)
            {
                if (kvp.Value >= 2)
                    forbidden.Add(kvp.Key);
            }

            CardData newCardData = null;
            int spriteIndex = 0;

            for (int attempt = 0; attempt < 100; attempt++)
            {
                CardData candidate = GameManager.Instance.cardSpawner.GetRandomNormalCardOnly();
                if (candidate == null) continue;

                spriteIndex = Random.Range(0, candidate.cardSprites.Length);
                string candidateKey = MakeCardKey(candidate, spriteIndex);

                if (forbidden.Contains(candidateKey)) continue;

                newCardData = candidate;
                break;
            }

            if (newCardData == null)
            {
                newCardData = GameManager.Instance.cardSpawner.GetRandomNormalCardOnly();
                if (newCardData != null)
                    spriteIndex = Random.Range(0, newCardData.cardSprites.Length);
            }

            if (newCardData != null)
            {
                card.ChangeCard(newCardData, spriteIndex, false);
                string generatedKey = MakeCardKey(newCardData, spriteIndex);
                regeneratedInThisCol.Add(generatedKey);
            }
        }
    }

    public void RegenerateCard(int row, int col)
    {
        Card card = grid[row, col];
        if (card == null) return;

        bool isBonus = Random.Range(0f, 1f) < GameManager.Instance.cardSpawner.bonusSpawnRate;

        if (isBonus)
        {
            CardData bonusCard = GameManager.Instance.cardSpawner.GetRandomBonusCard();
            if (bonusCard != null)
                card.ChangeCard(bonusCard, 0, false);
            return;
        }

        HashSet<string> forbidden = new HashSet<string>();

        for (int c = 0; c < 4; c++)
        {
            if (c == col) continue;
            Card otherCard = grid[row, c];
            if (otherCard != null && otherCard.cardData != null && !otherCard.cardData.isBonus)
                forbidden.Add(GetCardKey(otherCard));
        }

        for (int r = 0; r < 4; r++)
        {
            if (r == row) continue;
            Card otherCard = grid[r, col];
            if (otherCard != null && otherCard.cardData != null && !otherCard.cardData.isBonus)
                forbidden.Add(GetCardKey(otherCard));
        }

        Dictionary<string, int> globalCount = new Dictionary<string, int>();
        for (int r = 0; r < 4; r++)
        {
            for (int c = 0; c < 4; c++)
            {
                if (r == row && c == col) continue;
                Card otherCard = grid[r, c];
                if (otherCard != null && otherCard.cardData != null && !otherCard.cardData.isBonus)
                {
                    string key = GetCardKey(otherCard);
                    if (!globalCount.ContainsKey(key))
                        globalCount[key] = 0;
                    globalCount[key]++;
                }
            }
        }

        foreach (var kvp in globalCount)
        {
            if (kvp.Value >= 2)
                forbidden.Add(kvp.Key);
        }

        CardData newCardData = null;
        int spriteIndex = 0;

        for (int attempt = 0; attempt < 100; attempt++)
        {
            CardData candidate = GameManager.Instance.cardSpawner.GetRandomNormalCardOnly();
            if (candidate == null) continue;

            spriteIndex = Random.Range(0, candidate.cardSprites.Length);
            string candidateKey = MakeCardKey(candidate, spriteIndex);

            if (forbidden.Contains(candidateKey)) continue;

            newCardData = candidate;
            break;
        }

        if (newCardData == null)
        {
            newCardData = GameManager.Instance.cardSpawner.GetRandomNormalCardOnly();
            spriteIndex = Random.Range(0, newCardData.cardSprites.Length);
        }

        card.ChangeCard(newCardData, spriteIndex, false);
    }

    public Card GetCard(int row, int col)
    {
        if (row >= 0 && row < 4 && col >= 0 && col < 4)
            return grid[row, col];
        return null;
    }
}