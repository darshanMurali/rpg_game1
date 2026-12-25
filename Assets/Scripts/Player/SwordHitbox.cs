using System.Collections.Generic;
using UnityEngine;
using Game.Enemies;
using Game.Flame;

namespace Game.Player
{
    /// <summary>
    /// Trigger hitbox enabled only during active sword swing frames.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class SwordHitbox : MonoBehaviour
    {
        private Collider2D hitboxCollider;
        private Transform ownerRoot;
        private PlayerFlameEnergy flameEnergy;

        private readonly HashSet<Collider2D> hitTargets = new HashSet<Collider2D>();
        private float currentDamage;
        private float flameRestoreAmount;
        private Vector2 attackDirection;
        private bool isActive;

        private void Awake()
        {
            hitboxCollider = GetComponent<Collider2D>();
            hitboxCollider.isTrigger = true;
            hitboxCollider.enabled = false;

            ownerRoot = transform.root;
            flameEnergy = GetComponentInParent<PlayerFlameEnergy>();
        }

        public void BeginSwing(float damage, Vector2 direction, float flamePerHit)
        {
            hitTargets.Clear();
            currentDamage = damage;
            attackDirection = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.right;
            flameRestoreAmount = flamePerHit;
            isActive = true;
            hitboxCollider.enabled = true;
        }

        public void EndSwing()
        {
            isActive = false;
            hitboxCollider.enabled = false;
            hitTargets.Clear();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!isActive) return;
            if (other.transform.IsChildOf(ownerRoot)) return;
            if (hitTargets.Contains(other)) return;

            IDamageable damageable = other.GetComponent<IDamageable>() ?? other.GetComponentInParent<IDamageable>();
            if (damageable == null) return;

            hitTargets.Add(other);
            damageable.TakeDamage(currentDamage, attackDirection);

            if (flameEnergy != null && flameRestoreAmount > 0f)
            {
                flameEnergy.RestoreEnergy(flameRestoreAmount);
            }
        }
    }
}
