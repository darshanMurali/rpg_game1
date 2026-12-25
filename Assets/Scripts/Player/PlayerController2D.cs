using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Game.Player
{
    /// <summary>
    /// Top-down 4-direction player movement using Rigidbody2D and Animator parameters.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
    public class PlayerController2D : MonoBehaviour
    {
        private static readonly int MoveXHash = Animator.StringToHash("MoveX");
        private static readonly int MoveYHash = Animator.StringToHash("MoveY");
        private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");

        [Header("Movement")]
        [Min(0f)]
        [SerializeField] private float moveSpeed = 5f;

        private Rigidbody2D rb;
        private Animator animator;
        private Vector2 moveInput;
        private Vector2 lastMoveDirection = Vector2.down;
        private bool movementLocked;
        private Vector2 knockbackVelocity;

        public Vector2 FacingDirection => lastMoveDirection;

        public void SetMovementLocked(bool locked)
        {
            movementLocked = locked;
            if (locked)
            {
                moveInput = Vector2.zero;
                animator.SetBool(IsMovingHash, false);
            }
        }

        public void ApplyKnockback(Vector2 velocity)
        {
            knockbackVelocity = velocity;
        }

        public void ResetVelocity()
        {
            knockbackVelocity = Vector2.zero;
            moveInput = Vector2.zero;
            rb.linearVelocity = Vector2.zero;
        }

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();

            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        private void Update()
        {
            if (movementLocked)
            {
                moveInput = Vector2.zero;
                animator.SetBool(IsMovingHash, false);
                return;
            }

            moveInput = ReadMoveInput();
            bool isMoving = moveInput.sqrMagnitude > 0.001f;

            if (isMoving)
            {
                lastMoveDirection = moveInput.normalized;
            }

            Vector2 animDir = isMoving ? moveInput.normalized : lastMoveDirection;
            animator.SetFloat(MoveXHash, animDir.x);
            animator.SetFloat(MoveYHash, animDir.y);
            animator.SetBool(IsMovingHash, isMoving);
        }

        private void FixedUpdate()
        {
            if (movementLocked)
            {
                knockbackVelocity = Vector2.Lerp(knockbackVelocity, Vector2.zero, 10f * Time.fixedDeltaTime);
                rb.linearVelocity = knockbackVelocity;
                return;
            }

            rb.linearVelocity = moveInput * moveSpeed;
        }

        private static Vector2 ReadMoveInput()
        {
            Vector2 input = Vector2.zero;

#if ENABLE_INPUT_SYSTEM
            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) input.x -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) input.x += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) input.y -= 1f;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) input.y += 1f;
            }
#else
            input.x = Input.GetAxisRaw("Horizontal");
            input.y = Input.GetAxisRaw("Vertical");
#endif

            return Vector2.ClampMagnitude(input, 1f);
        }
    }
}
