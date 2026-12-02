using System;
using UnityEngine;
using SubjectZero.Input;

namespace SubjectZero.Character.Player
{
    public class PlayerThrower : MonoBehaviour
    {
        [SerializeField] private PlayerController player;
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private NoiseProjectile projectilePrefab;
        [SerializeField] private float throwSpeed = 12f;
        [SerializeField] private float cooldown = 1f;
        [SerializeField] private int maxCarry = 3;

        public int Count { get; private set; }
        public bool HasSpace => Count < maxCarry;
        public event Action<int> OnCountChanged;

        private float _readyTime;

        private void Update()
        {
            if (player.InputLocked || Time.timeScale <= 0f) return;
            if (!inputReader.ThrowPressedThisFrame || Count <= 0 || Time.time < _readyTime) return;

            Throw();
        }

        public bool AddThrowable()
        {
            if (!HasSpace) return false;
            SetCount(Count + 1);
            return true;
        }

        private void Throw()
        {
            _readyTime = Time.time + cooldown;
            SetCount(Count - 1);

            Transform eye = player.CameraPivot;
            var projectile = Instantiate(projectilePrefab, eye.position + eye.forward * 0.5f, eye.rotation);
            Physics.IgnoreCollision(projectile.GetComponent<Collider>(), player.CharacterController);
            projectile.GetComponent<Rigidbody>().linearVelocity = eye.forward * throwSpeed;
        }

        private void SetCount(int value)
        {
            Count = value;
            OnCountChanged?.Invoke(Count);
        }
    }
}