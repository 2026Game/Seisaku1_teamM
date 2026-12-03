using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardController : MonoBehaviour
{
    public Image cardImage;
    public TMP_Text cardNameText;
    public TMP_Text descriptionText;

    private Vector3 originalScale;
    private bool isSelected = false;

    public CardData cardData;

    void Start()
    {
        originalScale = transform.localScale;
    }

    // カード情報を設定
    public void SetCard(CardData data)
    {
        cardData = data;

        if (cardNameText != null)
        {
            cardNameText.text = data.cardName;
        }

        if (descriptionText != null)
        {
            descriptionText.text = data.description;
        }
    }

    // カードをクリック
    public void OnClickCard()
    {
        isSelected = !isSelected;

        if (isSelected)
        {
            transform.localScale = originalScale * 1.2f;
            Debug.Log(cardData.cardName + "を選択");
        }
        else
        {
            transform.localScale = originalScale;
            Debug.Log("選択解除");
        }
    }

    // 選択状態を取得
    public bool IsSelected()
    {
        return isSelected;
    }
}
