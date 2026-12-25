using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Game.Player
{
    /// <summary>
    /// Casts a golden flame wave (Right Mouse or K) costing 25 flame energy.
    /// Unavailable when flame energy is below 25.
    /// </summary>
    [RequireComponent(typeof(PlayerController2D), typeof(Animator), typeof(SpriteRenderer))]
    public class PlayerFlameWave : MonoBehaviour
    {
        private static readonly int FlameWaveTriggerHash = Animator.StringToHash("FlameWave");

        [Header("Flame Wave Tuning")]
        [Min(0f)]
        [SerializeField] private float flameCost = 25f;
        [Min(0f)]
        [SerializeField] private float waveDamage = 25f;
        [Min(0.1f)]
        [SerializeField] private float projectileSpeed = 11f;
        [Min(0.1f)]
        [SerializeField] private float projectileLifetime = 2.5f;
        [Min(0.05f)]
        [SerializeField] private float castDuration = 0.25f;
        [Min(0f)]
        [SerializeField] private float fireDelay = 0.1f;

        [Header("Projectile")]
        [SerializeField] private FlameWaveProjectile projectilePrefab;
        [Min(0f)]
        [SerializeField] private float spawnOffsetDistance = 0.6f;

        private PlayerController2D controller;
        private PlayerHealth health;
        private PlayerCombat combat;
        private PlayerDodge dodge;
        private Flame.PlayerFlameEnergy flameEnergy;
        private Animator animator;
        private SpriteRenderer spriteRenderer;

        private bool isCasting;
        private bool hasFired;
        private float castTimer;
        private float fireTimer;
        private Vector2 castDirection;

        private void Awake()
        {
            controller = GetComponent<PlayerController2D>();
            health = GetComponent<PlayerHealth>();
            combat = GetComponent<PlayerCombat>();
            dodge = GetComponent<PlayerDodge>();
            flameEnergy = GetComponent<Flame.PlayerFlameEnergy>();
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if (health != null && (health.IsDead || health.IsHurt))
            {
                if (isCasting) EndCast();
                return;
            }

            if (isCasting)
            {
                if (!hasFired)
                {
                    fireTimer -= Time.deltaTime;
                    if (fireTimer <= 0f)
                    {
                        SpawnFlameWave();
                    }
                }

                castTimer -= Time.deltaTime;
                if (castTimer <= 0f)
                {
                    EndCast();
                }
                return;
            }

            if ((combat != null && combat.IsAttacking) || (dodge != null && dodge.IsDodging))
            {
                return;
            }

            if (ReadCastPressed() && flameEnergy != null && flameEnergy.CanAfford(flameCost))
            {
                StartCast();
            }
        }

        private void StartCast()
        {
            if (!flameEnergy.TryConsumeEnergy(flameCost)) return;

            castDirection = controller.FacingDirection.sqrMagnitude > 0.001f
                ? controller.FacingDirection.normalized
                : Vector2.down;

            isCasting = true;
            hasFired = false;
            castTimer = castDuration;
            fireTimer = fireDelay;

            controller.SetMovementLocked(true);
            spriteRenderer.flipX = castDirection.x < -0.01f;
            animator.SetTrigger(FlameWaveTriggerHash);
        }

        /// <summary>
        /// Can also be invoked from an Animation Event on golden_wave.
        /// </summary>
        public void SpawnFlameWave()
        {
            if (hasFired) return;
            hasFired = true;

            if (projectilePrefab == null) return;

            Vector3 spawnPos = transform.position + (Vector3)(castDirection * spawnOffsetDistance);
            FlameWaveProjectile wave = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
            wave.Initialize(castDirection, projectileSpeed, waveDamage, projectileLifetime, gameObject);
        }

        private void EndCast()
        {
            isCasting = false;
            spriteRenderer.flipX = false;
            controller.SetMovementLocked(false);
        }

        private static bool ReadCastPressed()
        {
#if ENABLE_INPUT_SYSTEM
            bool rightMouse = Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame;
            bool kKey = Keyboard.current != null && Keyboard.current.kKey.wasPressedThisFrame;
            return rightMouse || kKey;
#else
            return Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.K);
#endif
        }
    }
}
