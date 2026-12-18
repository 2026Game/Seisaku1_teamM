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

    [Header("ゲーム管理")]
    public GameDirector gameDirector;

    // 画面に表示するカード
    public CardController[] cardSlots;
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

    // カードを使用
    // カードを使用
    public void UseCard(CardData card)
    {
        if (card == null)
            return;

        if (gameDirector == null || !gameDirector.CanPlay())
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

        // 使用したカードを山札のランダムな位置に戻す
        int randomIndex = Random.Range(0, deck.Count + 1);
        deck.Insert(randomIndex, card);

        // 新しいカードを引く
        DrawCard();

        // 手札を更新
        ShowHand();

        Debug.Log("プレイヤーHP：" + playerHP);
        Debug.Log("敵HP：" + enemyHP);
        gameDirector.OnCardUsed();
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
        gameDirector.OnCardUsed();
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