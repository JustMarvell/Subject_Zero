using UnityEngine;
using SubjectZero.Character.Player;
using SubjectZero.Audio;

namespace SubjectZero.Interaction.Examples
{
    public class ThrowablePickup : MonoBehaviour, IInteractable
    {
        [SerializeField] private string displayName = "Bottle";
        [SerializeField] private AudioClip pickupClip;

        public string InteractionPrompt => $"Pick Up {displayName}";

        public bool CanInteract(PlayerController player) =>
            player.TryGetComponent(out PlayerThrower thrower) && thrower.HasSpace;

        public void Interact(PlayerController player)
        {
            if (!player.TryGetComponent(out PlayerThrower thrower) || !thrower.AddThrowable()) return;

            AudioManager.Instance.PlaySfx3D(pickupClip, transform.position);
            Destroy(gameObject);
        }
    }
}