using UnityEngine;

public class GameDirector : MonoBehaviour
{
    [Header("カード管理")]
    public CardManager cardManager;

    [Header("敵の設定")]
    public int[] enemyHPList = { 100, 150, 200 };
    public int[] enemyAttackList = { 15, 20, 25 };

    [Header("戦闘設定")]
    public int recoveryAmount = 50;
    public int maxFusionCount = 3;

    private int currentEnemyIndex = 0;
    private int fusionCount = 0;

    private bool gameEnd = false;

    void Start()
    {
        cardManager.enemyMaxHP = enemyHPList[0];
        cardManager.enemyHP = enemyHPList[0];

        Debug.Log("ゲーム開始！");
        Debug.Log("敵1が出現！");
    }

    public bool CanPlay()
    {
        return !gameEnd;
    }

    // プレイヤーがカードを使用した後
    public void OnCardUsed()
    {
        if (gameEnd)
            return;

        // 敵を倒した場合
        if (cardManager.enemyHP <= 0)
        {
            EnemyDefeated();
            return;
        }

        // 敵のターン
        int damage = enemyAttackList[currentEnemyIndex];

        cardManager.EnemyTurn(damage);

        // 毒などで敵が倒れた場合
        if (cardManager.enemyHP <= 0)
        {
            EnemyDefeated();
            return;
        }

        // プレイヤーが倒された場合
        if (cardManager.playerHP <= 0)
        {
            GameOver();
        }
    }

    // 敵を倒したとき
    void EnemyDefeated()
    {
        Debug.Log("敵を倒した！");

        currentEnemyIndex++;

        // すべての敵を倒した場合
        if (currentEnemyIndex >= enemyHPList.Length)
        {
            GameClear();
            return;
        }

        // プレイヤーのHPを50回復
        cardManager.playerHP += recoveryAmount;

        if (cardManager.playerHP > cardManager.playerMaxHP)
        {
            cardManager.playerHP = cardManager.playerMaxHP;
        }

        // 次の敵を出現
        cardManager.enemyMaxHP = enemyHPList[currentEnemyIndex];
        cardManager.enemyHP = cardManager.enemyMaxHP;

        // 状態異常をリセット
        cardManager.ResetEnemyStatus();

        // 融合回数をリセット
        fusionCount = 0;

        Debug.Log("次の敵が出現！");
        Debug.Log("敵HP：" + cardManager.enemyHP);
        Debug.Log("プレイヤーHP：" + cardManager.playerHP);
    }

    void GameOver()
    {
        gameEnd = true;
        Debug.Log("ゲームオーバー！");
    }

    void GameClear()
    {
        gameEnd = true;
        Debug.Log("ゲームクリア！");
    }
}