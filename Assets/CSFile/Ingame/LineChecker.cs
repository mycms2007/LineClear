using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class LineChecker : MonoBehaviour
{
    private GridManager gridManager;

    void Awake()
    {
        gridManager = GetComponent<GridManager>();
    }

    public void CheckLines()
    {
        List<List<Card>> allCompletedLines = new List<List<Card>>();

        for (int row = 0; row < 4; row++)
        {
            if (CheckHorizontalLine(row))
            {
                List<Card> lineCards = new List<Card>();
                for (int col = 0; col < 4; col++)
                    lineCards.Add(gridManager.GetCard(row, col));
                allCompletedLines.Add(lineCards);
            }
        }

        for (int col = 0; col < 4; col++)
        {
            if (CheckVerticalLine(col))
            {
                List<Card> lineCards = new List<Card>();
                for (int row = 0; row < 4; row++)
                    lineCards.Add(gridManager.GetCard(row, col));
                allCompletedLines.Add(lineCards);
            }
        }

        if (allCompletedLines.Count > 0)
            StartCoroutine(ClearMultipleLinesCoroutine(allCompletedLines));
    }

    IEnumerator ClearMultipleLinesCoroutine(List<List<Card>> completedLines)
    {
        int judgement = GameManager.Instance.judgementGauge.GetJudgement();
        int lineCount = completedLines.Count;

        for (int i = 0; i < lineCount; i++)
            GameManager.Instance.OnLineClear(judgement);

        GameManager.Instance.judgementGauge.ResetGauge();

        foreach (List<Card> lineCards in completedLines)
            yield return StartCoroutine(gridManager.ClearLineCoroutine(lineCards));
    }

    bool CheckHorizontalLine(int row)
    {
        Card firstCard = gridManager.GetCard(row, 0);
        if (firstCard == null || firstCard.cardData.isBonus)
            return false;

        int firstMonthId = firstCard.cardData.monthId;

        for (int col = 1; col < 4; col++)
        {
            Card card = gridManager.GetCard(row, col);
            if (card == null || card.cardData.isBonus || card.cardData.monthId != firstMonthId)
                return false;
        }

        return true;
    }

    bool CheckVerticalLine(int col)
    {
        Card firstCard = gridManager.GetCard(0, col);
        if (firstCard == null || firstCard.cardData.isBonus)
            return false;

        int firstMonthId = firstCard.cardData.monthId;

        for (int row = 1; row < 4; row++)
        {
            Card card = gridManager.GetCard(row, col);
            if (card == null || card.cardData.isBonus || card.cardData.monthId != firstMonthId)
                return false;
        }

        return true;
    }

    string GetJudgementText(int judgement)
    {
        switch (judgement)
        {
            case 0: return "훌륭해요";
            case 1: return "잘했어요";
            case 2: return "좋습니다";
            default: return "";
        }
    }
}