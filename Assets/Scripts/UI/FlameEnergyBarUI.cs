using UnityEngine;
using UnityEngine.UI;
using Game.Flame;

namespace Game.UI
{
    /// <summary>
    /// Updates a UGUI Image (Filled) or Slider to reflect PlayerFlameEnergy.
    /// </summary>
    public class FlameEnergyBarUI : MonoBehaviour
    {
        [SerializeField] private PlayerFlameEnergy flameEnergy;
        [SerializeField] private Image fillImage;
        [SerializeField] private Slider slider;

        private void OnEnable()
        {
            if (flameEnergy == null)
            {
                flameEnergy = FindFirstObjectByType<PlayerFlameEnergy>();
            }

            if (flameEnergy != null)
            {
                flameEnergy.OnEnergyChanged += HandleEnergyChanged;
                HandleEnergyChanged(flameEnergy.CurrentEnergy, flameEnergy.MaxEnergy);
            }
        }

        private void OnDisable()
        {
            if (flameEnergy != null)
            {
                flameEnergy.OnEnergyChanged -= HandleEnergyChanged;
            }
        }

        private void HandleEnergyChanged(float current, float max)
        {
            float normalized = max > 0f ? current / max : 0f;

            if (fillImage != null)
            {
                fillImage.fillAmount = normalized;
            }

            if (slider != null)
            {
                slider.value = normalized;
            }
        }
    }
}
