using UnityEngine;
using UnityEngine.AI; 
// 1. Under the enemy, create a child named 'SpatialAudio' at about 1 M  height, then add this script.
// 2. On it's AudioSource:
//  - AudioClip : breathing loop
//  - Output : SFX Mixer group
//  - Play On Awake and Loop : (centang)
//  - Spatial Blend : 1
//  - Rollof : Linear, Min 1.5, Max 20
// 3. Assign Agent (the enemy) and listener (player camera)
// 4. Set OcclussionMask to the wall and door layer only. Exclude player and enemy.

namespace SubjectZero.Character.Enemy
{
    [RequireComponent(typeof(AudioSource), typeof(AudioLowPassFilter))]
    public class EnemySpatialAudio : MonoBehaviour
    {
        [SerializeField] [Tooltip("Enemy Object")] private NavMeshAgent agent;
        [SerializeField] [Tooltip("Player Camera")] private Transform listener; // player camera

        [Header("Footsteps")]
        [SerializeField] [Tooltip("Preferably use mono audio clip")] private AudioClip[] footstepClips;
        [SerializeField] private float strideLength = 1.2f;
        [SerializeField, Range(0f, 1f)] private float footstepVolume = 1f;

        [Header("Occlusion")]
        [SerializeField] [Tooltip("Wall and Door Layer, Exclude player and enemy layer")] private LayerMask occlusionMask;
        [SerializeField] private float checkInterval = 0.15f;
        [SerializeField] private float muffledCutoff = 900f;
        [SerializeField, Range(0f, 1f)] private float muffledVolume = 0.5f;
        [SerializeField] private float smoothing = 6f;

        private const float ClearCutoff = 22000f;

        private AudioSource _source;
        private AudioLowPassFilter _filter;
        private float _baseVolume, _distance, _checkTimer;
        private bool _occluded;

        private void Awake()
        {
            _source = GetComponent<AudioSource>();
            _filter = GetComponent<AudioLowPassFilter>();
            _baseVolume = _source.volume;
        }

        private void Update()
        {
            UpdateFootsteps();
            UpdateOcclusion();
        }

        private void UpdateFootsteps()
        {
            if (footstepClips.Length == 0) return;

            _distance += agent.velocity.magnitude * Time.deltaTime;
            if (_distance < strideLength) return;

            _distance = 0f;
            _source.PlayOneShot(footstepClips[Random.Range(0, footstepClips.Length)], footstepVolume);
        }

        private void UpdateOcclusion()
        {
            _checkTimer -= Time.deltaTime;
            if (_checkTimer <= 0f)
            {
                _checkTimer = checkInterval;
                _occluded = Physics.Linecast(listener.position, transform.position,
                    occlusionMask, QueryTriggerInteraction.Ignore);
            }

            float t = smoothing * Time.deltaTime;
            _filter.cutoffFrequency = Mathf.Lerp(_filter.cutoffFrequency, _occluded ? muffledCutoff : ClearCutoff, t);
            _source.volume = Mathf.Lerp(_source.volume, _baseVolume * (_occluded ? muffledVolume : 1f), t);
        }
    }
}