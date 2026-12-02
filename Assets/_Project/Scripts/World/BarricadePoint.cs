using UnityEngine;
using SubjectZero.Audio;
using SubjectZero.Character.Player;
using SubjectZero.Core;
using SubjectZero.Interaction;

namespace SubjectZero.World
{
    public class BarricadePoint : MonoBehaviour, IInteractable
    {
        [SerializeField] private GameObject barricade; // child object with the solid colliders and mesh
        [SerializeField] private float triggerRange = 1.8f;
        [SerializeField] private AudioClip placeClip, poundClip, breakClip;

        private bool _placed;

        public string InteractionPrompt => _placed ? "Barricaded" : "Barricade Door";

        public bool CanInteract(PlayerController player) =>
            !_placed && player.TryGetComponent(out PlayerBarricades b) && b.Count > 0;

        private void Awake()
        {
            barricade.SetActive(false);
            enabled = false; // Update only runs while a barricade is placed
        }

        public void Interact(PlayerController player)
        {
            if (!player.TryGetComponent(out PlayerBarricades b) || !b.TryUse()) return;

            _placed = true;
            barricade.SetActive(true);
            enabled = true;
            AudioManager.Instance.PlaySfx3D(placeClip, transform.position);
        }

        private void Update()
        {
            var entity = GameManager.Instance.Entity;
            if (entity == null || !entity.IsZoneActive) return;

            Vector3 offset = entity.transform.position - transform.position;
            offset.y = 0f;
            if (offset.sqrMagnitude <= triggerRange * triggerRange)
                entity.TryBreak(this);
        }

        public void Pound() => AudioManager.Instance.PlaySfx3D(poundClip, transform.position);

        public void Break()
        {
            _placed = false;
            barricade.SetActive(false);
            enabled = false;
            AudioManager.Instance.PlaySfx3D(breakClip, transform.position);
        }
    }
}