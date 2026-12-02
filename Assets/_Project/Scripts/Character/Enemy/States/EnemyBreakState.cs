using SubjectZero.Core;
using SubjectZero.Telemetry;
using SubjectZero.World;
using UnityEngine;

namespace SubjectZero.Character.Enemy
{
    public class EnemyBreakState : IState
    {
        private const float PoundInterval = 0.8f;

        private readonly EnemyController _enemy;
        private float _timer, _poundTimer;

        public EnemyBreakState(EnemyController enemy) => _enemy = enemy;

        public void Enter()
        {
            _timer = _poundTimer = 0f;
            _enemy.Agent.ResetPath();
            _enemy.Agent.isStopped = true;
            TelemetryManager.Instance?.RecordFightBack();
        }

        public void Tick()
        {
            BarricadePoint target = _enemy.BreakTarget;
            if (target == null) { _enemy.StateMachine.ChangeState(_enemy.SearchState); return; }

            _timer += Time.deltaTime;
            _poundTimer -= Time.deltaTime;
            if (_poundTimer <= 0f) { _poundTimer = PoundInterval; target.Pound(); }

            if (_timer < _enemy.CurrentBreakDuration) return;

            target.Break();
            _enemy.StateMachine.ChangeState(_enemy.SearchState);
        }

        public void FixedTick() { }
        public void Exit() => _enemy.Agent.isStopped = false;
    }
}