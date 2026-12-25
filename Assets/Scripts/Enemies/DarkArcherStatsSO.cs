using UnityEngine;

namespace Game.Enemies
{
    [CreateAssetMenu(fileName = "DarkArcherStats", menuName = "Enemies/Dark Archer Stats")]
    public class DarkArcherStatsSO : EnemyStatsSO
    {
        [Header("Spacing")]
        [Min(0f)] public float preferredMinDistance = 3.5f;
        [Min(0f)] public float preferredMaxDistance = 6.5f;
        [Min(0f)] public float retreatSpeedMultiplier = 0.85f;

        [Header("Ranged Attack")]
        [Min(0f)] public float fireWindup = 0.3f;
        [Min(0f)] public float attackRecovery = 0.25f;
        [Min(0.1f)] public float arrowSpeed = 10f;
        [Min(0.1f)] public float arrowLifetime = 3f;
    }
}
