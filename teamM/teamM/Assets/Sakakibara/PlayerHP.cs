using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PlayerHP : MonoBehaviour
{
    [SerializeField] private Slider hpBar;

    [SerializeField] private int maxHP = 150;

    private int currentHP;

    void Start()
    {
        currentHP = maxHP;

        hpBar.maxValue = maxHP;
        hpBar.value = currentHP;
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            TakeDamage(10);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;

        currentHP = Mathf.Clamp(currentHP, 0, maxHP);

        hpBar.value = currentHP;
    }
}
