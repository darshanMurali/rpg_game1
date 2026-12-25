using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Lightweight flame energy provider for testing or wiring into a game's flame system.
    /// </summary>
    public class FlameEnergyTracker : MonoBehaviour, IFlameEnergyProvider
    {
        [Range(0f, 1f)]
        [SerializeField] private float normalizedFlameEnergy = 1f;

        public float NormalizedFlameEnergy
        {
            get => normalizedFlameEnergy;
            set => normalizedFlameEnergy = Mathf.Clamp01(value);
        }
    }
}
