using UnityEngine;

[CreateAssetMenu(fileName = "CardData", menuName = "Hwatu/CardData")]
public class CardData : ScriptableObject
{
    [Header("기본 정보")]
    public string cardName;
    public int monthId;

    [Header("카드 스프라이트")]
    public Sprite[] cardSprites = new Sprite[4];

    public Sprite cardSprite
    {
        get
        {
            return cardSprites != null && cardSprites.Length > 0
                ? cardSprites[0]
                : null;
        }
    }

    [Header("보너스 패 여부")]
    public bool isBonus = false;
    public BonusType bonusType;
}

public enum BonusType
{
    None,
    TimeAdd,
    RemoveMinimum,
    FeverPlus,
    InstantFever,
    DoubleScore
}
