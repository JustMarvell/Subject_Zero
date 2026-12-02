using UnityEngine;
using UnityEngine.UI;
using SubjectZero.Character.Player;
using SubjectZero.Core;

// The heartbeat, heavy breathing and a pulsing vignette get stronger as the monster gets closer. The vignette is a UI image, so it works on any render pipeline.

// Setup
// Vignette image: in HUD canvas, add a full-screen Image (stretch anchors, Raycast Target off).
// Source Image: a radial gradient PNG that is transparent in the center and dark at the edges.
// Color: dark red, for example (120, 0, 0).
// Place it at the top of the hierarchy, so it renders below the pause, caught and document menus.
// Audio: under the player, add two child objects, each with an AudioSource:
// Heartbeat: a single "lub-dub" loop at about 60 BPM, so pitch scaling speeds it up.
// Breathing: a heavy breath loop.
// On both, set Loop ✔, Play On Awake ✘, Spatial Blend 0, and Output to your SFX mixer group.
// Add the script to any object in the HUD, then assign the Player, both AudioSources and the Vignette.

// Notes:

// The vignette pulse is visual only. It speeds up with intensity but isn't synced to the audio beats.
// Distance is measured through walls, so you'll hear your heart race when the monster is just behind a wall.
// Tune nearDistance and farDistance to the corridor length
// The effect fades out during documents, the caught sequence, and the end screen.

namespace SubjectZero.UI
{
    public class FearFeedbackController : MonoBehaviour
    {
        [SerializeField] private PlayerController player;
        [SerializeField] private AudioSource heartbeat;
        [SerializeField] private AudioSource breathing;
        [SerializeField] private Image vignette;

        [Header("Distance (m)")]
        [SerializeField] private float farDistance = 15f;
        [SerializeField] private float nearDistance = 3f;

        [Header("Minimum intensity per state")]
        [SerializeField, Range(0f, 1f)] private float alertMin = 0.35f;
        [SerializeField, Range(0f, 1f)] private float chaseMin = 0.8f;

        [Header("Response")]
        [SerializeField] private float riseSpeed = 1.5f;
        [SerializeField] private float fallSpeed = 0.4f;
        [SerializeField, Range(0f, 1f)] private float maxVignetteAlpha = 0.85f;
        [SerializeField] private Vector2 bpmRange = new(60f, 150f);
        [SerializeField] private Vector2 heartbeatPitchRange = new(0.9f, 1.3f);

        private float _intensity, _pulsePhase;

        private void Update()
        {
            float target = ComputeTarget();
            float speed = target > _intensity ? riseSpeed : fallSpeed;
            _intensity = Mathf.MoveTowards(_intensity, target, speed * Time.unscaledDeltaTime);

            ApplyVignette();
            SetLoop(heartbeat, _intensity, Mathf.Lerp(heartbeatPitchRange.x, heartbeatPitchRange.y, _intensity));
            SetLoop(breathing, Mathf.InverseLerp(0.4f, 1f, _intensity), 1f);
        }

        private float ComputeTarget()
        {
            var enemy = GameManager.Instance != null ? GameManager.Instance.Entity : null;
            if (enemy == null || !enemy.IsZoneActive || player.InputLocked) return 0f;

            float distance = Vector3.Distance(enemy.transform.position, player.transform.position);
            float t = Mathf.InverseLerp(farDistance, nearDistance, distance);

            var state = enemy.StateMachine.CurrentState;
            if (state == enemy.ChaseState) t = Mathf.Max(t, chaseMin);
            else if (state == enemy.AlertState || state == enemy.SearchState) t = Mathf.Max(t, alertMin);
            return t;
        }

        private void ApplyVignette()
        {
            _pulsePhase += Mathf.Lerp(bpmRange.x, bpmRange.y, _intensity) / 60f * Mathf.PI * 2f * Time.unscaledDeltaTime;
            float pulse = 0.75f + 0.25f * Mathf.Sin(_pulsePhase);

            Color c = vignette.color;
            c.a = _intensity * maxVignetteAlpha * pulse;
            vignette.color = c;
        }

        private static void SetLoop(AudioSource source, float volume, float pitch)
        {
            source.volume = volume;
            source.pitch = pitch;

            bool audible = volume > 0.01f;
            if (audible && !source.isPlaying) source.Play();
            else if (!audible && source.isPlaying) source.Stop();
        }
    }
}