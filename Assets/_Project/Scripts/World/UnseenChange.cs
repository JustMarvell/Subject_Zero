using UnityEngine;
using UnityEngine.Events;
using SubjectZero.Audio;
using SubjectZero.Character.Player;

// The player must first see an object. When they look away or something blocks the view, it swaps to a changed version.

// Setup
// Create an empty object with a Box Collider (Is Trigger) covering the area where the player can see the object, and add the script.
// Set Watch Point to the object's center.
// Assign Before State (the normal version) and After State (the changed version).
// Set Occlusion Mask to walls and doors only.
// Optionally assign an SFX (creak, thud, whisper). On Change can trigger anything else.

// Ideas for the changed state:

// A door that was closed is now ajar, or the reverse.
// A chair or gurney is moved to face the player.
// A bloody handprint or writing appears on a wall.
// A body bag or equipment is gone.
// Light fixtures that were on are now off.

// Notes:

// Make the trigger large enough that the player can't leave it before looking away.
// Don't change anything that blocks the NavMesh, or the monster can get stuck.
// Use 4–6 in total, and make some subtle so players question what they saw.

namespace SubjectZero.World
{
    [RequireComponent(typeof(Collider))]
    public class UnseenChange : MonoBehaviour
    {
        [SerializeField] private Transform watchPoint;
        [SerializeField] private GameObject beforeState;
        [SerializeField] private GameObject afterState;
        [SerializeField] private UnityEvent onChange;
        [SerializeField] private AudioClip sfx;

        [Header("Visibility")]
        [SerializeField] private float viewAngle = 40f;
        [SerializeField] private LayerMask occlusionMask;

        private PlayerController _player;
        private bool _seen;

        private void Reset() => GetComponent<Collider>().isTrigger = true;

        private void Awake()
        {
            enabled = false;
            if (afterState != null) afterState.SetActive(false);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player") || !other.TryGetComponent(out _player)) return;
            enabled = true;
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            enabled = false;
            _seen = false;
        }

        private void Update()
        {
            if (IsVisible()) { _seen = true; return; }
            if (_seen && ScareDirector.Allow()) Apply();
        }

        private bool IsVisible()
        {
            Transform eye = _player.CameraPivot;
            Vector3 toTarget = watchPoint.position - eye.position;

            return Vector3.Angle(eye.forward, toTarget) <= viewAngle
                && !Physics.Linecast(eye.position, watchPoint.position, occlusionMask, QueryTriggerInteraction.Ignore);
        }

        private void Apply()
        {
            ScareDirector.Report();
            
            if (beforeState != null) beforeState.SetActive(false);
            if (afterState != null) afterState.SetActive(true);

            AudioManager.Instance.PlaySfx3D(sfx, watchPoint.position);
            onChange?.Invoke();
            enabled = false;
            Destroy(this);
        }
    }
}