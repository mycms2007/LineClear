using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class CardSelectionPanel : MonoBehaviour
{
    [Header("UI 요소")]
    public GameObject panel;
    public Button option1Button;
    public Button option2Button;
    public Image option1Image;
    public Image option2Image;

    [Header("사운드")]
    public AudioClip cardFlipSound;

    private PanelAnimator panelAnimator;
    private Card targetCard;
    private List<CardData> options;
    private int[] spriteIndices = new int[2];

    void Start()
    {
        if (panel == null)
            panel = gameObject;

        panelAnimator = panel.GetComponent<PanelAnimator>();

        if (option1Button != null)
            option1Button.onClick.AddListener(() => OnOptionSelected(0));
        if (option2Button != null)
            option2Button.onClick.AddListener(() => OnOptionSelected(1));
    }

    public void ShowPanel(Card card)
    {
        targetCard = card;
        options = GetSmartOptions(card);

        if (option1Image != null && options.Count > 0)
            option1Image.sprite = options[0].cardSprites[spriteIndices[0]];
        if (option2Image != null && options.Count > 1)
            option2Image.sprite = options[1].cardSprites[spriteIndices[1]];

        if (panelAnimator != null)
            panelAnimator.OpenPanel();
        else
            panel.SetActive(true);
    }

    public void HidePanel()
    {
        if (panelAnimator != null)
            panelAnimator.ClosePanel();
        else
            panel.SetActive(false);

        targetCard = null;
    }

    void OnOptionSelected(int index)
    {
        if (cardFlipSound != null && SFXManager.Instance != null)
            SFXManager.Instance.PlayOneShot(cardFlipSound);

        if (targetCard != null && options != null && index < options.Count)
        {
            CardData selectedCard = options[index];
            int selectedSpriteIndex = spriteIndices[index];

            targetCard.ChangeCard(selectedCard, selectedSpriteIndex, true, () =>
            {
                if (GameManager.Instance != null && GameManager.Instance.gridManager != null)
                    GameManager.Instance.gridManager.CheckLines();
            });

            HidePanel();
        }
    }

    List<CardData> GetSmartOptions(Card clickedCard)
    {
        int row = clickedCard.row;
        int col = clickedCard.col;

        HashSet<string> usedInRow = new HashSet<string>();
        Dictionary<CardData, List<int>> monthSpritesInRow = new Dictionary<CardData, List<int>>();

        for (int c = 0; c < 4; c++)
        {
            if (c == col) continue;
            Card card = GameManager.Instance.gridManager.GetCard(row, c);
            if (card != null && card.cardData != null && !card.cardData.isBonus)
            {
                string cardKey = GetCardKey(card);
                usedInRow.Add(cardKey);

                if (!monthSpritesInRow.ContainsKey(card.cardData))
                    monthSpritesInRow[card.cardData] = new List<int>();

                int spriteIdx = GetSpriteIndex(card);
                if (!monthSpritesInRow[card.cardData].Contains(spriteIdx))
                    monthSpritesInRow[card.cardData].Add(spriteIdx);
            }
        }

        HashSet<string> usedInCol = new HashSet<string>();
        Dictionary<CardData, List<int>> monthSpritesInCol = new Dictionary<CardData, List<int>>();

        for (int r = 0; r < 4; r++)
        {
            if (r == row) continue;
            Card card = GameManager.Instance.gridManager.GetCard(r, col);
            if (card != null && card.cardData != null && !card.cardData.isBonus)
            {
                string cardKey = GetCardKey(card);
                usedInCol.Add(cardKey);

                if (!monthSpritesInCol.ContainsKey(card.cardData))
                    monthSpritesInCol[card.cardData] = new List<int>();

                int spriteIdx = GetSpriteIndex(card);
                if (!monthSpritesInCol[card.cardData].Contains(spriteIdx))
                    monthSpritesInCol[card.cardData].Add(spriteIdx);
            }
        }

        Dictionary<CardData, int> frequentMonths = new Dictionary<CardData, int>();
        Dictionary<CardData, bool> isRowFrequent = new Dictionary<CardData, bool>();
        Dictionary<CardData, bool> isColFrequent = new Dictionary<CardData, bool>();

        foreach (var kvp in monthSpritesInRow)
        {
            if (kvp.Value.Count >= 2)
            {
                if (!frequentMonths.ContainsKey(kvp.Key))
                    frequentMonths[kvp.Key] = 0;
                frequentMonths[kvp.Key] = Mathf.Max(frequentMonths[kvp.Key], kvp.Value.Count);
                isRowFrequent[kvp.Key] = true;
            }
        }

        foreach (var kvp in monthSpritesInCol)
        {
            if (kvp.Value.Count >= 2)
            {
                if (!frequentMonths.ContainsKey(kvp.Key))
                    frequentMonths[kvp.Key] = 0;
                frequentMonths[kvp.Key] = Mathf.Max(frequentMonths[kvp.Key], kvp.Value.Count);
                isColFrequent[kvp.Key] = true;
            }
        }

        HashSet<string> usedCardsInLine = new HashSet<string>();
        Dictionary<CardData, List<int>> monthSprites = new Dictionary<CardData, List<int>>();

        usedCardsInLine.UnionWith(usedInRow);
        usedCardsInLine.UnionWith(usedInCol);

        foreach (var kvp in monthSpritesInRow)
        {
            if (!monthSprites.ContainsKey(kvp.Key))
                monthSprites[kvp.Key] = new List<int>();
            monthSprites[kvp.Key].AddRange(kvp.Value);
        }
        foreach (var kvp in monthSpritesInCol)
        {
            if (!monthSprites.ContainsKey(kvp.Key))
                monthSprites[kvp.Key] = new List<int>();
            foreach (int idx in kvp.Value)
            {
                if (!monthSprites[kvp.Key].Contains(idx))
                    monthSprites[kvp.Key].Add(idx);
            }
        }

        List<OptionCandidate> candidates = new List<OptionCandidate>();

        foreach (CardData month in GameManager.Instance.cardSpawner.GetSelectedMonths())
        {
            for (int spriteIdx = 0; spriteIdx < month.cardSprites.Length; spriteIdx++)
            {
                string key = month.name + "_" + spriteIdx;
                bool isUsedInLine = usedCardsInLine.Contains(key);
                bool isCompletionPiece = false;

                if (frequentMonths.ContainsKey(month))
                {
                    if (isRowFrequent.ContainsKey(month) && monthSpritesInRow.ContainsKey(month))
                    {
                        List<int> usedIndicesInRow = monthSpritesInRow[month];
                        if (!usedIndicesInRow.Contains(spriteIdx))
                            isCompletionPiece = true;
                    }
                    if (isColFrequent.ContainsKey(month) && monthSpritesInCol.ContainsKey(month))
                    {
                        List<int> usedIndicesInCol = monthSpritesInCol[month];
                        if (!usedIndicesInCol.Contains(spriteIdx))
                            isCompletionPiece = true;
                    }
                }

                if (!isCompletionPiece && isUsedInLine)
                    continue;

                int priority = 0;
                int currentCount = monthSprites.ContainsKey(month) ? monthSprites[month].Count : 0;

                if (isCompletionPiece)
                    priority = 10000 + currentCount;
                else if (currentCount >= 3)
                    priority = 1000 + currentCount;
                else if (currentCount >= 2)
                    priority = 100 + currentCount;
                else if (currentCount >= 1)
                    priority = 50 + currentCount;
                else
                    priority = 10;

                candidates.Add(new OptionCandidate
                {
                    cardData = month,
                    spriteIndex = spriteIdx,
                    priority = priority,
                    monthData = month
                });
            }
        }

        candidates.Sort((a, b) => b.priority.CompareTo(a.priority));

        List<CardData> result = new List<CardData>();
        spriteIndices = new int[2];

        if (candidates.Count >= 2)
        {
            OptionCandidate firstOption = candidates[0];
            CardData firstMonth = firstOption.monthData;
            OptionCandidate secondOption = null;

            for (int i = 1; i < candidates.Count; i++)
            {
                if (candidates[i].monthData != firstMonth)
                {
                    secondOption = candidates[i];
                    break;
                }
            }

            if (secondOption == null)
                secondOption = candidates[1];

            bool randomOrder = Random.Range(0, 2) == 0;

            if (randomOrder)
            {
                result.Add(firstOption.cardData);
                spriteIndices[0] = firstOption.spriteIndex;
                result.Add(secondOption.cardData);
                spriteIndices[1] = secondOption.spriteIndex;
            }
            else
            {
                result.Add(secondOption.cardData);
                spriteIndices[0] = secondOption.spriteIndex;
                result.Add(firstOption.cardData);
                spriteIndices[1] = firstOption.spriteIndex;
            }
        }
        else if (candidates.Count == 1)
        {
            result.Add(candidates[0].cardData);
            spriteIndices[0] = candidates[0].spriteIndex;
            result.Add(candidates[0].cardData);
            spriteIndices[1] = candidates[0].spriteIndex;
        }
        else
        {
            result = GameManager.Instance.cardSpawner.GetTwoRandomOptions();
            spriteIndices[0] = Random.Range(0, result[0].cardSprites.Length);
            spriteIndices[1] = Random.Range(0, result[1].cardSprites.Length);
        }

        return result;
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

    int GetSpriteIndex(Card card)
    {
        if (card == null || card.cardImage == null || card.cardData == null)
            return 0;
        Sprite currentSprite = card.cardImage.sprite;
        for (int i = 0; i < card.cardData.cardSprites.Length; i++)
        {
            if (card.cardData.cardSprites[i] == currentSprite)
                return i;
        }
        return 0;
    }

    class OptionCandidate
    {
        public CardData cardData;
        public int spriteIndex;
        public int priority;
        public CardData monthData;
    }
}