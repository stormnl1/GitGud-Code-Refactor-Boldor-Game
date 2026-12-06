using UnityEngine;
using UnityEngine.UI;

public class DashEnergyBar : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private PlayerController player;
    [SerializeField] private Image fillImage;

    private void Update()
    {
        slider.value = player.CurrentDashEnergy;

        if (player.CurrentDashEnergy < 50f)
        {
            fillImage.color = Color.red;
        }
        else
        {
            fillImage.color = Color.green;
        }
    }
}
