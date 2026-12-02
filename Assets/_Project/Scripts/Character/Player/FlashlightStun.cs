using UnityEngine;
using SubjectZero.Core;
using SubjectZero.Input;
using SubjectZero.Telemetry;

namespace SubjectZero.Character.Player
{
    public class FlashlightStun : MonoBehaviour
    {
        [SerializeField] private PlayerController player;
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private FlashlightController flashlight;
        [SerializeField] private LayerMask occlusionMask;

        [Header("Tuning")]
        [SerializeField] private float range = 10f;
        [SerializeField] private float beamAngle = 12f;
        [SerializeField] private float exposureTime = 1.2f;
        [SerializeField] private float extraDrainPerSecond = 6f; // battery seconds per second
        [SerializeField] private float cooldown = 10f;

        private float _exposure, _readyTime;
        private bool _attempting;

        private void Update()
        {
            bool focusing = inputReader.FocusHeld && flashlight.IsOn && !player.InputLocked
                            && Time.timeScale > 0f && Time.time >= _readyTime;
            if (!focusing) { EndAttempt(); return; }

            flashlight.Drain(extraDrainPerSecond * Time.deltaTime);

            var enemy = GameManager.Instance.Entity;
            if (enemy == null || !enemy.IsZoneActive || !InBeam(enemy)) { _exposure = 0f; return; }

            _attempting = true;
            _exposure += Time.deltaTime;
            if (_exposure < exposureTime || !enemy.TryStun()) return;

            TelemetryManager.Instance?.RecordStun(true);
            _attempting = false;
            _exposure = 0f;
            _readyTime = Time.time + cooldown;
        }

        // An attempt that ends without a stun counts as a failure for telemetry.
        private void EndAttempt()
        {
            if (_attempting) TelemetryManager.Instance?.RecordStun(false);
            _attempting = false;
            _exposure = 0f;
        }

        private bool InBeam(Enemy.EnemyController enemy)
        {
            Transform eye = player.CameraPivot;
            Vector3 target = enemy.transform.position + Vector3.up;
            Vector3 toTarget = target - eye.position;

            return toTarget.sqrMagnitude <= range * range
                && Vector3.Angle(eye.forward, toTarget) <= beamAngle
                && !Physics.Linecast(eye.position, target, occlusionMask, QueryTriggerInteraction.Ignore);
        }
    }
}