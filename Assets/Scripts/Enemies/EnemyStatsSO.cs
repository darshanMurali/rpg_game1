using UnityEngine;

namespace Game.Enemies
{
    public enum EnemyState
    {
        Idle = 0,
        Walk = 1,
        Attack = 2,
        Hurt = 3,
        Death = 4
    }

    /// <summary>
    /// Base stats shared by all enemy types.
    /// </summary>
    public abstract class EnemyStatsSO : ScriptableObject
    {
        [Header("Identity")]
        public string enemyName = "Enemy";

        [Header("Vitals")]
        [Min(1f)] public float maxHealth = 50f;
        [Min(0f)] public float hurtDuration = 0.25f;
        [Min(0f)] public float deathDuration = 0.6f;
        [Min(0f)] public float invulnerabilityDuration = 0.2f;
        [Min(0f)] public float knockbackForce = 6f;

        [Header("Movement & Detection")]
        [Min(0f)] public float moveSpeed = 3f;
        [Min(0f)] public float chaseRange = 8f;
        [Min(0f)] public float attackRange = 1.5f;

        [Header("Combat")]
        [Min(0f)] public float attackDamage = 10f;
        [Min(0f)] public float attackCooldown = 1.2f;
    }
}
