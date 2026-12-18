using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class CardController : MonoBehaviour, IPointerClickHandler
{
    public Image cardImage;
    public TMP_Text cardNameText;
    public TMP_Text descriptionText;

    public CardData cardData;

    private CardManager cardManager;

    void Awake()
    {
        cardManager = FindObjectOfType<CardManager>();
    }

    // カード情報を設定
    public void SetCard(CardData data, Sprite sprite)
    {
        cardData = data;

        if (cardImage != null)
            cardImage.sprite = sprite;

        if (cardNameText != null)
            cardNameText.text = data.cardName;

        if (descriptionText != null)
            descriptionText.text = data.description;
    }

    // カードをクリックしたとき
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("カードがクリックされた！");

        // カードデータを確認
        if (cardData == null)
        {
            Debug.LogError("カードデータがありません！");
            return;
        }

        Debug.Log("カード名：" + cardData.cardName);

        // CardManagerを取得
        if (cardManager == null)
        {
            cardManager = FindObjectOfType<CardManager>();
        }

        if (cardManager == null)
        {
            Debug.LogError("CardManagerが見つかりません！");
            return;
        }

        Debug.Log(cardData.cardName + "がクリックされた！");

        // カードを使用
        cardManager.UseCard(cardData);
    }
}
