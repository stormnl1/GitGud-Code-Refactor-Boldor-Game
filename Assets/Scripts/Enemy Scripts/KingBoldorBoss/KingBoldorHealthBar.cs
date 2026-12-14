using UnityEngine;
using UnityEngine.UI;

public class KingBoldorHealthBar : MonoBehaviour
{
    [SerializeField] private Slider healthBar;
    [SerializeField] private KingBoldorController boss;

    private void Start()
    {
        healthBar.minValue = 0;
        healthBar.maxValue = boss.MaxHealth;
        healthBar.value = boss.CurrentHealth;
    }
    private void Update()
    {
        healthBar.value = boss.CurrentHealth;
    }
}
