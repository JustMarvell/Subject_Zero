using SubjectZero.Core;
using UnityEngine;

namespace SubjectZero.Character.Enemy
{
    public class EnemyStunState : IState
    {
        private readonly EnemyController _enemy;
        private float _timer;

        public EnemyStunState(EnemyController enemy) => _enemy = enemy;

        public void Enter()
        {
            _timer = 0f;
            _enemy.Agent.ResetPath();
            _enemy.Agent.isStopped = true;
        }

        public void Tick()
        {
            _timer += Time.deltaTime;
            if (_timer >= _enemy.CurrentStunDuration)
                _enemy.StateMachine.ChangeState(_enemy.LostState);
        }

        public void FixedTick() { }
        public void Exit() => _enemy.Agent.isStopped = false;
    }
}