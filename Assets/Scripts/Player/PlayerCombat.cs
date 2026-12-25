using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Game.Player
{
    /// <summary>
    /// 3-hit sword combo (Left Mouse or J) using slash_down and slash_up animations,
    /// mirroring the sprite when attacking left and activating SwordHitbox only during swing frames.
    /// </summary>
    [RequireComponent(typeof(PlayerController2D), typeof(Animator), typeof(SpriteRenderer))]
    public class PlayerCombat : MonoBehaviour
    {
        private static readonly int AttackTriggerHash = Animator.StringToHash("Attack");
        private static readonly int ComboStepHash = Animator.StringToHash("ComboStep");
        private static readonly int UseSlashUpHash = Animator.StringToHash("UseSlashUp");

        [Header("Combo Tuning")]
        [SerializeField] private float[] comboDamages = { 10f, 12f, 18f };
        [Min(0f)]
        [SerializeField] private float flameRestoredPerHit = 5f;
        [Min(0.1f)]
        [SerializeField] private float swingDuration = 0.25f;
        [Min(0.1f)]
        [SerializeField] private float comboResetWindow = 0.75f;

        [Header("Hitbox")]
        [SerializeField] private SwordHitbox swordHitbox;
        [Min(0.1f)]
        [SerializeField] private float hitboxOffsetDistance = 0.7f;

        private PlayerController2D controller;
        private PlayerHealth health;
        private Animator animator;
        private SpriteRenderer spriteRenderer;

        private int comboStep;
        private float swingTimer;
        private float comboResetTimer;
        private bool isAttacking;
        private bool queuedNextHit;
        private Vector2 activeAttackDirection;

        public bool IsAttacking => isAttacking;

        private void Awake()
        {
            controller = GetComponent<PlayerController2D>();
            health = GetComponent<PlayerHealth>();
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if (health != null && (health.IsDead || health.IsHurt))
            {
                return;
            }

            if (isAttacking)
            {
                if (ReadAttackPressed() && comboStep < 3)
                {
                    queuedNextHit = true;
                }

                swingTimer -= Time.deltaTime;
                if (swingTimer <= 0f)
                {
                    FinishSwing();
                }
                return;
            }

            if (comboStep > 0)
            {
                comboResetTimer -= Time.deltaTime;
                if (comboResetTimer <= 0f)
                {
                    comboStep = 0;
                }
            }

            if (ReadAttackPressed())
            {
                StartNextSwing();
            }
        }

        private void StartNextSwing()
        {
            comboStep = (comboStep % 3) + 1;
            queuedNextHit = false;
            isAttacking = true;
            swingTimer = swingDuration;
            comboResetTimer = comboResetWindow;

            activeAttackDirection = controller.FacingDirection.sqrMagnitude > 0.001f
                ? controller.FacingDirection.normalized
                : Vector2.down;

            // Mirror right-facing slash_down/slash_up sprites when attacking left.
            spriteRenderer.flipX = activeAttackDirection.x < -0.01f;

            if (swordHitbox != null)
            {
                swordHitbox.transform.localPosition = activeAttackDirection * hitboxOffsetDistance;
                swordHitbox.transform.right = activeAttackDirection;
            }

            bool facingUp = activeAttackDirection.y > 0.5f && Mathf.Abs(activeAttackDirection.y) >= Mathf.Abs(activeAttackDirection.x);
            bool useSlashUp = facingUp || comboStep == 2;

            controller.SetMovementLocked(true);
            animator.SetInteger(ComboStepHash, comboStep);
            animator.SetBool(UseSlashUpHash, useSlashUp);
            animator.SetTrigger(AttackTriggerHash);
        }

        private void FinishSwing()
        {
            DisableSwordHitbox();
            isAttacking = false;
            spriteRenderer.flipX = false;

            if (queuedNextHit)
            {
                StartNextSwing();
            }
            else
            {
                controller.SetMovementLocked(false);
            }
        }

        /// <summary>
        /// Called via Animation Event on the first active swing frame.
        /// </summary>
        public void EnableSwordHitbox()
        {
            if (!isAttacking || swordHitbox == null) return;

            int index = Mathf.Clamp(comboStep - 1, 0, comboDamages.Length - 1);
            float damage = comboDamages.Length > 0 ? comboDamages[index] : 10f;
            swordHitbox.BeginSwing(damage, activeAttackDirection, flameRestoredPerHit);
        }

        /// <summary>
        /// Called via Animation Event when the active swing frames end.
        /// </summary>
        public void DisableSwordHitbox()
        {
            if (swordHitbox != null)
            {
                swordHitbox.EndSwing();
            }
        }

        public void CancelAttack()
        {
            DisableSwordHitbox();
            isAttacking = false;
            queuedNextHit = false;
            comboStep = 0;
            spriteRenderer.flipX = false;
        }

        private static bool ReadAttackPressed()
        {
#if ENABLE_INPUT_SYSTEM
            bool mousePressed = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
            bool keyPressed = Keyboard.current != null && Keyboard.current.jKey.wasPressedThisFrame;
            return mousePressed || keyPressed;
#else
            return Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.J);
#endif
        }
    }
}
