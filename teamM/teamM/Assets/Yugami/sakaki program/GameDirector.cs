using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameDirector : MonoBehaviour
{
    [Header("HP管理")]
    public int playerHP = 150;
    public int playerMaxHP = 150;

    public int enemyHP = 100;
    public int enemyMaxHP = 100;

    [Header("HP表示")]
    public TMP_Text enemyHPText;
    public TMP_Text playerHPText;

    [Header("HPゲージ")]
    public Slider playerHPSlider;
    public Slider enemyHPSlider;

    [Header("ターン管理")]
    public bool isPlayerTurn = true;
    public int enemyAttackDamage = 15;

    [Header("カード管理")]
    public CardManager cardManager;

    void Start()
    {
        UpdateHPText();
    }

    // 敵にダメージ
    public void DamageEnemy(int damage)
    {
        enemyHP = Mathf.Clamp(enemyHP - damage, 0, enemyMaxHP);

        UpdateHPText();

        if (enemyHP <= 0)
        {
            Debug.Log("敵を倒した！");
        }
    }

    // プレイヤーにダメージ
    public void DamagePlayer(int damage)
    {
        playerHP = Mathf.Clamp(playerHP - damage, 0, playerMaxHP);

        UpdateHPText();

        if (playerHP <= 0)
        {
            Debug.Log("プレイヤー敗北！");
        }
    }

    // プレイヤーを回復
    public void HealPlayer(int amount)
    {
        playerHP = Mathf.Clamp(playerHP + amount, 0, playerMaxHP);

        UpdateHPText();
    }

    // HP表示更新
    public void UpdateHPText()
    {
        if (enemyHPText != null)
        {
            enemyHPText.text = "ENEMY HP : " + enemyHP;
        }

        if (playerHPText != null)
        {
            playerHPText.text = "PLAYER HP : " + playerHP;
        }

        if (playerHPSlider != null)
        {
            playerHPSlider.maxValue = playerMaxHP;
            playerHPSlider.value = playerHP;
        }

        if (enemyHPSlider != null)
        {
            enemyHPSlider.maxValue = enemyMaxHP;
            enemyHPSlider.value = enemyHP;
        }
    }

    // 敵のターンを実行
    public void StartEnemyTurn()
    {
        if (!isPlayerTurn)
            return;

        isPlayerTurn = false;

        Debug.Log("敵のターン開始！");

        if (cardManager != null)
        {
            cardManager.EnemyTurn(enemyAttackDamage);
        }
        isPlayerTurn = true;

        Debug.Log("プレイヤーのターン開始！");
    }
}