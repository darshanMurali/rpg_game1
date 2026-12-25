using UnityEngine;

namespace Game.Enemies
{
    [CreateAssetMenu(fileName = "ShadowWolfStats", menuName = "Enemies/Shadow Wolf Stats")]
    public class ShadowWolfStatsSO : EnemyStatsSO
    {
        [Header("Lunge Attack")]
        [Min(0f)] public float lungeSpeed = 9f;
        [Min(0f)] public float lungeWindup = 0.2f;
        [Min(0.05f)] public float lungeDuration = 0.25f;
        [Min(0.1f)] public float lungeHitRadius = 0.6f;

        [Header("Low Flame Frenzy")]
        [Range(0f, 1f)] public float lowFlameThreshold = 0.35f;
        [Min(1f)] public float lowFlameSpeedMultiplier = 1.5f;
    }
}
