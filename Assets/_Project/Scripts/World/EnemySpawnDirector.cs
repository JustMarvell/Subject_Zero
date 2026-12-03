using System.Collections.Generic;
using UnityEngine;
using SubjectZero.Audio;
using SubjectZero.Character.Enemy;
using SubjectZero.Core;
using SubjectZero.Telemetry;

namespace SubjectZero.World
{
    public class EnemySpawnDirector : MonoBehaviour
    {
        private enum Phase { Idle, Present, Away, Warning }

        [SerializeField] private EnemySpawnPoint[] points;
        [SerializeField] private LayerMask sightBlockers; // walls and doors only

        [Header("X = player struggling, Y = player doing well")]
        [SerializeField] private Vector2 presentTime = new Vector2(40f, 90f);
        [SerializeField] private Vector2 awayTime = new Vector2(40f, 15f);
        [SerializeField] private Vector2 minSpawnDistance = new Vector2(20f, 10f);

        [Header("Spawn Type Weights (Vent, Door, Hidden)")]
        [SerializeField] private float[] typeWeights = { 0.35f, 0.35f, 0.3f };

        [Header("Rules")]
        [SerializeField] private float minVanishDistance = 10f;
        [SerializeField] private float warningTime = 2.5f;
        [SerializeField] private float retryDelay = 3f;

        private readonly List<EnemySpawnPoint>[] _valid =
            { new List<EnemySpawnPoint>(), new List<EnemySpawnPoint>(), new List<EnemySpawnPoint>() };

        private Phase _phase;
        private EnemySpawnPoint _next;
        private float _timer;

        private void Update()
        {
            EnemyController enemy = GameManager.Instance != null ? GameManager.Instance.Entity : null;
            if (enemy == null) return;

            // Restart the cycle after a catch/retry.
            if (CaughtSequenceController.Instance != null && CaughtSequenceController.Instance.IsActive)
            {
                _phase = Phase.Idle;
                return;
            }

            if (_phase == Phase.Idle)
            {
                if (enemy.IsZoneActive) StartPresent(enemy);
                return;
            }

            _timer -= Time.deltaTime;
            if (_timer > 0f) return;

            Vector3 playerPos = enemy.PlayerTransform.position;

            switch (_phase)
            {
                case Phase.Present:
                    if (!CanVanish(enemy, playerPos)) return; // check again next frame
                    enemy.Despawn();
                    Begin(Phase.Away, Roll(enemy, awayTime));
                    break;

                case Phase.Away:
                    _next = PickPoint(playerPos, Roll(enemy, minSpawnDistance));
                    if (_next == null) { _timer = retryDelay; return; }
                    AudioManager.Instance.PlaySfx3D(_next.warningClip, _next.transform.position);
                    Begin(Phase.Warning, warningTime);
                    break;

                case Phase.Warning:
                    // The player may have walked over during the warning.
                    if (!IsValid(_next, playerPos, minVanishDistance)) { Begin(Phase.Away, retryDelay); return; }
                    enemy.SpawnAt(_next.transform.position);
                    TelemetryManager.Instance?.RecordSpawn(_next.type.ToString());
                    StartPresent(enemy);
                    break;
            }
        }

        private void StartPresent(EnemyController enemy) => Begin(Phase.Present, Roll(enemy, presentTime));

        private void Begin(Phase phase, float duration)
        {
            _phase = phase;
            _timer = duration;
        }

        // DDA off (data collection): random within the range. DDA on: follows the score, with jitter.
        private static float Roll(EnemyController enemy, Vector2 range)
        {
            float t = enemy.Difficulty.HasValue
                ? (1f - enemy.Difficulty.Value) * 0.5f + Random.Range(-0.15f, 0.15f)
                : Random.value;
            return Mathf.Lerp(range.x, range.y, t);
        }

        private bool CanVanish(EnemyController enemy, Vector3 playerPos) =>
            enemy.IsPatrolling &&
            Vector3.Distance(enemy.transform.position, playerPos) >= minVanishDistance &&
            !IsSeen(enemy.transform.position);

        private bool IsValid(EnemySpawnPoint point, Vector3 playerPos, float minDistance) =>
            Vector3.Distance(point.transform.position, playerPos) >= minDistance &&
            point.IsAllowed(playerPos) &&
            !IsSeen(point.transform.position);

        private EnemySpawnPoint PickPoint(Vector3 playerPos, float minDistance)
        {
            foreach (var list in _valid) list.Clear();
            foreach (var point in points)
                if (IsValid(point, playerPos, minDistance)) _valid[(int)point.type].Add(point);

            float total = 0f;
            for (int i = 0; i < _valid.Length; i++)
                if (_valid[i].Count > 0) total += typeWeights[i];

            float roll = Random.value * total;
            for (int i = 0; i < _valid.Length; i++)
            {
                if (_valid[i].Count == 0) continue;
                roll -= typeWeights[i];
                if (roll <= 0f) return _valid[i][Random.Range(0, _valid[i].Count)];
            }
            return null;
        }

        private bool IsSeen(Vector3 position)
        {
            Camera cam = Camera.main;
            Vector3 target = position + Vector3.up;
            Vector3 view = cam.WorldToViewportPoint(target);

            if (view.z <= 0f || view.x < -0.1f || view.x > 1.1f || view.y < -0.1f || view.y > 1.1f) return false;
            return !Physics.Linecast(cam.transform.position, target, sightBlockers, QueryTriggerInteraction.Ignore);
        }
    }
}