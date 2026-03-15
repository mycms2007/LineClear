using UnityEngine;
using System.Collections.Generic;

public class CardSpawner : MonoBehaviour
{
    [Header("카드 데이터")]
    public List<CardData> allNormalCards;
    public List<CardData> allBonusCards;

    [Header("확률 설정")]
    public float bonusSpawnRate = 0.12f;

    private List<CardData> selectedNormalCards = new List<CardData>();

    public void SelectFiveCardTypes()
    {
        selectedNormalCards.Clear();

        List<CardData> shuffled = new List<CardData>(allNormalCards);

        for (int i = 0; i < shuffled.Count; i++)
        {
            CardData temp = shuffled[i];
            int randomIndex = Random.Range(i, shuffled.Count);
            shuffled[i] = shuffled[randomIndex];
            shuffled[randomIndex] = temp;
        }

        for (int i = 0; i < 6; i++)
        {
            selectedNormalCards.Add(shuffled[i]);
        }
    }

    public CardData GetRandomCard()
    {
        if (Random.Range(0f, 1f) < bonusSpawnRate)
            return GetRandomBonusCard();
        else
            return GetRandomNormalCard();
    }

    public CardData GetRandomNormalCardOnly()
    {
        return GetRandomNormalCard();
    }

    CardData GetRandomNormalCard()
    {
        if (selectedNormalCards.Count == 0)
            return null;

        int randomIndex = Random.Range(0, selectedNormalCards.Count);
        return selectedNormalCards[randomIndex];
    }

    public CardData GetRandomBonusCard()
    {
        float random = Random.Range(0f, 100f);

        if (random < 30f)
            return GetBonusCardByType(BonusType.TimeAdd);
        else if (random < 55f)
            return GetBonusCardByType(BonusType.RemoveMinimum);
        else if (random < 75f)
            return GetBonusCardByType(BonusType.FeverPlus);
        else if (random < 90f)
            return GetBonusCardByType(BonusType.InstantFever);
        else
            return GetBonusCardByType(BonusType.DoubleScore);
    }

    CardData GetBonusCardByType(BonusType type)
    {
        foreach (CardData card in allBonusCards)
        {
            if (card.bonusType == type)
                return card;
        }
        return null;
    }

    public List<CardData> GetTwoRandomOptions()
    {
        List<CardData> options = new List<CardData>();
        List<CardData> availableCards = new List<CardData>(selectedNormalCards);

        if (availableCards.Count < 2)
        {
            if (availableCards.Count >= 1)
            {
                options.Add(availableCards[0]);
                options.Add(availableCards[0]);
            }
            return options;
        }

        List<CardData> shuffled = new List<CardData>(availableCards);
        for (int i = 0; i < shuffled.Count; i++)
        {
            CardData temp = shuffled[i];
            int randomIndex = Random.Range(i, shuffled.Count);
            shuffled[i] = shuffled[randomIndex];
            shuffled[randomIndex] = temp;
        }

        options.Add(shuffled[0]);
        if (shuffled.Count > 1)
            options.Add(shuffled[1]);
        else
            options.Add(shuffled[0]);

        return options;
    }

    public List<CardData> GetSelectedMonths()
    {
        return new List<CardData>(selectedNormalCards);
    }
}