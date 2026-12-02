using System.Collections;
using UnityEngine;
using SubjectZero.Audio;
using SubjectZero.Character.Player;
using SubjectZero.Core;
using SubjectZero.Interaction.Examples;
using SubjectZero.UI;

// Setup
// create an empty object with a Box Collider (Is Trigger) in front of a room door, and add the script.
// Add an empty child as Voice Point, placed inside the room at head height, and assign it.
// Fill Lines with mono clips and their subtitles.

// Suggested lines (they should be personal, so theayer realizes later that pl the monster knew them):

// "Hey... it's me. Come here."
// Your brother's nickname for the player, called softly
// A childhood memory, such as "Remember the lake?"

// Pitch-shift one line slightly lower in audio editor so a repeat sounds wrong.

// Notes:

// Use 3–4 triggers in total. The first should be harmless and the later ones can lure.
// A lured monster enters Alert and arms the reaction-time telemetry. Keep lureEntity the same for all playtesters.
// SubtitleUIController only shows or hides, so the subtitle fades out with Hide().

namespace SubjectZero.World
{
    [RequireComponent(typeof(Collider))]
    public class BrotherVoiceTrigger : MonoBehaviour
    {
        [System.Serializable]
        public struct VoiceLine
        {
            public AudioClip clip;
            [TextArea(1, 2)] public string subtitle;
        }

        [SerializeField] private VoiceLine[] lines;
        [SerializeField] private Transform voicePoint;
        [SerializeField] private float delay = 1.5f;
        [SerializeField] private float subtitleLinger = 0.5f;

        [Header("Optional lure")]
        [Tooltip("Sends the monster to investigate the voice. Affects telemetry, so keep it consistent across test groups.")]
        [SerializeField] private bool lureEntity;

        private bool _used;

        private void Reset() => GetComponent<Collider>().isTrigger = true;

        private void OnTriggerStay(Collider other)
        {
            if (_used || lines.Length == 0 || !other.CompareTag("Player")) return;
            if (!ScareDirector.Allow()) return;

            _used = true;
            ScareDirector.Report();
            StartCoroutine(PlayRoutine());
        }

        private IEnumerator PlayRoutine()
        {
            yield return new WaitForSeconds(delay);

            VoiceLine line = lines[Random.Range(0, lines.Length)];
            AudioManager.Instance.PlaySfx3D(line.clip, voicePoint.position);

            bool showSubtitle = AudioLogPickup.CurrentlyPlaying == null && SubtitleUIController.Instance != null;
            if (showSubtitle)
            {
                SubtitleUIController.Instance.SetText(line.subtitle);
                SubtitleUIController.Instance.Show();
            }

            TryLureEntity();

            yield return new WaitForSeconds(line.clip.length + subtitleLinger);
            if (showSubtitle && AudioLogPickup.CurrentlyPlaying == null)
                SubtitleUIController.Instance.Hide();
        }

        private void TryLureEntity()
        {
            if (!lureEntity) return;
            var entity = GameManager.Instance.Entity;
            if (entity == null || !entity.IsZoneActive || !entity.IsInSafeState) return;

            entity.LastKnownPlayerPosition = voicePoint.position;
            entity.StateMachine.ChangeState(entity.AlertState);
        }
    }
}