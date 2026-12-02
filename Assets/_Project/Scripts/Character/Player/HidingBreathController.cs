using UnityEngine;
using SubjectZero.Audio;
using SubjectZero.Core;
using SubjectZero.Input;

// Setup
//  Add the script to the Player, then assign Player, Input Reader (the same asset) and a gasp clip (a sharp inhale).
//  Make sure HidingSpot triggers sit close to the floor and walls, so the monster actually comes within sniffRange.
// Notes
//  Start with sniffRange around 5 m and breathHearingRange around 4 m. The monster only hears you if it is closer than the hearing range.
//  The player needs a hint: add a small "[SPACE] Hold Breath" text when the monster is near
//  The first time the monster gets close, it may catch players who don't know the mechanic. That's intentional, but you may want to teach it with an early scripted hiding moment.

namespace SubjectZero.Character.Player
{
    public class HidingBreathController : MonoBehaviour
    {
        [SerializeField] private PlayerController player;
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private AudioClip gaspClip;

        [Header("Tuning")]
        [SerializeField] private float sniffRange = 5f;
        [SerializeField] private float maxHoldTime = 6f;
        [SerializeField] private float rechargeRate = 1.5f;
        [SerializeField] private float graceTime = 1f;
        [SerializeField] private float gaspDuration = 1.5f;

        public float Breath01 => _breath / maxHoldTime;

        private float _breath, _exposedTimer, _gaspTimer;
        private bool _exhausted;
        private bool _hintVisible;

        private void Awake() => _breath = maxHoldTime;
        private void OnDisable()
        {
            player.IsBreathAudible = false;
            SetHint(false);
        }

        public event System.Action<bool> OnHintChanged;

        private void Update()
        {
            float dt = Time.deltaTime;
            bool threat = player.IsHidden && IsEnemyNearby();
            bool holding = threat && !_exhausted && inputReader.HoldBreathHeld;

            if (holding)
            {
                _breath -= dt;
                if (_breath <= 0f) StartGasp();
            }
            else
            {
                _breath = Mathf.Min(maxHoldTime, _breath + rechargeRate * dt);
            }

            if (_exhausted && _breath >= maxHoldTime * 0.5f) _exhausted = false;

            SetHint(threat && !_exhausted);

            _gaspTimer -= dt;
            _exposedTimer = threat && !holding ? _exposedTimer + dt : 0f;
            player.IsBreathAudible = _gaspTimer > 0f || _exposedTimer >= graceTime;
        }

        private bool IsEnemyNearby()
        {
            var enemy = GameManager.Instance != null ? GameManager.Instance.Entity : null;
            if (enemy == null || !enemy.IsZoneActive) return false;

            var state = enemy.StateMachine.CurrentState;
            if (state != enemy.AlertState && state != enemy.SearchState) return false;

            return (enemy.transform.position - player.transform.position).sqrMagnitude <= sniffRange * sniffRange;
        }

        private void StartGasp()
        {
            _exhausted = true;
            _breath = 0f;
            _gaspTimer = gaspDuration;
            AudioManager.Instance.PlaySfx3D(gaspClip, player.transform.position);
        }

        private void SetHint(bool visible)
        {
            if (_hintVisible == visible) return;
            _hintVisible = visible;
            OnHintChanged?.Invoke(visible);
        }
    }
}