using UnityEngine;
using Game.Enemies;

namespace Game.Player
{
    /// <summary>
    /// Golden flame wave projectile that travels in a straight line and damages the first enemy it hits.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class FlameWaveProjectile : MonoBehaviour
    {
        private Rigidbody2D rb;
        private Vector2 direction;
        private float speed;
        private float damage;
        private float lifeTimer;
        private GameObject owner;
        private bool hasHit;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            Collider2D col = GetComponent<Collider2D>();
            col.isTrigger = true;
        }

        public void Initialize(Vector2 dir, float moveSpeed, float hitDamage, float lifetime, GameObject caster)
        {
            direction = dir.sqrMagnitude > 0.001f ? dir.normalized : Vector2.right;
            speed = moveSpeed;
            damage = hitDamage;
            lifeTimer = lifetime;
            owner = caster;

            transform.right = direction;
            rb.linearVelocity = direction * speed;
        }

        private void Update()
        {
            lifeTimer -= Time.deltaTime;
            if (lifeTimer <= 0f)
            {
                Destroy(gameObject);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (hasHit) return;
            if (other.gameObject == owner || (owner != null && other.transform.IsChildOf(owner.transform))) return;

            IDamageable damageable = other.GetComponent<IDamageable>() ?? other.GetComponentInParent<IDamageable>();
            if (damageable != null)
            {
                hasHit = true;
                damageable.TakeDamage(damage, direction);
                Destroy(gameObject);
                return;
            }

            if (!other.isTrigger)
            {
                Destroy(gameObject);
            }
        }
    }
}
