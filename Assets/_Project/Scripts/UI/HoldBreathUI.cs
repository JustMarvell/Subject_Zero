using TMPro;
using UnityEngine;
using SubjectZero.Character.Player;

// The hint shows while the monster is nearby and you're hiding, and disappears once you run out of breath.

// Setup
//  In HUD canvas, create an empty HintRoot with a TMP Text child near the lower-middle of the screen, similar to interaction prompt.
//  Add HoldBreathHintUI to a HUD object (not to HintRoot, which gets deactivated) and assign Breath (the Player's controller) and Hint Root. Hint Text is optional.
// Behavior
//  No UI in the scene: nothing subscribes, so the breath mechanic still works.
//  Hint Root missing: the script disables itself, with no errors.
//  Hint Text missing: the hint still shows, using whatever text is already on the object.

namespace SubjectZero.UI
{
    public class HoldBreathHintUI : MonoBehaviour
    {
        [SerializeField] private HidingBreathController breath;
        [SerializeField] private GameObject hintRoot;
        [SerializeField] private TMP_Text hintText;
        [SerializeField] private string message = "[SPACE] Hold Breath";

        private void Awake()
        {
            // Without a controller or a root object there is nothing to drive, so do nothing.
            if (breath == null || hintRoot == null) { enabled = false; return; }
            if (hintText != null) hintText.text = message;
        }

        private void OnEnable()
        {
            if (breath != null) breath.OnHintChanged += SetVisible;
        }

        private void OnDisable()
        {
            if (breath != null) breath.OnHintChanged -= SetVisible;
        }

        private void Start() => SetVisible(false);

        private void SetVisible(bool visible)
        {
            if (hintRoot != null) hintRoot.SetActive(visible);
        }
    }
}