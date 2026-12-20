using UnityEngine;

public enum CardType
{
    Fire,  // ‰Š
    Water, // …
    Grass, // ‘
    Light, // Œõ
    Dark   // ˆÅ
}

[System.Serializable]
public class CardData
{
    public string cardName;
    public CardType cardType;
    public int power;
    public string description;

    // ƒJ[ƒh‚Ì‰æ‘œ
    public Sprite cardSprite;

    public CardData(string name, CardType type, int value, string explain, Sprite sprite = null)
    {
        cardName = name;
        cardType = type;
        power = value;
        description = explain;
        cardSprite = sprite;
    }
}