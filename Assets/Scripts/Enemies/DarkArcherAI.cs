using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Maintains preferred distance from the player and shoots arrow projectiles.
    /// </summary>
    public class DarkArcherAI : EnemyBase
    {
        private enum AttackPhase
        {
            None,
            Windup,
            Recovery
        }

        [Header("Stats")]
        [SerializeField] private DarkArcherStatsSO stats;

        [Header("Ranged Setup")]
        [SerializeField] private ArrowProjectile arrowPrefab;
        [SerializeField] private Transform firePoint;

        private AttackPhase attackPhase = AttackPhase.None;
        private float attackTimer;
        private Vector2 moveDirection;
        private float currentSpeedMultiplier = 1f;

        protected override EnemyStatsSO BaseStats => stats;

        protected override void TickAI(float deltaTime)
        {
            if (Target == null)
            {
                moveDirection = Vector2.zero;
                SetState(EnemyState.Idle);
                return;
            }

            if (CurrentState == EnemyState.Attack)
            {
                TickAttack(deltaTime);
                return;
            }

            Vector2 toTarget = (Vector2)(Target.position - transform.position);
            float distance = toTarget.magnitude;

            if (distance > stats.chaseRange)
            {
                moveDirection = Vector2.zero;
                if (CurrentState != EnemyState.Idle)
                {
                    SetState(EnemyState.Idle);
                }
                return;
            }

            UpdateFacing(toTarget.x);

            if (distance < stats.preferredMinDistance)
            {
                moveDirection = -toTarget.normalized;
                currentSpeedMultiplier = stats.retreatSpeedMultiplier;
                if (CurrentState != EnemyState.Walk)
                {
                    SetState(EnemyState.Walk);
                }
                return;
            }

            if (distance > stats.preferredMaxDistance)
            {
                moveDirection = toTarget.normalized;
                currentSpeedMultiplier = 1f;
                if (CurrentState != EnemyState.Walk)
                {
                    SetState(EnemyState.Walk);
                }
                return;
            }

            moveDirection = Vector2.zero;
            if (distance <= stats.attackRange && CooldownTimer <= 0f)
            {
                BeginAttack();
            }
            else if (CurrentState != EnemyState.Idle)
            {
                SetState(EnemyState.Idle);
            }
        }

        private void BeginAttack()
        {
            attackPhase = AttackPhase.Windup;
            attackTimer = stats.fireWindup;
            SetState(EnemyState.Attack);
        }

        private void TickAttack(float deltaTime)
        {
            if (Target != null)
            {
                UpdateFacing(Target.position.x - transform.position.x);
            }

            attackTimer -= deltaTime;
            if (attackTimer > 0f) return;

            if (attackPhase == AttackPhase.Windup)
            {
                FireArrow();
                attackPhase = AttackPhase.Recovery;
                attackTimer = stats.attackRecovery;
            }
            else if (attackPhase == AttackPhase.Recovery)
            {
                attackPhase = AttackPhase.None;
                CooldownTimer = stats.attackCooldown;
                SetState(EnemyState.Idle);
            }
        }

        private void FireArrow()
        {
            if (arrowPrefab == null || Target == null) return;

            Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
            Vector2 aimDir = ((Vector2)(Target.position - spawnPos)).normalized;
            if (aimDir.sqrMagnitude < 0.001f)
            {
                aimDir = SpriteRenderer.flipX ? Vector2.left : Vector2.right;
            }

            ArrowProjectile arrow = Instantiate(arrowPrefab, spawnPos, Quaternion.identity);
            arrow.Initialize(aimDir, stats.arrowSpeed, stats.attackDamage, stats.arrowLifetime, gameObject);
        }

        protected override void FixedTickAI()
        {
            if (CurrentState == EnemyState.Walk)
            {
                Rb.linearVelocity = moveDirection * (stats.moveSpeed * currentSpeedMultiplier);
                return;
            }

            Rb.linearVelocity = Vector2.zero;
        }

        protected override void EnterHurt()
        {
            attackPhase = AttackPhase.None;
            moveDirection = Vector2.zero;
            base.EnterHurt();
        }
    }
}
