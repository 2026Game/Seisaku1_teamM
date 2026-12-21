using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
public class CardManager : MonoBehaviour
{
    // カードの一覧
    private List<CardData> allCards = new List<CardData>();

    // プレイヤーの手札
    public List<CardData> playerHand = new List<CardData>();

    // 山札
    private List<CardData> deck = new List<CardData>();

    // 画面に表示するカード
    public CardController[] cardSlots;

    // 融合用に選択したカード
    private CardData selectedFusionCard = null;

    [Header("ゲーム管理")]
    public GameDirector gameDirector;

    [Header("プレイヤー・敵のHP")]
    public int playerHP = 150;
    public int playerMaxHP = 150;

    public int enemyHP = 100;
    public int enemyMaxHP = 100;

    [Header("カード効果")]
    private int barrierCount = 0;
    private bool enemySkipTurn = false;
    private bool enemyPoison = false;
    
    [Header("カード画像")]
    public Sprite fireSprite;
    public Sprite waterSprite;
    public Sprite grassSprite;
    public Sprite lightSprite;
    public Sprite darkSprite;
    
    [Header("融合カード画像")]
    public Sprite firewaterSprite;
    public Sprite firegrassSprite;
    public Sprite watergrassSprite;
    public Sprite waterlightSprite;
    public Sprite grasslightSprite;
    public Sprite grassdarkSprite;
    public Sprite lightdarkSprite;
    public Sprite lightfireSprite;
    public Sprite darkfireSprite;
    public Sprite darkwaterSprite;
    
    [Header("HP表示")]
    public TMP_Text playerHPText;
    public TMP_Text enemyHPText;
    
    [Header("HPゲージ")]
    public Slider playerHPSlider;
    public Slider enemyHPSlider;
    void Start()
    {
        CreateCards();

        // 山札をシャッフル
        ShuffleDeck();

        // 最初に3枚引く
        for (int i = 0; i < 3; i++)
        {
            DrawCard();
        }

        ShowHand();
        UpdateHPText();
    }

    // カードを作成
    void CreateCards()
    {
        allCards.Add(new CardData(
            "炎",
            CardType.Fire,
            30,
            "敵に30ダメージ"
        ));

        allCards.Add(new CardData(
            "水",
            CardType.Water,
            2,
            "敵の攻撃を2回無効化"
        ));

        allCards.Add(new CardData(
            "草",
            CardType.Grass,
            10,
            "敵に10ダメージ＋1ターン行動不能"
        ));

        allCards.Add(new CardData(
            "光",
            CardType.Light,
            40,
            "自分のHPを40回復"
        ));

        allCards.Add(new CardData(
            "闇",
            CardType.Dark,
            5,
            "敵に毒を付与"
        ));

        // 5種類を山札に追加
        deck.AddRange(allCards);
    }

    // 山札をシャッフル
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

    // 融合用カードを選択
    public void SelectFusionCard(CardData card)
    {
        // まだ何も選択していない
        if (selectedFusionCard == null)
        {
            selectedFusionCard = card;

            foreach (CardController slot in cardSlots)
            {
                if (slot.cardData == card)
                {
                    slot.SetFusionSelected(true);
                    break;
                }
            }

            Debug.Log("融合1枚目：" + card.cardName);
            return;
        }

        // 同じカードを選択したらキャンセル
        if (selectedFusionCard == card)
        {
            selectedFusionCard = null;

            foreach (CardController slot in cardSlots)
            {
                slot.SetFusionSelected(false);
            }

            Debug.Log("融合をキャンセルしました");
            return;
        }

        // 2枚目を選択
        Debug.Log("融合するカード：" +
            selectedFusionCard.cardName + " ＋ " + card.cardName);

        // 融合処理を実行
        FuseCards(selectedFusionCard, card);

        // 選択状態を解除
        selectedFusionCard = null;

        foreach (CardController slot in cardSlots)
        {
            slot.SetFusionSelected(false);
        }
    }

    void FuseCards(CardData card1, CardData card2)
    {
        // 融合カード同士は融合できない
        if (card1.isFusion || card2.isFusion)
        {
            Debug.Log("融合カードは融合できません");
            return;
        }

        // 融合カードを生成
        CardData fusionCard = new CardData(
            card1.cardName + "＆" + card2.cardName,
            card1.cardType,
            50,
            "融合カード"
        );

        fusionCard.isFusion = true;

        // 融合前のカードを保存
        fusionCard.fusionCard1 = card1;
        fusionCard.fusionCard2 = card2;

        // 元のカードを手札から削除
        playerHand.Remove(card1);
        playerHand.Remove(card2);

        // 融合カードを追加
        playerHand.Add(fusionCard);

        // 山札から1枚補充
        DrawCard();

        ShowHand();

        Debug.Log("融合成功：" + fusionCard.cardName);
    }

