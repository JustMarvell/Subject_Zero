using UnityEngine;

// Setup
//  Player: add PlayerBarricades.
//  Barricade point: on each doorway you want to allow:
//  Add an empty object with BarricadePoint.
//  Add a thin non-trigger BoxCollider over the doorway for the interact raycast.
//  Add a child Barricade object (planks or a shelf) with solid colliders. No NavMeshObstacle on it.
//  Interact collider must not block the player. Put the BarricadePoint object on a new layer(for example InteractOnly), then in Project Settings > Physics, turn off collision between InteractOnly and your player layer. Make sure your PlayerInteractor mask still includes that layer.
//  Pickups: place objects with a Collider and BarricadePickup around the zone, preferably near rooms with hiding spots.
// Notes
//  NavMesh stays open: the monster walks up to the barricade and breaks it, instead of finding a path around. Don't carve it in the NavMesh, or it will get stuck or reroute.
//  Both sides blocked: it blocks the player too, so the best use is placing it from inside a room, then hiding. That connects to your hold-breath mechanic while the monster pounds on the door.
//  Telemetry: RecordFightBack() is logged when the monster actually starts breaking a barricade, so an unused barricade doesn't count.
//  Stun interaction: a stun interrupts a break, and the monster resumes breaking if it comes back.
//  DDA: break time uses the same score direction as the stun duration, and the scare director treats the break state as busy.

namespace SubjectZero.Character.Player
{
    public class PlayerBarricades : MonoBehaviour
    {
        [SerializeField] private int maxCarry = 2;

        public int Count { get; private set; }
        public bool HasSpace => Count < maxCarry;

        public bool Add()
        {
            if (!HasSpace) return false;
            Count++;
            return true;
        }

        public bool TryUse()
        {
            if (Count <= 0) return false;
            Count--;
            return true;
        }
    }
}