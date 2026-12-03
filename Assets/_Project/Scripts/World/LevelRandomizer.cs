using System;
using System.Collections.Generic;
using UnityEngine;
using SubjectZero.Character.Enemy;
using SubjectZero.Interaction.Examples;
using SubjectZero.Telemetry;
using Random = System.Random;

namespace SubjectZero.World
{
    /// <summary>
    /// One in the level scene. It places locks, keys, items, hiding spots and the enemy start.
    /// </summary>
    public class LevelRandomizer : MonoBehaviour
    {
        [Serializable]
        public class ItemRule
        {
            public GameObject prefab;
            public int min, max;
            public bool oneInOpenRoom;
        }

        [SerializeField] private int fixedSeed; // 0 = random every run

        [Header("Locks")]
        [SerializeField] private LevelRoom[] rooms;
        [SerializeField] private int minLocks = 2, maxLocks = 4;
        [SerializeField] private KeycardPickup keyPrefab;
        [SerializeField] private LockedDoor exitDoor;

        [Header("Items")]
        [SerializeField] private ItemRule[] items;

        [Header("Hiding Spots")]
        [SerializeField] private GameObject[] hidingSpots;
        [SerializeField] private int minHiding = 5, maxHiding = 9;

        [Header("Enemy")]
        [SerializeField] private PatrolRoute patrolRoute;
        [SerializeField] private Transform playerSpawn;
        [SerializeField] private float minEnemyDistance = 20f;

        private const string ExitKeyId = "exit_key";
        private Random _rng;

        private void Awake()
        {
            int seed = fixedSeed != 0 ? fixedSeed : Environment.TickCount;
            _rng = new Random(seed);

            var locked = new List<LevelRoom>();
            var freeSpots = new Dictionary<LevelRoom, List<Transform>>();
            foreach (var room in rooms)
            {
                freeSpots[room] = new List<Transform>(room.spots);
                foreach (var door in room.doors) door.SetLock(null, null, room);
            }

            PlaceKeys(locked, freeSpots);
            int batteries = PlaceItems(locked, freeSpots);
            int hiding = PlaceHidingSpots();
            PlaceEnemy();

            TelemetryManager.Instance?.SetLayout(seed, locked.Count, batteries, hiding);
            Debug.Log($"[LevelRandomizer] seed {seed}");
        }

        // Lock one room at a time; its key goes in a room that is still open and has no key.
        private void PlaceKeys(List<LevelRoom> locked, Dictionary<LevelRoom, List<Transform>> freeSpots)
        {
            var keyRooms = new HashSet<LevelRoom>();
            int count = _rng.Next(minLocks, maxLocks);

            for (int i = 0; i < count; i++)
            {
                var lockable = new List<LevelRoom>();
                foreach (var r in rooms)
                    if (r.canLock && !locked.Contains(r)) lockable.Add(r);
                if (lockable.Count == 0) break;

                LevelRoom target = Pick(lockable);
                locked.Add(target);

                string id = $"key_{i}";
                foreach (var door in target.doors) door.SetLock(id, target.roomName, target);

                var open = new List<LevelRoom>();
                foreach (var r in rooms)
                    if (!locked.Contains(r) && !keyRooms.Contains(r) && freeSpots[r].Count > 0) open.Add(r);

                LevelRoom keyRoom = Pick(open);
                keyRooms.Add(keyRoom);
                SpawnKey(Take(freeSpots[keyRoom]), id, $"{target.roomName} Key");
            }

            // Exit key goes in the first locked room, which can never already hold a key.
            exitDoor.SetLock(ExitKeyId, "Exit", null);
            SpawnKey(Take(freeSpots[locked[0]]), ExitKeyId, "Exit Key");
        }

        private void SpawnKey(Transform spot, string id, string displayName) 
        {
            KeycardPickup key = Instantiate(keyPrefab, spot.position, spot.rotation, spot);
            key.Init(id, displayName);
            Debug.Log($"Spawned {displayName} at {spot.position}", key);
        }

        private int PlaceItems(List<LevelRoom> locked, Dictionary<LevelRoom, List<Transform>> freeSpots)
        {
            var all = new List<Transform>();
            var open = new List<Transform>();
            foreach (var room in rooms)
            {
                all.AddRange(freeSpots[room]);
                if (!locked.Contains(room)) open.AddRange(freeSpots[room]);
            }

            int batteries = 0;
            foreach (var rule in items)
            {
                int count = _rng.Next(rule.min, rule.max + 1);
                bool isBattery = rule.prefab.GetComponent<BatteryPickup>() != null;

                for (int i = 0; i < count && all.Count > 0; i++)
                {
                    bool useOpen = i == 0 && rule.oneInOpenRoom && open.Count > 0;
                    Transform spot = Pick(useOpen ? open : all);
                    all.Remove(spot);
                    open.Remove(spot);
                    Instantiate(rule.prefab, spot.position, spot.rotation, spot);
                    if (isBattery) batteries++;
                }
            }
            return batteries;
        }

        private int PlaceHidingSpots()
        {
            var pool = new List<GameObject>(hidingSpots);
            int count = Mathf.Min(_rng.Next(minHiding, maxHiding + 1), pool.Count);

            foreach (var spot in pool) spot.SetActive(false);
            for (int i = 0; i < count; i++) Take(pool).SetActive(true);
            return count;
        }

        private void PlaceEnemy()
        {
            var valid = new List<int>();
            for (int i = 0; i < patrolRoute.WaypointCount; i++)
                if (Vector3.Distance(patrolRoute.GetWaypoint(i).position, playerSpawn.position) >= minEnemyDistance)
                    valid.Add(i);

            if (valid.Count > 0) patrolRoute.SetStartIndex(Pick(valid));
            else Debug.LogWarning("[LevelRandomizer] No waypoint far enough from the player.");
        }

        private T Pick<T>(List<T> list) => list[_rng.Next(list.Count)];

        private T Take<T>(List<T> list)
        {
            int i = _rng.Next(list.Count);
            T value = list[i];
            list.RemoveAt(i);
            return value;
        }
    }
}