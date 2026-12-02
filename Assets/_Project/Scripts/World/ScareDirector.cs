using UnityEngine;
using SubjectZero.Core;
using SubjectZero.Telemetry;
using SubjectZero.UI;

// It's a gate, not a spawner. existing scare triggers ask it for permission before firing, and it
// blocks them when the player is stressed, busy, or the cooldown hasn't passed. Static helpers mean
// the triggers still work if the director isn't in the scene.

// Setup

//  Add ScareDirector to an object in the Bootstrap scene, next to other managers. It has no references to assign.

// How it behaves
//  No scares for the first 20 s, during a chase or alert, while reading, or while caught.
//  Hard block when stress_score is above 0.4, which gives stressed players a breather.
//  Cooldown after each scare: about 25 s if the player is relaxed (score -1), about 90 s if stressed (score +1).
//  It reads the rule-based stress_score from LatestSample, so it's identical in your rule-based and ML test groups.

// Tuning: 
//  if Zone 3 feels too empty, lower minCooldown. If it feels spammy, raise maxCooldown.
//  Since a blocked scare simply waits, the triggers fire later, once the score drops.

namespace SubjectZero.World
{
    public class ScareDirector : MonoBehaviour
    {
        public static ScareDirector Instance { get; private set; }

        [Header("Cooldown (scales with stress_score)")]
        [SerializeField] private float minCooldown = 25f; // player too relaxed -> scare often
        [SerializeField] private float maxCooldown = 90f; // player stressed -> scare rarely
        [SerializeField] private float startDelay = 20f;

        [Header("Hard block")]
        [Tooltip("No scares at all while stress_score is above this.")]
        [SerializeField, Range(-1f, 1f)] private float blockAboveScore = 0.4f;

        private float _readyTime;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            _readyTime = Time.time + startDelay;
        }

        /// <summary>True when no director exists, so scare scripts work standalone.</summary>
        public static bool Allow() => Instance == null || Instance.CanScare();

        /// <summary>Call when a scare actually starts, to begin the cooldown.</summary>
        public static void Report()
        {
            if (Instance != null) Instance.StartCooldown();
        }

        private bool CanScare()
        {
            if (Time.time < _readyTime || IsBusy()) return false;
            return CurrentScore() <= blockAboveScore;
        }

        private void StartCooldown() =>
            _readyTime = Time.time + Mathf.Lerp(minCooldown, maxCooldown, Mathf.InverseLerp(-1f, 1f, CurrentScore()));

        private static float CurrentScore()
        {
            var t = TelemetryManager.Instance;
            return t != null && t.LatestSample != null ? t.LatestSample.stress_score : 0f;
        }

        private static bool IsBusy()
        {
            var entity = GameManager.Instance != null ? GameManager.Instance.Entity : null;
            if (entity != null && entity.IsZoneActive && !entity.IsInSafeState) return true;

            return (CaughtSequenceController.Instance != null && CaughtSequenceController.Instance.IsActive)
                || (TextDocumentController.Instance != null && TextDocumentController.Instance.IsReading);
        }
    }
}