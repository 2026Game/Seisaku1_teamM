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

    private Vector3 originalPosition;

    void Awake()
    {
        cardManager = FindObjectOfType<CardManager>();
        originalPosition = transform.localPosition;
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

    // 融合選択中の見た目を変更
    public void SetFusionSelected(bool selected)
    {
        if (selected)
        {
            transform.localPosition = originalPosition + new Vector3(0, 30, 0);
        }
        else
        {
            transform.localPosition = originalPosition;
        }
    }

    // カードをクリックしたとき
    public void OnPointerClick(PointerEventData eventData)
    {
        if (cardData == null)
        {
            Debug.LogError("カードデータがありません！");
            return;
        }

        if (cardManager == null)
        {
            cardManager = FindObjectOfType<CardManager>();
        }

        if (cardManager == null)
        {
            Debug.LogError("CardManagerが見つかりません！");
            return;
        }

        // 左クリック：カード使用
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            Debug.Log(cardData.cardName + "を使用！");
            cardManager.UseCard(cardData);
        }

        // 右クリック：融合用に選択
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            Debug.Log(cardData.cardName + "を融合用に選択！");
            cardManager.SelectFusionCard(cardData);
        }
    }
}
