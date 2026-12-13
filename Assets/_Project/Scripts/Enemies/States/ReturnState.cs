using UnityEngine;

namespace EyesOfTheState.Enemies.States
{
    /// <summary>
    /// After a search: walk back to the nearest waypoint of the patrol route, then <see cref="PatrolState"/>.
    /// Seeing Karl again while Alerted restarts the chase.
    /// </summary>
    public sealed class ReturnState : IEnemyState
    {
        private readonly EnemyBrain _brain;
        private float _targetX;

        public ReturnState(EnemyBrain brain)
        {
            _brain = brain;
        }

        /// <summary>The waypoint the guard is returning to (for gizmos/debugging).</summary>
        public float TargetX => _targetX;

        public void Enter()
        {
            PatrolRoute route = _brain.PatrolRoute;
            _targetX = route.GetPoint(route.GetClosestIndex(_brain.Motor.Position.x)).x;
        }

        public void Tick(float deltaTime)
        {
            if (_brain.ShouldChase)
            {
                _brain.ChangeState(_brain.ChaseState);
                return;
            }

            EnemyMotor motor = _brain.Motor;
            float distanceX = _targetX - motor.Position.x;
            int direction = distanceX > 0f ? 1 : -1;

            // Blocked counts as back on the route; PatrolState handles ledges/walls from there.
            if (Mathf.Abs(distanceX) <= _brain.Config.ArriveDistance || motor.IsBlocked(direction))
            {
                _brain.ChangeState(_brain.PatrolState);
                return;
            }

            motor.Move(direction, _brain.Config.WalkSpeed);
        }

        public void Exit()
        {
            _brain.Motor.Stop();
        }
    }
}
