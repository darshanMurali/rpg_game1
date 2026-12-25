using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Linear projectile fired by DarkArcherAI using arrow.png.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class ArrowProjectile : MonoBehaviour
    {
        private Rigidbody2D rb;
        private Vector2 direction;
        private float speed;
        private float damage;
        private float lifeTimer;
        private GameObject owner;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            Collider2D col = GetComponent<Collider2D>();
            col.isTrigger = true;
        }

        public void Initialize(Vector2 dir, float moveSpeed, float hitDamage, float lifetime, GameObject shooter)
        {
            direction = dir.normalized;
            speed = moveSpeed;
            damage = hitDamage;
            lifeTimer = lifetime;
            owner = shooter;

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
            if (other.gameObject == owner) return;
            if (other.GetComponentInParent<EnemyBase>() != null) return;
            if (other.GetComponent<ArrowProjectile>() != null) return;

            IDamageable damageable = other.GetComponent<IDamageable>() ?? other.GetComponentInParent<IDamageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(damage, direction);
            }

            Destroy(gameObject);
        }
    }
}
