using UnityEngine;
using SubjectZero.Audio;
using SubjectZero.Character.Player;

namespace SubjectZero.Interaction.Examples
{
    public class SearchableContainer : MonoBehaviour, IInteractable
    {
        [SerializeField] private string displayName = "Drawer";
        [SerializeField] [Tooltip("Drawers: e.g. (0, 0, 0.4)")] private Vector3 openOffset;   // drawers: e.g. (0, 0, 0.4)
        [SerializeField] [Tooltip("Closet Doors: e.g. (0, 100, 0)")] private Vector3 openRotation; // closet doors: e.g. (0, 100, 0)
        [SerializeField] private float speed = 6f;
        [SerializeField] private AudioClip openClip, closeClip;

        private Vector3 _closedPos;
        private Quaternion _closedRot;
        private bool _isOpen;

        public string InteractionPrompt => $"{(_isOpen ? "Close" : "Open")} {displayName}";
        public bool CanInteract(PlayerController player) => true;

        private void Awake()
        {
            _closedPos = transform.localPosition;
            _closedRot = transform.localRotation;
        }

        public void Interact(PlayerController player)
        {
            _isOpen = !_isOpen;
            AudioManager.Instance?.PlaySfx3D(_isOpen ? openClip : closeClip, transform.position);
        }

        private void Update()
        {
            Vector3 pos = _isOpen ? _closedPos + openOffset : _closedPos;
            Quaternion rot = _isOpen ? _closedRot * Quaternion.Euler(openRotation) : _closedRot;
            float t = speed * Time.deltaTime;

            transform.localPosition = Vector3.Lerp(transform.localPosition, pos, t);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, rot, t);
        }
    }
}