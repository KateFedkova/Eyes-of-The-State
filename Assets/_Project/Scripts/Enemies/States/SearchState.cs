using UnityEngine;

namespace EyesOfTheState.Enemies.States
{
    /// <summary>
    /// Karl got away: hurry to where he was last seen, then look left and right for the config's search duration,
    /// then <see cref="ReturnState"/>. Seeing Karl again while Alerted restarts the chase.
    /// </summary>
    public sealed class SearchState : IEnemyState
    {
        private readonly EnemyBrain _brain;
        private float _targetX;
        private bool _hasArrived;
        private float _searchTimer;
        private float _lookTimer;

        public SearchState(EnemyBrain brain)
        {
            _brain = brain;
        }

        /// <summary>Where the guard is searching (for gizmos/debugging).</summary>
        public float TargetX => _targetX;

        /// <summary>True once the guard has reached the spot and is looking left and right (look-around animation).</summary>
        public bool IsLookingAround => _hasArrived;

        public void Enter()
        {
            _targetX = _brain.Vision.LastSeenPosition.x;
            _hasArrived = false;
            _searchTimer = _brain.Config.SearchDuration;
            _lookTimer = _brain.Config.LookAroundInterval;
        }

        public void Tick(float deltaTime)
        {
            if (_brain.ShouldChase)
            {
                _brain.ChangeState(_brain.ChaseState);
                return;
            }

            if (!_hasArrived)
            {
                WalkToTarget();
                return;
            }

            _lookTimer -= deltaTime;
            if (_lookTimer <= 0f)
            {
                _lookTimer = _brain.Config.LookAroundInterval;
                _brain.Motor.Face(-_brain.Motor.FacingDirection);
            }

            _searchTimer -= deltaTime;
            if (_searchTimer <= 0f) _brain.ChangeState(_brain.ReturnState);
        }

        public void Exit()
        {
            _brain.Motor.Stop();
        }

        private void WalkToTarget()
        {
            EnemyMotor motor = _brain.Motor;
            float distanceX = _targetX - motor.Position.x;
            int direction = distanceX > 0f ? 1 : -1;

            // A ledge or wall before the spot counts as arriving: search from here.
            if (Mathf.Abs(distanceX) <= _brain.Config.ArriveDistance || motor.IsBlocked(direction))
            {
                motor.Stop();
                _hasArrived = true;
                if (_brain.DebugLog) Debug.Log($"{_brain.name}: searching around x = {motor.Position.x:0.0}.", _brain);
                return;
            }

            motor.Move(direction, _brain.Config.ChaseSpeed);
        }
    }
}
