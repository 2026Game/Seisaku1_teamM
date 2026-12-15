using UnityEngine;
using System.Collections.Generic;

public class CardManager : MonoBehaviour
{
    // カードの一覧
    private List<CardData> allCards = new List<CardData>();

    // プレイヤーの手札
    public List<CardData> playerHand = new List<CardData>();

    // まだ引いていないカード
    private List<CardData> deck = new List<CardData>();

    // 画面に表示するカード
    public CardController[] cardSlots;
    void Start()
    {
        CreateCards();

        // カードをシャッフル
        ShuffleDeck();

        // 最初に5枚配る
        for (int i = 0; i < 5; i++)
        {
            DrawCard();
        }

        ShowHand();
    }

    // カードを作成
    void CreateCards()
    {
        allCards.Add(new CardData(
            "シンプル魔法",
            CardType.SimpleMagic,
            10,
            "敵に10ダメージ"
        ));

        allCards.Add(new CardData(
            "ため魔法",
            CardType.ChargeMagic,
            25,
            "1ターンためて25ダメージ"
        ));

        allCards.Add(new CardData(
            "攻撃増加魔法",
            CardType.AttackBoost,
            2,
            "攻撃力を2倍にする"
        ));

        allCards.Add(new CardData(
            "炎魔法",
            CardType.Fire,
            2,
            "敵の攻撃力を半減"
        ));

        allCards.Add(new CardData(
            "水魔法",
            CardType.Water,
            2,
            "敵の防御力を半減"
        ));

        allCards.Add(new CardData(
            "草魔法",
            CardType.Grass,
            2,
            "自分の防御力を2倍"
        ));

        allCards.Add(new CardData(
            "光魔法",
            CardType.Light,
            20,
            "HPを20回復"
        ));

        allCards.Add(new CardData(
            "闇魔法",
            CardType.Dark,
            5,
            "毎ターン5ダメージ"
        ));

        // 山札にカードを追加
        deck.AddRange(allCards);
    }

    // カードをシャッフル
    void ShuffleDeck()
    {
        for (int i = 0; i < deck.Count; i++)
        {
            int randomIndex = Random.Range(i, deck.Count);

            CardData temp = deck[i];
            deck[i] = deck[randomIndex];
            deck[randomIndex] = temp;
        }
    }

    // カードを1枚引く
    public void DrawCard()
    {
        if (deck.Count <= 0)
        {
            Debug.Log("山札がありません");
            return;
        }

        CardData card = deck[0];

        playerHand.Add(card);
        deck.RemoveAt(0);

        Debug.Log("カードを引いた：" + card.cardName);
    }


    void ShowHand()
    {
        for (int i = 0; i < cardSlots.Length; i++)
        {
            if (i < playerHand.Count)
            {
                cardSlots[i].gameObject.SetActive(true);

                // カード情報を設定
                cardSlots[i].SetCard(playerHand[i]);
            }
            else
            {
                cardSlots[i].gameObject.SetActive(false);
            }
        }

        Debug.Log("手札を画面に表示しました");
    }


    // 現在の手札枚数
    public int HandCount()
    {
        return playerHand.Count;
    }
}
