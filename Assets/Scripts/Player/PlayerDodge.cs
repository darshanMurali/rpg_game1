using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Game.Player
{
    /// <summary>
    /// Spacebar dash/dodge using teleport_slash (_1, _2) with brief invulnerability,
    /// cooldown, and wall collision clamping so the player never passes through walls.
    /// </summary>
    [RequireComponent(typeof(PlayerController2D), typeof(Rigidbody2D), typeof(Collider2D))]
    public class PlayerDodge : MonoBehaviour
    {
        private static readonly int DodgeTriggerHash = Animator.StringToHash("Dodge");
        private static readonly int IsDodgingHash = Animator.StringToHash("IsDodging");

        [Header("Dodge Tuning")]
        [Min(1f)]
        [SerializeField] private float dashSpeed = 12f;
        [Min(0.05f)]
        [SerializeField] private float dashDuration = 0.18f;
        [Min(0f)]
        [SerializeField] private float dashCooldown = 0.55f;
        [SerializeField] private LayerMask wallLayers = ~0;

        private PlayerController2D controller;
        private PlayerHealth health;
        private PlayerCombat combat;
        private Rigidbody2D rb;
        private Animator animator;
        private SpriteRenderer spriteRenderer;

        private readonly RaycastHit2D[] castHits = new RaycastHit2D[4];
        private ContactFilter2D wallFilter;
        private Vector2 dashDirection;
        private float dashTimer;
        private float cooldownTimer;
        private bool isDodging;

        public bool IsDodging => isDodging;

        private void Awake()
        {
            controller = GetComponent<PlayerController2D>();
            health = GetComponent<PlayerHealth>();
            combat = GetComponent<PlayerCombat>();
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();

            wallFilter = new ContactFilter2D
            {
                useLayerMask = true,
                layerMask = wallLayers,
                useTriggers = false
            };
        }

        private void Update()
        {
            if (cooldownTimer > 0f)
            {
                cooldownTimer -= Time.deltaTime;
            }

            if (health != null && (health.IsDead || health.IsHurt))
            {
                if (isDodging)
                {
                    EndDodge();
                }
                return;
            }

            if (isDodging)
            {
                dashTimer -= Time.deltaTime;
                if (dashTimer <= 0f)
                {
                    EndDodge();
                }
                return;
            }

            if (cooldownTimer <= 0f && ReadDodgePressed())
            {
                StartDodge();
            }
        }

        private void FixedUpdate()
        {
            if (!isDodging) return;

            float stepDistance = dashSpeed * Time.fixedDeltaTime;
            int hitCount = rb.Cast(dashDirection, wallFilter, castHits, stepDistance + 0.02f);

            for (int i = 0; i < hitCount; i++)
            {
                if (castHits[i].collider != null && !castHits[i].collider.transform.IsChildOf(transform))
                {
                    rb.linearVelocity = Vector2.zero;
                    return;
                }
            }

            rb.linearVelocity = dashDirection * dashSpeed;
        }

        private void StartDodge()
        {
            if (combat != null)
            {
                combat.CancelAttack();
            }

            dashDirection = controller.FacingDirection.sqrMagnitude > 0.001f
                ? controller.FacingDirection.normalized
                : Vector2.down;

            isDodging = true;
            dashTimer = dashDuration;
            cooldownTimer = dashCooldown;

            controller.SetMovementLocked(true);
            if (health != null)
            {
                health.IsExternalInvulnerable = true;
            }

            if (spriteRenderer != null)
            {
                spriteRenderer.flipX = dashDirection.x < -0.01f;
            }

            if (animator != null)
            {
                animator.SetBool(IsDodgingHash, true);
                animator.SetTrigger(DodgeTriggerHash);
            }
        }

        private void EndDodge()
        {
            isDodging = false;
            controller.ResetVelocity();
            controller.SetMovementLocked(false);

            if (health != null)
            {
                health.IsExternalInvulnerable = false;
            }

            if (spriteRenderer != null)
            {
                spriteRenderer.flipX = false;
            }

            if (animator != null)
            {
                animator.SetBool(IsDodgingHash, false);
            }
        }

        private static bool ReadDodgePressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.Space);
#endif
        }
    }
}
