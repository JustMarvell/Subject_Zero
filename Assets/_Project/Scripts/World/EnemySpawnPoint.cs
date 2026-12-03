using UnityEngine;

namespace SubjectZero.World
{
    public enum SpawnType { Vent, Door, Hidden }

    public class EnemySpawnPoint : MonoBehaviour
    {
        public SpawnType type;
        public LevelRoom room;        // leave empty for corridor points
        public AudioClip warningClip;

        // A point inside a room is only usable if the player can access it and isn't in it.
        public bool IsAllowed(Vector3 playerPosition) =>
            room == null || (room.IsAccessible && !room.Contains(playerPosition));

        private void OnDrawGizmos()
        {
            Gizmos.color = type == SpawnType.Vent ? Color.green : type == SpawnType.Door ? Color.yellow : Color.red;
            Gizmos.DrawWireSphere(transform.position, 0.4f);
        }
    }
}