    // カードを使用
    public void UseCard(CardData card)
    {
        if (card == null)
            return;

        if (!playerHand.Remove(card))
            return;

        Debug.Log(card.cardName + "を使用！");

        // カードの効果
        switch (card.cardType)
        {
            case CardType.Fire:
                enemyHP -= 30;
                Debug.Log("炎！敵に30ダメージ！");
                break;

            case CardType.Water:
                barrierCount += 2;
                Debug.Log("水！敵の攻撃を2回無効化！");
                break;

            case CardType.Grass:
                enemyHP -= 10;
                enemySkipTurn = true;
                Debug.Log("草！敵に10ダメージ＋1ターン行動不能！");
                break;

            case CardType.Light:
                playerHP += 40;

                if (playerHP > playerMaxHP)
                    playerHP = playerMaxHP;

                Debug.Log("光！HPを40回復！");
                break;

            case CardType.Dark:
                if (enemyPoison)
                {
                    enemyHP -= 20;
                    Debug.Log("闇！毒状態の敵に20ダメージ！");
                }
                else
                {
                    enemyPoison = true;
                    Debug.Log("闇！敵を毒状態にした！");
                }
                break;
               
        }

        // 敵のHPが0以下にならないようにする
        if (enemyHP < 0)
            enemyHP = 0;
        if (enemyHP == 0)
        {
            Debug.Log("敵を倒した！");
        }

        // 使用したカードを山札に戻す
        if (card.isFusion)
        {
            // 融合カードなら元の2枚に分解
            if (card.fusionCard1 != null && card.fusionCard2 != null)
            {
                deck.Insert(Random.Range(0, deck.Count + 1), card.fusionCard1);
                deck.Insert(Random.Range(0, deck.Count + 1), card.fusionCard2);

                Debug.Log("融合カードを分解して山札に戻しました！");
            }
        }
        else
        {
            // 通常カードならそのまま戻す
            deck.Insert(Random.Range(0, deck.Count + 1), card);
        }

        // 新しいカードを引く
        DrawCard();

        // 手札を更新
        ShowHand();

        Debug.Log("プレイヤーHP：" + playerHP);
        Debug.Log("敵HP：" + enemyHP);
        if (gameDirector != null)
        {
            gameDirector.UpdateHPText();
        }
    }

    // 敵のターン
    public void EnemyTurn(int damage)
    {

        // 敵が倒されていたら行動しない
        if (enemyHP <= 0)
            return;

        // 毒ダメージ
        if (enemyPoison)
        {
            enemyHP -= 5;

            Debug.Log("毒ダメージ！敵に5ダメージ！");

            if (enemyHP <= 0)
            {
                enemyHP = 0;
                Debug.Log("毒で敵を倒した！");
                return;
            }
        }

        // 草による行動不能
        if (enemySkipTurn)
        {
            enemySkipTurn = false;
            Debug.Log("敵は行動できない！");
            return;
        }

        // 水によるバリア
        if (barrierCount > 0)
        {
            barrierCount--;
            Debug.Log("バリア発動！敵の攻撃を無効化！");
            return;
        }

        playerHP -= damage;

        if (playerHP < 0)
            playerHP = 0;

        Debug.Log("敵の攻撃！プレイヤーに" + damage + "ダメージ！");
        Debug.Log("プレイヤーHP：" + playerHP);
    }

    // 融合カードの画像を取得
    Sprite GetFusionSprite(CardData card)
    {
        string name = card.cardName;

        // 炎＋水
        if (name == "炎＆水" || name == "水＆炎")
            return firewaterSprite;

        // 炎＋草
        if (name == "炎＆草" || name == "草＆炎")
            return firegrassSprite;

        // 水＋草
        if (name == "水＆草" || name == "草＆水")
            return watergrassSprite;

        // 水＋光
        if (name == "水＆光" || name == "光＆水")
            return waterlightSprite;

        // 草＋光
        if (name == "草＆光" || name == "光＆草")
            return grasslightSprite;

        // 草＋闇
        if (name == "草＆闇" || name == "闇＆草")
            return grassdarkSprite;

        // 光＋闇
        if (name == "光＆闇" || name == "闇＆光")
            return lightdarkSprite;

        // 光＋炎
        if (name == "光＆炎" || name == "炎＆光")
            return lightfireSprite;

        // 闇＋炎
        if (name == "闇＆炎" || name == "炎＆闇")
            return darkfireSprite;

        // 闇＋水
        if (name == "闇＆水" || name == "水＆闇")
            return darkwaterSprite;

        return null;
    }

    // 手札を画面に表示
    void ShowHand()
    {
        for (int i = 0; i < cardSlots.Length; i++)
        {
            if (i < playerHand.Count)
            {
                cardSlots[i].gameObject.SetActive(true);

                CardData data = playerHand[i];

                // カードの種類に合わせて画像を設定
                Sprite sprite = null;

                if (data.isFusion)
                {
                    // 融合カード
                    sprite = GetFusionSprite(data);
                }
                else
                {
                    // 通常カード
                    switch (data.cardType)
                    {
                        case CardType.Fire:
                            sprite = fireSprite;
                            break;

                        case CardType.Water:
                            sprite = waterSprite;
                            break;

                        case CardType.Grass:
                            sprite = grassSprite;
                            break;

                        case CardType.Light:
                            sprite = lightSprite;
                            break;

                        case CardType.Dark:
                            sprite = darkSprite;
                            break;
                    }
                }

                // カード情報と画像を設定
                cardSlots[i].SetCard(data, sprite);
            }
            else
            {
                cardSlots[i].gameObject.SetActive(false);
            }
        }

        Debug.Log("手札を更新しました");
    }
  
    // HPを画面に表示
    void UpdateHPText()
    {
        // プレイヤーHP
        if (playerHPText != null)
        {
            playerHPText.text =
                "プレイヤー HP：" + playerHP + " / " + playerMaxHP;
        }

        if (playerHPSlider != null)
        {
            playerHPSlider.maxValue = playerMaxHP;
            playerHPSlider.value = playerHP;
        }

        // 敵HP
        if (enemyHPText != null)
        {
            enemyHPText.text =
                "敵 HP：" + enemyHP + " / " + enemyMaxHP;
        }

        if (enemyHPSlider != null)
        {
            enemyHPSlider.maxValue = enemyMaxHP;
            enemyHPSlider.value = enemyHP;
        }
    }

    // 現在の手札枚数
    public int HandCount()
    {
        return playerHand.Count;
    }

    public void ResetEnemyStatus()
    {
        barrierCount = 0;
        enemySkipTurn = false;
        enemyPoison = false;
    }
}