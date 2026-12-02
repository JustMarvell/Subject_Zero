using UnityEngine;
using SubjectZero.Audio;
using SubjectZero.Core;
using SubjectZero.Telemetry;

namespace SubjectZero.Character.Player
{
    [RequireComponent(typeof(Rigidbody))]
    public class NoiseProjectile : MonoBehaviour
    {
        [SerializeField] private AudioClip impactClip;
        [SerializeField] private float noiseRange = 20f;
        [SerializeField] private float lingerTime = 5f;

        private bool _landed;

        private void Start() => Destroy(gameObject, 15f); // safety net if it never lands

        private void OnCollisionEnter(Collision collision)
        {
            if (_landed) return;
            _landed = true;

            AudioManager.Instance.PlaySfx3D(impactClip, transform.position);

            var entity = GameManager.Instance.Entity;
            if (entity != null && entity.InvestigateNoise(transform.position, noiseRange))
                TelemetryManager.Instance?.RecordFightBack();

            Destroy(gameObject, lingerTime);
        }
    }
}