using UnityEngine;
using UnityEngine.AI;
using SubjectZero.Character.Player;
using SubjectZero.Audio;
using SubjectZero.World;

namespace SubjectZero.Interaction.Examples
{
    public class LockedDoor : MonoBehaviour, IInteractable
    {
        [SerializeField] private string requiredItemId = "zone1_keycard";
        [SerializeField] private float openAngle = 90f;
        [SerializeField] private float rotateSpeed = 4f;
        [SerializeField] private NavMeshObstacle navObstacle;
        [SerializeField] private Transform hinge;

        [SerializeField] private AudioClip openClip;
        [SerializeField] private AudioClip closeClip;

        private Quaternion _closedRotation, _openRotation;
        private bool _isOpen;
        private LevelRoom _room;
        private string _label;

        public string InteractionPrompt =>
            !IsUsable ? (_label == null ? "Locked" : $"Locked ({_label})")
            : _isOpen ? "Close Door" : "Open Door";

        private void Awake()
        {
            _closedRotation = hinge != null ? hinge.transform.localRotation : transform.localRotation;
            _openRotation = _closedRotation * Quaternion.Euler(0f, openAngle, 0f);
            SyncObstacle();
        }

        public bool CanInteract(PlayerController player) => IsUsable;

        public void Interact(PlayerController player)
        {
            SetOpen(!_isOpen);
            AudioManager.Instance?.PlaySfx3D(_isOpen ? openClip : closeClip, transform.position);
        }

        /// <summary>Bypasses the key check entirely - used only by the entity.</summary>
        public void EntityOpen() => SetOpen(true);
        public void EntityClose() => SetOpen(false);

        public bool HasKey => string.IsNullOrEmpty(requiredItemId) || (PlayerKeyItems.Instance != null && PlayerKeyItems.Instance.HasItem(requiredItemId));

        // Always usable from inside the room, so the player can't be trapped.
        private bool IsUsable => HasKey ||
            (_room != null && PlayerKeyItems.Instance != null &&
             _room.Contains(PlayerKeyItems.Instance.transform.position));

        private void SetOpen(bool open)
        {
            _isOpen = open;
            SyncObstacle();
        }

        public void SetLock(string itemId, string label, LevelRoom room)
        {
            requiredItemId = itemId;
            _label = label;
            _room = room;
        }

        private void SyncObstacle()
        {
            if (navObstacle != null)
                navObstacle.enabled = !_isOpen;
        }

        private void Update()
        {
            Quaternion target = _isOpen ? _openRotation : _closedRotation;
            if (hinge == null)
                transform.localRotation = Quaternion.Slerp(transform.localRotation, target, rotateSpeed * Time.deltaTime);
            else
                hinge.transform.localRotation = Quaternion.Slerp(hinge.transform.localRotation, target, rotateSpeed * Time.deltaTime);
        }   
    }
}