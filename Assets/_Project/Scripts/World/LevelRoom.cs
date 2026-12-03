using UnityEngine;
using SubjectZero.Interaction.Examples;
using SubjectZero.Character.Player;
using SubjectZero.Telemetry;

// One per room, on an empty object at the floor center.

namespace SubjectZero.World
{
    /// <summary>
    /// One Per Room, On an empty object at the floor center
    /// </summary>
    public class LevelRoom : MonoBehaviour
    {
        public string roomName = "Room A";
        public bool canLock = true;
        public LockedDoor[] doors;
        public Transform[] spots;
        public Vector3 areaSize = new Vector3(8f, 3f, 16f);
        public Vector3 areaCenter = new Vector3(0f, 1.5f, 0f);
        private bool _slipped;

        private Bounds Area => new Bounds(transform.position + areaCenter, areaSize);

        public bool Contains(Vector3 position) => Area.Contains(position);

        private void OnDrawGizmosSelected() => Gizmos.DrawWireCube(Area.center, Area.size);

        public bool IsAccessible
        {
            get
            {
                foreach (var door in doors)
                    if (!door.HasKey) return false;
                return true;
            }
        }

        private void Update()
        {
            var keys = PlayerKeyItems.Instance;
            if (_slipped || keys == null || IsAccessible || !Contains(keys.transform.position)) return;

            _slipped = true; // counted once per room
            TelemetryManager.Instance?.RecordSlipIn();
        }
    }
}