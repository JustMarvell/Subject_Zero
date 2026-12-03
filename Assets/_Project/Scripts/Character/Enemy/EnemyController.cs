using System;
using UnityEngine;
using UnityEngine.AI;
using SubjectZero.Core;
using SubjectZero.Character.Player;
using SubjectZero.Telemetry;
using SubjectZero.World;
using SubjectZero.Audio;

namespace SubjectZero.Character.Enemy
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private EnemyConfig config;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private PlayerController playerController;
        private PatrolRoute patrolRoute;

        public EnemyConfig Config => config;
        public Transform PlayerTransform => playerTransform;
        public PlayerController Player => playerController;
        public PatrolRoute PatrolRoute => patrolRoute;
        public NavMeshAgent Agent { get; private set; }
        public StateMachine StateMachine { get; private set; }
        public EnemyPerception Perception { get; private set; }
        public BarricadePoint BreakTarget { get; private set; }
        public Vector3 LastKnownPlayerPosition { get; set; }

        public EnemyPatrolState PatrolState { get; private set; }
        public EnemyAlertState AlertState { get; private set; }
        public EnemySearchState SearchState { get; private set; }
        public EnemyChaseState ChaseState { get; private set; }
        public EnemyLostState LostState { get; private set; }
        public EnemyStunState StunState { get; private set; }
        public EnemyBreakState BreakState { get; private set; }

        public float CurrentPatrolSpeed { get; private set; }
        public float CurrentAlertSpeed { get; private set; }
        public float CurrentSearchSpeed { get; private set; }
        public float CurrentChaseSpeed { get; private set; }
        public float CurrentVisionRange { get; private set; }
        public float CurrentStunDuration { get; private set; }
        public float CurrentBreakDuration { get; private set; }
        public float? Difficulty { get; private set; }

        public bool IsInSafeState =>
            StateMachine.CurrentState == PatrolState || StateMachine.CurrentState == LostState;
        public bool IsZoneActive { get; private set; }
        public bool IsPatrolling => IsZoneActive && StateMachine.CurrentState == PatrolState;


        /// <summary>Stub hook - later phases (GameManager, respawn/checkpoint system) will subscribe here.</summary>
        public event Action OnPlayerCaught;

        private void Awake()
        {
            Agent = GetComponent<NavMeshAgent>();
            StateMachine = new StateMachine();
            Perception = new EnemyPerception(this);

            PatrolState = new EnemyPatrolState(this);
            AlertState = new EnemyAlertState(this);
            SearchState = new EnemySearchState(this);
            ChaseState = new EnemyChaseState(this);
            LostState = new EnemyLostState(this);
            StunState = new EnemyStunState(this);
            BreakState = new EnemyBreakState(this);

            CurrentPatrolSpeed = config.patrolSpeed;
            CurrentAlertSpeed = config.alertSpeed;
            CurrentSearchSpeed = config.searchSpeed;
            CurrentChaseSpeed = config.chaseSpeed;
            CurrentVisionRange = config.visionRange;
            CurrentStunDuration = config.stunDuration;
            CurrentBreakDuration = config.barricadeBreakTime;
        }

        private void Start()
        {
            SetZoneActive(false);
        }

        private void Update()
        {
            if (IsZoneActive) StateMachine.Tick();
        }

        private void FixedUpdate()
        {
            if (IsZoneActive) StateMachine.FixedTick();
        }

        public void TriggerCatch()
        {
            TelemetryManager.Instance?.RecordDeath();
            OnPlayerCaught?.Invoke();
            Core.CaughtSequenceController.Instance.TriggerCaughtSequence(this);
        }

        /// <summary>
        /// Applies a difficulty adjustment (-1 = too easy, +1 = too hard) to this entity's
        /// runtime stats, derived from the config's base values - never mutates the
        /// EnemyConfig asset itself. Only chase speed and vision range have explicit clamp
        /// ranges from the original design; the other movement speeds share the same
        /// speed factor for consistency but rely on the factor's own bounds rather than a
        /// separately-specified range (a TODO, same as the stress-score thresholds).
        /// </summary>
        public void ApplyDifficultyAdjustment(float score)
        {
            score = Mathf.Clamp(score, -1f, 1f);

            float speedFactor = 1f - 0.15f * score;
            CurrentPatrolSpeed = config.patrolSpeed * speedFactor;
            CurrentAlertSpeed = config.alertSpeed * speedFactor;
            CurrentSearchSpeed = config.searchSpeed * speedFactor;
            CurrentChaseSpeed = Mathf.Clamp(config.chaseSpeed * speedFactor, 2.8f, 4.2f);

            float visionFactor = 1f - 0.2f * score;
            CurrentVisionRange = Mathf.Clamp(config.visionRange * visionFactor, 5f, 10f);

            CurrentStunDuration = Mathf.Clamp(config.stunDuration * (1f + 0.5f * score), 1.5f, 5f);

            CurrentBreakDuration = Mathf.Clamp(config.barricadeBreakTime * (1f + 0.5f * score), 3f, 8f);
        }

        public void SetPatrolRoute(PatrolRoute route)
        {
            patrolRoute = route;
        }

        public void SetZoneActive(bool active)
        {
            IsZoneActive = active;
            gameObject.SetActive(active);

            if (active)
            {
                Agent.enabled = true;
                Transform firstWaypoint = patrolRoute != null ? patrolRoute.GetWaypoint(0) : null;
                if (firstWaypoint != null)
                    Agent.Warp(firstWaypoint.position);
                StateMachine.ChangeState(PatrolState);
            }
        }

        /// <summary>
        /// Stops the entity dead - agent disabled so it cannot drift or rotate any
        /// further, but the GameObject stays visible (unlike SetZoneActive(false),
        /// which also hides it) since the jumpscare needs to actually see it.
        /// </summary>
        public void FreezeForCaughtSequence()
        {
            IsZoneActive = false; // already gates StateMachine.Tick()/FixedTick() in Update/FixedUpdate
            Agent.enabled = false;
        }

        /// <summary>Sends the entity to investigate a noise. Returns true if it was redirected.</summary>
        public bool InvestigateNoise(Vector3 position, float maxRange)
        {
            if (!IsZoneActive) return false;
            if ((position - transform.position).sqrMagnitude > maxRange * maxRange) return false;
            if (StateMachine.CurrentState == ChaseState && Perception.CanSeePlayer()) return false;

            LastKnownPlayerPosition = position;
            if (StateMachine.CurrentState == SearchState) SearchState.Recenter(position);
            else StateMachine.ChangeState(SearchState);
            return true;
        }

        public bool TryStun()
        {
            if (!IsZoneActive || StateMachine.CurrentState == StunState) return false;
            StateMachine.ChangeState(StunState);
            return true;
        }

        public bool TryBreak(BarricadePoint target)
        {
            var state = StateMachine.CurrentState;
            if (!IsZoneActive || state == StunState || state == BreakState) return false;

            BreakTarget = target;
            StateMachine.ChangeState(BreakState);
            return true;
        }

        public void Despawn()
        {
            IsZoneActive = false;
            AudioManager.Instance?.StopLoop("entity_tension", 1f);
            gameObject.SetActive(false);
        }

        public void SpawnAt(Vector3 position)
        {
            gameObject.SetActive(true);
            Agent.enabled = true;
            Agent.Warp(position);
            IsZoneActive = true;

            PatrolState.ResumeFromNearest(position);
            StateMachine.ChangeState(null);   // force Patrol to re-enter
            StateMachine.ChangeState(PatrolState);
        }
    }
}