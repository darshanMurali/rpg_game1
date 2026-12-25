using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Shared state machine, health, sprite mirroring, and animator driver for top-down 2D enemies.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(SpriteRenderer))]
    public abstract class EnemyBase : MonoBehaviour, IDamageable
    {
        private static readonly int StateHash = Animator.StringToHash("State");

        [Header("Target")]
        [SerializeField] private Transform target;
        [SerializeField] private string playerTag = "Player";

        protected Rigidbody2D Rb { get; private set; }
        protected Collider2D Col { get; private set; }
        protected SpriteRenderer SpriteRenderer { get; private set; }
        protected Animator Animator { get; private set; }

        public EnemyState CurrentState { get; private set; } = EnemyState.Idle;
        protected Transform Target => target;
        protected float CooldownTimer { get; set; }

        private float currentHealth;
        private float stateTimer;
        private float invulnTimer;
        private Vector2 knockbackVelocity;
        private bool isDead;

        protected abstract EnemyStatsSO BaseStats { get; }

        protected virtual void Awake()
        {
            Rb = GetComponent<Rigidbody2D>();
            Col = GetComponent<Collider2D>();
            SpriteRenderer = GetComponent<SpriteRenderer>();
            Animator = GetComponent<Animator>();

            Rb.gravityScale = 0f;
            Rb.freezeRotation = true;
        }

        protected virtual void Start()
        {
            if (BaseStats != null)
            {
                currentHealth = BaseStats.maxHealth;
            }

            if (target == null && !string.IsNullOrEmpty(playerTag))
            {
                GameObject playerObj = GameObject.FindGameObjectWithTag(playerTag);
                if (playerObj != null)
                {
                    target = playerObj.transform;
                }
            }

            SetState(EnemyState.Idle);
        }

        protected virtual void Update()
        {
            if (BaseStats == null) return;

            if (CooldownTimer > 0f)
            {
                CooldownTimer -= Time.deltaTime;
            }

            if (invulnTimer > 0f)
            {
                invulnTimer -= Time.deltaTime;
            }

            if (isDead)
            {
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0f)
                {
                    Destroy(gameObject);
                }
                return;
            }

            if (CurrentState == EnemyState.Hurt)
            {
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0f)
                {
                    OnHurtFinished();
                }
                return;
            }

            TickAI(Time.deltaTime);
        }

        protected virtual void FixedUpdate()
        {
            if (BaseStats == null || isDead)
            {
                Rb.linearVelocity = Vector2.zero;
                return;
            }

            if (CurrentState == EnemyState.Hurt)
            {
                knockbackVelocity = Vector2.Lerp(knockbackVelocity, Vector2.zero, 10f * Time.fixedDeltaTime);
                Rb.linearVelocity = knockbackVelocity;
                return;
            }

            FixedTickAI();
        }

        protected abstract void TickAI(float deltaTime);
        protected abstract void FixedTickAI();

        protected void SetState(EnemyState newState)
        {
            CurrentState = newState;
            if (Animator != null)
            {
                Animator.SetInteger(StateHash, (int)newState);
            }
        }

        /// <summary>
        /// Mirrors the sprite horizontally to face left when moving/aiming left.
        /// Assumes source frames face right by default.
        /// </summary>
        protected void UpdateFacing(float directionX)
        {
            if (Mathf.Abs(directionX) > 0.01f)
            {
                SpriteRenderer.flipX = directionX < 0f;
            }
        }

        public virtual void TakeDamage(float amount, Vector2 hitDirection)
        {
            if (isDead || invulnTimer > 0f || amount <= 0f || BaseStats == null) return;

            currentHealth -= amount;
            invulnTimer = BaseStats.invulnerabilityDuration;

            if (currentHealth <= 0f)
            {
                EnterDeath();
            }
            else
            {
                knockbackVelocity = hitDirection.sqrMagnitude > 0.001f
                    ? hitDirection.normalized * BaseStats.knockbackForce
                    : Vector2.zero;
                EnterHurt();
            }
        }

        protected virtual void EnterHurt()
        {
            SetState(EnemyState.Hurt);
            stateTimer = BaseStats.hurtDuration;
            Rb.linearVelocity = Vector2.zero;
        }

        protected virtual void OnHurtFinished()
        {
            SetState(EnemyState.Idle);
        }

        protected virtual void EnterDeath()
        {
            isDead = true;
            SetState(EnemyState.Death);
            stateTimer = BaseStats.deathDuration;
            Rb.linearVelocity = Vector2.zero;
            if (Col != null)
            {
                Col.enabled = false;
            }
        }
    }
}
