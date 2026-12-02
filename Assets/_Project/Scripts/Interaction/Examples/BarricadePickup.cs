using UnityEngine;
using SubjectZero.Character.Player;
using SubjectZero.Audio;

namespace SubjectZero.Interaction.Examples
{
    public class BarricadePickup : MonoBehaviour, IInteractable
    {
        [SerializeField] private AudioClip pickupClip;

        public string InteractionPrompt => "Pick Up Barricade";

        public bool CanInteract(PlayerController player) =>
            player.TryGetComponent(out PlayerBarricades b) && b.HasSpace;

        public void Interact(PlayerController player)
        {
            if (!player.TryGetComponent(out PlayerBarricades b) || !b.Add()) return;

            AudioManager.Instance.PlaySfx3D(pickupClip, transform.position);
            Destroy(gameObject);
        }
    }
}