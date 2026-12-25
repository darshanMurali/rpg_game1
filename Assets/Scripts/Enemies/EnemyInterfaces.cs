using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Contract for entities that can receive damage.
    /// </summary>
    public interface IDamageable
    {
        void TakeDamage(float amount, Vector2 hitDirection);
    }

    /// <summary>
    /// Provides normalized flame energy in the range [0, 1].
    /// </summary>
    public interface IFlameEnergyProvider
    {
        float NormalizedFlameEnergy { get; }
    }
}
