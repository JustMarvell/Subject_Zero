using System.Collections;
using UnityEngine;
using MimicSpace;
using SubjectZero.Audio;
using SubjectZero.Character.Player;
using SubjectZero.Core;
using Unity.AppUI.UI;

// setup 
// 1. monster prefab : duplicate monster's visual only (mimic + body mesh). Remove movement, NavMeshAgent, colliders, and all enemy and audio scripts
// 2. in the scene, add an empty object with a collider (is trigger) and this script. Place the box where the player has a clear view down the corridor.
// 3. add a StartPoint and end point about 0.8 m above the floor, ideally running from one doorway to another
// 4. set 'OcclussionMask' to walls and doors. Assign a short skitter or stingger sfx

namespace SubjectZero.World
{
    [RequireComponent(typeof(Collider))]
    public class CorridorGlimpse : MonoBehaviour
    {
        [Header("Path")]
        [SerializeField] [Tooltip("Enemy Prefab")] private GameObject ghostPrefab;
        [SerializeField] [Tooltip("Where the enemy show up")] private Transform startPoint;
        [SerializeField] [Tooltip("Where the enemy will go to")] private Transform endPoint;
        [SerializeField] private float speed = 6f;

        [Header("Trigger")]
        [SerializeField] private float triggerViewAngle = 35f;
        [SerializeField] private bool oneShot = true;
        [SerializeField] private float cooldown = 60f;

        [Header("Vanish")]
        [SerializeField] private float vanishDistance = 6f;
        [SerializeField] private float lightAngle = 15f;
        [SerializeField] private float lightRange = 15f;
        [SerializeField] [Tooltip("Set to the wall and door layer")] private LayerMask occlusionMask;
        [SerializeField] [Tooltip("Preferably a short skitter or stingger sfx")] private AudioClip sfx;

        private bool _running, _used;
        private float _readyTime;

        private void Reset() => GetComponent<Collider>().isTrigger = true;

        private void OnTriggerStay(Collider other)
        {
            if (_running || (oneShot && _used) || Time.time < _readyTime) return;
            if (!ScareDirector.Allow()) return;
            if (!other.CompareTag("Player") || !other.TryGetComponent(out PlayerController player)) return;

            var entity = GameManager.Instance.Entity;
            if (entity != null && entity.IsZoneActive && !entity.IsInSafeState) return;
            if (!IsLookingAt(player.CameraPivot, startPoint.position, triggerViewAngle)) return;

            StartCoroutine(GlimpseRoutine(player));
        }

        private IEnumerator GlimpseRoutine(PlayerController player)
        {
            ScareDirector.Report();
            
            _running = _used = true;

            Vector3 direction = (endPoint.position - startPoint.position).normalized;
            var ghost = Instantiate(ghostPrefab, startPoint.position, Quaternion.LookRotation(direction));
            var mimic = ghost.GetComponentInChildren<Mimic>();
            AudioManager.Instance.PlaySfx3D(sfx, startPoint.position);

            while (ghost.transform.position != endPoint.position && !ShouldVanish(player, ghost.transform.position))
            {
                ghost.transform.position = Vector3.MoveTowards(
                    ghost.transform.position, endPoint.position, speed * Time.deltaTime);
                if (mimic != null) mimic.velocity = direction * speed;
                yield return null;
            }

            Destroy(ghost);
            _readyTime = Time.time + cooldown;
            _running = false;
        }

        private bool ShouldVanish(PlayerController player, Vector3 position)
        {
            Transform eye = player.CameraPivot;
            float distance = Vector3.Distance(eye.position, position);
            if (distance <= vanishDistance) return true;

            return player.IsFlashlightOn && distance <= lightRange
                && IsLookingAt(eye, position, lightAngle)
                && !Physics.Linecast(eye.position, position, occlusionMask, QueryTriggerInteraction.Ignore);
        }

        private static bool IsLookingAt(Transform eye, Vector3 target, float angle) =>
            Vector3.Angle(eye.forward, target - eye.position) <= angle;
    }
}