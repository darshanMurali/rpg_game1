using UnityEngine;

namespace Game.Enemies
{
    /// <summary>
    /// Chases the player, lunges at close range, and moves faster when flame energy is low.
    /// </summary>
    public class ShadowWolfAI : EnemyBase
    {
        private enum LungePhase
        {
            None,
            Windup,
            Lunging
        }

        [Header("Stats")]
        [SerializeField] private ShadowWolfStatsSO stats;

        [Header("Flame Energy")]
        [Tooltip("Optional component implementing IFlameEnergyProvider. Auto-found in scene if left empty.")]
        [SerializeField] private MonoBehaviour flameEnergySource;

        private IFlameEnergyProvider flameProvider;
        private LungePhase lungePhase = LungePhase.None;
        private float lungeTimer;
        private Vector2 lungeDirection;
        private Vector2 moveDirection;
        private bool hasHitDuringLunge;

        protected override EnemyStatsSO BaseStats => stats;

        protected override void Awake()
        {
            base.Awake();
            ResolveFlameProvider();
        }

        private void ResolveFlameProvider()
        {
            if (flameEnergySource is IFlameEnergyProvider provider)
            {
                flameProvider = provider;
                return;
            }

            MonoBehaviour[] behaviours = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
            foreach (MonoBehaviour behaviour in behaviours)
            {
                if (behaviour is IFlameEnergyProvider found)
                {
                    flameProvider = found;
                    break;
                }
            }
        }

        private bool IsFlameLow()
        {
            return flameProvider != null && flameProvider.NormalizedFlameEnergy <= stats.lowFlameThreshold;
        }

        private float GetEffectiveMoveSpeed()
        {
            return IsFlameLow()
                ? stats.moveSpeed * stats.lowFlameSpeedMultiplier
                : stats.moveSpeed;
        }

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
                TickLunge(deltaTime);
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

            if (distance <= stats.attackRange && CooldownTimer <= 0f)
            {
                BeginLunge(toTarget.normalized);
                return;
            }

            if (distance > stats.attackRange * 0.85f)
            {
                moveDirection = toTarget.normalized;
                if (CurrentState != EnemyState.Walk)
                {
                    SetState(EnemyState.Walk);
                }
            }
            else
            {
                moveDirection = Vector2.zero;
                if (CurrentState != EnemyState.Idle)
                {
                    SetState(EnemyState.Idle);
                }
            }
        }

        private void BeginLunge(Vector2 direction)
        {
            lungeDirection = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector2.right;
            moveDirection = Vector2.zero;
            hasHitDuringLunge = false;
            lungePhase = LungePhase.Windup;
            lungeTimer = stats.lungeWindup;
            SetState(EnemyState.Attack);
        }

        private void TickLunge(float deltaTime)
        {
            lungeTimer -= deltaTime;

            if (lungePhase == LungePhase.Windup)
            {
                if (Target != null)
                {
                    Vector2 toTarget = (Vector2)(Target.position - transform.position);
                    if (toTarget.sqrMagnitude > 0.001f)
                    {
                        lungeDirection = toTarget.normalized;
                        UpdateFacing(lungeDirection.x);
                    }
                }

                if (lungeTimer <= 0f)
                {
                    lungePhase = LungePhase.Lunging;
                    lungeTimer = stats.lungeDuration;
                }
                return;
            }

            if (lungePhase == LungePhase.Lunging)
            {
                if (!hasHitDuringLunge)
                {
                    CheckLungeHit();
                }

                if (lungeTimer <= 0f)
                {
                    lungePhase = LungePhase.None;
                    CooldownTimer = stats.attackCooldown;
                    SetState(EnemyState.Idle);
                }
            }
        }

        private void CheckLungeHit()
        {
            if (Target == null) return;

            float distToTarget = Vector2.Distance(transform.position, Target.position);
            if (distToTarget <= stats.lungeHitRadius)
            {
                IDamageable damageable = Target.GetComponent<IDamageable>() ?? Target.GetComponentInParent<IDamageable>();
                if (damageable != null)
                {
                    damageable.TakeDamage(stats.attackDamage, lungeDirection);
                    hasHitDuringLunge = true;
                }
            }
        }

        protected override void FixedTickAI()
        {
            if (CurrentState == EnemyState.Attack)
            {
                Rb.linearVelocity = lungePhase == LungePhase.Lunging
                    ? lungeDirection * stats.lungeSpeed
                    : Vector2.zero;
                return;
            }

            if (CurrentState == EnemyState.Walk)
            {
                Rb.linearVelocity = moveDirection * GetEffectiveMoveSpeed();
                return;
            }

            Rb.linearVelocity = Vector2.zero;
        }

        protected override void EnterHurt()
        {
            lungePhase = LungePhase.None;
            moveDirection = Vector2.zero;
            base.EnterHurt();
        }
    }
}
