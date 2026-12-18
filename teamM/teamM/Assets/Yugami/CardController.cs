using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardController : MonoBehaviour
{
    public Image cardImage;
    public TMP_Text cardNameText;
    public TMP_Text descriptionText;

    public CardData cardData;

    private CardManager cardManager;

    // カード情報を設定
    public void SetCard(CardData data, Sprite sprite)
    {
        cardData = data;

        if (cardImage != null)
            cardImage.sprite = sprite;

        // カード名は表示しない
        if (cardNameText != null)
            cardNameText.gameObject.SetActive(false);

        // カードの説明だけ表示する
        if (descriptionText != null)
            descriptionText.text = data.description;
    }

    // カードをクリックしたとき
    public void OnClickCard()
    {
        if (cardData == null)
            return;

        if (cardManager == null)
            cardManager = FindObjectOfType<CardManager>();

        if (cardManager == null)
            return;

        cardManager.UseCard(cardData);
    }
}
