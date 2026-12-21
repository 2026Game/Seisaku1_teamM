using UnityEngine;

public enum CardType
{
    Fire,  // 炎
    Water, // 水
    Grass, // 草
    Light, // 光
    Dark   // 闇
}

[System.Serializable]
public class CardData
{
    public string cardName;
    public CardType cardType;
    public int power;
    public string description;

    // カードの画像
    public Sprite cardSprite;
    public bool isFusion = false;
    
    // 融合前のカードを保存
    public CardData fusionCard1;
    public CardData fusionCard2;

    public CardData(string name, CardType type, int value, string explain, Sprite sprite = null)
    {
        cardName = name;
        cardType = type;
        power = value;
        description = explain;
        cardSprite = sprite;
    }
}