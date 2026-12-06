using UnityEngine;
using UnityEngine.UI;

public class DashEnergyBar : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private PlayerController player;

    private void Update()
    {
        slider.value = player.CurrentDashEnergy;
    }
}
