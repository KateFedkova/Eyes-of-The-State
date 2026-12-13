using UnityEngine;

namespace EyesOfTheState.Enemies.States
{
    /// <summary>
    /// Walk to the current waypoint, stand there, turn towards the next one halfway through the wait, then walk on.
    /// A ledge or wall in the way counts as reaching the waypoint, so a badly placed point can't make the guard fall.
    /// Suspicious: stops and looks towards where Karl was seen. Alerted and seeing Karl: switches to Chase.
    /// </summary>
    public sealed class PatrolState : IEnemyState
    {
        private readonly EnemyBrain _brain;
        private int _targetIndex;
        private int _routeDirection = 1;
        private float _waitTimer;
        private bool _isWaiting;
        private bool _hasTurned;

        public PatrolState(EnemyBrain brain)
        {
            _brain = brain;
        }

        /// <summary>Where the guard is heading (for gizmos/debugging).</summary>
        public Vector2 TargetPoint => _brain.PatrolRoute.GetPoint(_targetIndex);

        public void Enter()
        {
            // Pick up the route wherever the guard is now (also when coming back from a chase later).
            _targetIndex = _brain.PatrolRoute.GetClosestIndex(_brain.Motor.Position.x);
            _isWaiting = false;
        }

        public void Tick(float deltaTime)
        {
            EnemyMotor motor = _brain.Motor;

            if (_brain.ShouldChase)
            {
                _brain.ChangeState(_brain.ChaseState);
                return;
            }

            // "?": stop and stare at where Karl was until the meter drains (or fills up and he chases).
            if (_brain.AlertLevel != AlertLevel.Unaware)
            {
                motor.Stop();
                float toLastSeen = _brain.Vision.LastSeenPosition.x - motor.Position.x;
                if (Mathf.Abs(toLastSeen) > _brain.Config.ArriveDistance) motor.Face(toLastSeen > 0f ? 1 : -1);
                return;
            }

            if (_isWaiting)
            {
                TickWaiting(deltaTime);
                return;
            }

            float distanceX = TargetPoint.x - motor.Position.x;
            if (Mathf.Abs(distanceX) <= _brain.Config.ArriveDistance)
            {
                StartWaiting();
                return;
            }

            int direction = distanceX > 0f ? 1 : -1;
            if (motor.IsBlocked(direction))
            {
                if (_brain.DebugLog)
                    Debug.Log($"{_brain.name}: ledge/wall before waypoint {_targetIndex}, turning here.", _brain);
                StartWaiting();
                return;
            }

            motor.Move(direction, _brain.Config.WalkSpeed);
        }

        public void Exit()
        {
            _brain.Motor.Stop();
        }

        private void StartWaiting()
        {
            _brain.Motor.Stop();
            _isWaiting = true;
            _hasTurned = false;
            _waitTimer = _brain.Config.WaypointWaitTime;
            _targetIndex = _brain.PatrolRoute.GetNextIndex(_targetIndex, ref _routeDirection);
        }

        private void TickWaiting(float deltaTime)
        {
            _waitTimer -= deltaTime;

            // Turn halfway, so the player sees "stop... look the other way... go".
            if (!_hasTurned && _waitTimer <= _brain.Config.WaypointWaitTime * 0.5f)
            {
                _hasTurned = true;
                float distanceX = TargetPoint.x - _brain.Motor.Position.x;
                if (Mathf.Abs(distanceX) > _brain.Config.ArriveDistance) _brain.Motor.Face(distanceX > 0f ? 1 : -1);
            }

            if (_waitTimer <= 0f) _isWaiting = false;
        }
    }
}
