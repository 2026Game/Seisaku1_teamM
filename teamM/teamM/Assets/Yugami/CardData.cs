using UnityEngine;

public enum CardType
{
    SimpleMagic,    // シンプル魔法
    ChargeMagic,    // ため魔法
    AttackBoost,    // 攻撃力2倍
    Fire,           // 炎
    Water,          // 水
    Grass,          // 草
    Light,          // 光
    Dark            // 闇
}

[System.Serializable]
public class CardData
{
    public string cardName;
    public CardType cardType;
    public int power;
    public string description;

    public CardData(
        string name,
        CardType type,
        int value,
        string explain)
    {
        cardName = name;
        cardType = type;
        power = value;
        description = explain;
    }
}
