using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class Card : MonoBehaviour, IPointerClickHandler
{
    [Header("UI 요소")]
    public Image cardImage;

    [Header("카드 정보")]
    public CardData cardData;
    public int row;
    public int col;

    [Header("카드 뒤집기 설정")]
    [Range(0.1f, 1f)]
    public float flipDuration = 0.3f;

    [Header("사운드")]
    public AudioClip bonusCardClickSound;

    private bool isClickBlocked = false;

    void Awake()
    {
        if (cardImage == null)
        {
            cardImage = GetComponent<Image>();
        }

        if (cardImage != null)
        {
            cardImage.raycastTarget = true;
        }
    }

    public void Initialize(CardData data, int r, int c, int forceSpriteIndex = -1)
    {
        cardData = data;
        row = r;
        col = c;

        if (cardImage == null)
        {
            cardImage = GetComponent<Image>();
            if (cardImage == null)
            {
                cardImage = gameObject.AddComponent<Image>();
            }
        }

        if (cardImage != null)
        {
            cardImage.raycastTarget = true;
        }

        if (forceSpriteIndex >= 0 && !data.isBonus && cardImage != null)
        {
            cardImage.sprite = data.cardSprites[forceSpriteIndex];
        }
        else
        {
            UpdateVisual();
        }
    }

    public void ChangeCard(CardData newData, int spriteIndex = -1, bool withAnimation = true)
    {
        if (withAnimation)
        {
            StartCoroutine(FlipCardAnimation(newData, spriteIndex));
        }
        else
        {
            ChangeCardImmediate(newData, spriteIndex);
        }
    }

    public void ChangeCard(CardData newData, int spriteIndex, bool withAnimation, System.Action onComplete)
    {
        if (withAnimation)
        {
            StartCoroutine(FlipCardAnimationWithCallback(newData, spriteIndex, onComplete));
        }
        else
        {
            ChangeCardImmediate(newData, spriteIndex);
            onComplete?.Invoke();
        }
    }

    void ChangeCardImmediate(CardData newData, int spriteIndex)
    {
        cardData = newData;

        if (spriteIndex >= 0 && spriteIndex < cardData.cardSprites.Length)
        {
            cardImage.sprite = cardData.cardSprites[spriteIndex];
        }
        else
        {
            UpdateVisual();
        }
    }

    IEnumerator FlipCardAnimation(CardData newData, int spriteIndex)
    {
        float elapsed = 0f;
        Sprite newSprite = null;

        if (spriteIndex >= 0 && spriteIndex < newData.cardSprites.Length)
        {
            newSprite = newData.cardSprites[spriteIndex];
        }
        else
        {
            if (newData.isBonus)
            {
                newSprite = newData.cardSprites[0];
            }
            else
            {
                int randomIndex = Random.Range(0, newData.cardSprites.Length);
                newSprite = newData.cardSprites[randomIndex];
            }
        }

        bool spriteChanged = false;

        while (elapsed < flipDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / flipDuration;

            float rotationY = Mathf.Lerp(0, 180, progress);
            float scaleX = Mathf.Abs(Mathf.Cos(rotationY * Mathf.Deg2Rad));

            transform.localScale = new Vector3(scaleX, 1, 1);

            if (progress >= 0.5f && !spriteChanged)
            {
                cardData = newData;
                cardImage.sprite = newSprite;
                spriteChanged = true;
            }

            yield return null;
        }

        cardData = newData;
        cardImage.sprite = newSprite;
        transform.localScale = Vector3.one;
    }

    IEnumerator FlipCardAnimationWithCallback(CardData newData, int spriteIndex, System.Action onComplete)
    {
        yield return StartCoroutine(FlipCardAnimation(newData, spriteIndex));
        onComplete?.Invoke();
    }

    void UpdateVisual()
    {
        if (cardImage != null && cardData != null)
        {
            if (cardData.isBonus)
            {
                cardImage.sprite = cardData.cardSprites[0];
            }
            else
            {
                int randomIndex = Random.Range(0, cardData.cardSprites.Length);
                cardImage.sprite = cardData.cardSprites[randomIndex];
            }
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isClickBlocked) return;

        if (cardData != null && cardData.isBonus)
        {
            if (bonusCardClickSound != null && SFXManager.Instance != null)
            {
                SFXManager.Instance.PlayOneShot(bonusCardClickSound);
            }
        }

        if (GameManager.Instance != null && GameManager.Instance.gridManager != null)
        {
            GameManager.Instance.gridManager.OnCardClicked(this);
        }
    }

    public void BlockClickTemporarily(float duration)
    {
        if (!isClickBlocked)
        {
            StartCoroutine(BlockClickCoroutine(duration));
        }
    }

    IEnumerator BlockClickCoroutine(float duration)
    {
        isClickBlocked = true;
        yield return new WaitForSeconds(duration);
        isClickBlocked = false;
    }
}