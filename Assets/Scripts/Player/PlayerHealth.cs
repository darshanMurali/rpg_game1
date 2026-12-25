using System;
using UnityEngine;
using Game.Enemies;
using Game.Flame;

namespace Game.Player
{
    /// <summary>
    /// Player health, knockback, brief invulnerability, hurt/death animations, and campfire respawn.
    /// </summary>
    [RequireComponent(typeof(PlayerController2D), typeof(Animator), typeof(SpriteRenderer))]
    public class PlayerHealth : MonoBehaviour, IDamageable
    {
        private static readonly int HurtTriggerHash = Animator.StringToHash("Hurt");
        private static readonly int IsDeadHash = Animator.StringToHash("IsDead");

        [Header("Health & Tuning")]
        [Min(1f)]
        [SerializeField] private float maxHealth = 100f;
        [Min(0f)]
        [SerializeField] private float invulnerabilityDuration = 0.8f;
        [Min(0f)]
        [SerializeField] private float hurtDuration = 0.25f;
        [Min(0f)]
        [SerializeField] private float deathDuration = 1.0f;
        [Min(0f)]
        [SerializeField] private float knockbackForce = 7f;
        [SerializeField] private bool refillFlameOnRespawn = true;

        private PlayerController2D controller;
        private PlayerCombat combat;
        private PlayerFlameEnergy flameEnergy;
        private Collider2D col;
        private Animator animator;
        private SpriteRenderer spriteRenderer;

        private float currentHealth;
        private float invulnTimer;
        private float stateTimer;
        private Vector3 respawnPoint;

        public float CurrentHealth => currentHealth;
        public float MaxHealth => maxHealth;
        public bool IsDead { get; private set; }
        public bool IsHurt { get; private set; }
        public bool IsExternalInvulnerable { get; set; }

        public event Action<float, float> OnHealthChanged;

        private void Awake()
        {
            controller = GetComponent<PlayerController2D>();
            combat = GetComponent<PlayerCombat>();
            flameEnergy = GetComponent<PlayerFlameEnergy>();
            col = GetComponent<Collider2D>();
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            currentHealth = maxHealth;
            respawnPoint = transform.position;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        private void Update()
        {
            if (IsDead)
            {
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0f)
                {
                    Respawn();
                }
                return;
            }

            if (IsHurt)
            {
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0f)
                {
                    IsHurt = false;
                    controller.SetMovementLocked(false);
                }
            }

            if (invulnTimer > 0f)
            {
                invulnTimer -= Time.deltaTime;
                spriteRenderer.enabled = Mathf.FloorToInt(invulnTimer * 16f) % 2 == 0;
                if (invulnTimer <= 0f)
                {
                    spriteRenderer.enabled = true;
                }
            }
        }

        public void SetRespawnPoint(Vector3 worldPosition)
        {
            respawnPoint = worldPosition;
        }

        public void TakeDamage(float amount, Vector2 hitDirection)
        {
            if (IsDead || invulnTimer > 0f || IsExternalInvulnerable || amount <= 0f) return;

            currentHealth = Mathf.Max(0f, currentHealth - amount);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);

            if (combat != null)
            {
                combat.CancelAttack();
            }

            if (currentHealth <= 0f)
            {
                EnterDeath();
            }
            else
            {
                EnterHurt(hitDirection);
            }
        }

        private void EnterHurt(Vector2 hitDirection)
        {
            IsHurt = true;
            stateTimer = hurtDuration;
            invulnTimer = invulnerabilityDuration;

            controller.SetMovementLocked(true);
            if (hitDirection.sqrMagnitude > 0.001f)
            {
                controller.ApplyKnockback(hitDirection.normalized * knockbackForce);
            }

            animator.SetTrigger(HurtTriggerHash);
        }

        private void EnterDeath()
        {
            IsDead = true;
            IsHurt = false;
            invulnTimer = 0f;
            spriteRenderer.enabled = true;
            stateTimer = deathDuration;

            controller.SetMovementLocked(true);
            controller.ResetVelocity();
            if (col != null)
            {
                col.enabled = false;
            }

            animator.SetBool(IsDeadHash, true);
        }

        private void Respawn()
        {
            IsDead = false;
            IsHurt = false;
            currentHealth = maxHealth;
            invulnTimer = invulnerabilityDuration;
            transform.position = respawnPoint;

            controller.ResetVelocity();
            controller.SetMovementLocked(false);
            if (col != null)
            {
                col.enabled = true;
            }

            if (refillFlameOnRespawn && flameEnergy != null)
            {
                flameEnergy.RefillFull();
            }

            animator.SetBool(IsDeadHash, false);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }
    }
}
