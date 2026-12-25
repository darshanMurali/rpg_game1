using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Game.Enemies;

namespace Game.Flame
{
    /// <summary>
    /// Manages player flame energy (0-100), slow drain, campfire refill, and warm Point Light 2D scaling.
    /// Implements IFlameEnergyProvider so ShadowWolfAI reacts to low flame energy.
    /// </summary>
    public class PlayerFlameEnergy : MonoBehaviour, IFlameEnergyProvider
    {
        [Header("Flame Energy (0-100)")]
        [Min(1f)]
        [SerializeField] private float maxEnergy = 100f;
        [SerializeField] private float startingEnergy = 100f;

        [Tooltip("Energy lost per second while away from a campfire.")]
        [Min(0f)]
        [SerializeField] private float drainRate = 2f;

        [Tooltip("Energy gained per second while standing near a campfire.")]
        [Min(0f)]
        [SerializeField] private float refillRate = 25f;

        [Header("Player Point Light 2D")]
        [SerializeField] private Light2D playerPointLight;
        [Tooltip("Outer radius kept at 0 energy so the player always has a tiny glow.")]
        [Min(0.1f)]
        [SerializeField] private float minLightRadius = 1.2f;
        [Min(0.1f)]
        [SerializeField] private float maxLightRadius = 6.5f;
        [Min(0f)]
        [SerializeField] private float minLightIntensity = 0.35f;
        [Min(0f)]
        [SerializeField] private float maxLightIntensity = 1.4f;

        private float currentEnergy;
        private int activeCampfireCount;

        public float CurrentEnergy => currentEnergy;
        public float MaxEnergy => maxEnergy;
        public float NormalizedFlameEnergy => maxEnergy > 0f ? currentEnergy / maxEnergy : 0f;

        public event Action<float, float> OnEnergyChanged;

        private void Awake()
        {
            currentEnergy = Mathf.Clamp(startingEnergy, 0f, maxEnergy);
            UpdateLight();
        }

        private void Start()
        {
            OnEnergyChanged?.Invoke(currentEnergy, maxEnergy);
        }

        private void Update()
        {
            float previous = currentEnergy;

            if (activeCampfireCount > 0)
            {
                currentEnergy = Mathf.Min(maxEnergy, currentEnergy + refillRate * Time.deltaTime);
            }
            else
            {
                currentEnergy = Mathf.Max(0f, currentEnergy - drainRate * Time.deltaTime);
            }

            if (!Mathf.Approximately(previous, currentEnergy))
            {
                UpdateLight();
                OnEnergyChanged?.Invoke(currentEnergy, maxEnergy);
            }
        }

        public void EnterCampfireZone()
        {
            activeCampfireCount++;
        }

        public void ExitCampfireZone()
        {
            activeCampfireCount = Mathf.Max(0, activeCampfireCount - 1);
        }

        public void RestoreEnergy(float amount)
        {
            if (amount <= 0f) return;

            float previous = currentEnergy;
            currentEnergy = Mathf.Min(maxEnergy, currentEnergy + amount);
            if (!Mathf.Approximately(previous, currentEnergy))
            {
                UpdateLight();
                OnEnergyChanged?.Invoke(currentEnergy, maxEnergy);
            }
        }

        public void RefillFull()
        {
            RestoreEnergy(maxEnergy);
        }

        public bool CanAfford(float cost)
        {
            return currentEnergy >= cost;
        }

        public bool TryConsumeEnergy(float cost)
        {
            if (cost <= 0f) return true;
            if (currentEnergy < cost) return false;

            currentEnergy = Mathf.Max(0f, currentEnergy - cost);
            UpdateLight();
            OnEnergyChanged?.Invoke(currentEnergy, maxEnergy);
            return true;
        }

        private void UpdateLight()
        {
            if (playerPointLight == null) return;

            float t = NormalizedFlameEnergy;
            playerPointLight.pointLightOuterRadius = Mathf.Lerp(minLightRadius, maxLightRadius, t);
            playerPointLight.intensity = Mathf.Lerp(minLightIntensity, maxLightIntensity, t);
        }
    }
}
