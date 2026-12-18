using UnityEngine;

namespace EyesOfTheState.Enemies.States
{
    /// <summary>
    /// The guard heard something: walk (not run) to where the noise came from, look left and right for the config's
    /// investigate duration, then <see cref="ReturnState"/>. A new noise on the way moves the target.
    /// Noise alone never starts a chase: only seeing Karl does (Suspicious: stop and stare; Alerted: chase).
    /// </summary>
    public sealed class InvestigateState : IEnemyState
    {
        private readonly EnemyBrain _brain;
        private float _targetX;
        private bool _hasArrived;
        private float _investigateTimer;
        private float _lookTimer;

        public InvestigateState(EnemyBrain brain)
        {
            _brain = brain;
        }

        /// <summary>Where the guard is going to look (for gizmos/debugging).</summary>
        public float TargetX => _targetX;

        /// <summary>True once the guard has reached the noise and is looking left and right (look-around animation).
        /// False while he stops to stare at Karl.</summary>
        public bool IsLookingAround => _hasArrived && _brain.AlertLevel == AlertLevel.Unaware;

        /// <summary>Go and check this spot. Called before entering, and again if another noise is heard.</summary>
        public void SetTarget(Vector2 position)
        {
            _targetX = position.x;
            _hasArrived = false;
            _investigateTimer = _brain.Config.InvestigateDuration;
            _lookTimer = _brain.Config.LookAroundInterval;
        }

        public void Enter()
        {
        }

        public void Tick(float deltaTime)
        {
            EnemyMotor motor = _brain.Motor;

            if (_brain.ShouldChase)
            {
                _brain.ChangeState(_brain.ChaseState);
                return;
            }

            // "?": stop and stare at Karl, like on patrol. Carry on to the noise once the meter drains.
            if (_brain.AlertLevel != AlertLevel.Unaware)
            {
                motor.Stop();
                float toLastSeen = _brain.Vision.LastSeenPosition.x - motor.Position.x;
                if (Mathf.Abs(toLastSeen) > _brain.Config.ArriveDistance) motor.Face(toLastSeen > 0f ? 1 : -1);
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
                motor.Face(-motor.FacingDirection);
            }

            _investigateTimer -= deltaTime;
            if (_investigateTimer <= 0f) _brain.ChangeState(_brain.ReturnState);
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

            // A ledge or wall before the spot counts as arriving: look around from here.
            if (Mathf.Abs(distanceX) <= _brain.Config.ArriveDistance || motor.IsBlocked(direction))
            {
                motor.Stop();
                _hasArrived = true;
                if (_brain.DebugLog) Debug.Log($"{_brain.name}: investigating around x = {motor.Position.x:0.0}.", _brain);
                return;
            }

            motor.Move(direction, _brain.Config.WalkSpeed);
        }
    }
}
