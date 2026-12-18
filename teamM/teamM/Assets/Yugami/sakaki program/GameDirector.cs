using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    [Header("カード管理")]
    public CardManager cardManager;

    [Header("HP表示")]
    public TMP_Text enemyHPText;
    public TMP_Text playerHPText;

    void Start()
    {
        UpdateHPText();
    }

    // HP表示を更新
    public void UpdateHPText()
    {
        if (cardManager == null)
            return;

        if (enemyHPText != null)
        {
            enemyHPText.text =
                "ENEMY HP : " + cardManager.enemyHP;
        }

        if (playerHPText != null)
        {
            playerHPText.text =
                "PLAYER HP : " + cardManager.playerHP;
        }
    }
}