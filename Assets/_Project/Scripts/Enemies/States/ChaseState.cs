using UnityEngine;

namespace EyesOfTheState.Enemies.States
{
    /// <summary>
    /// Run towards Karl while he is seen. The CaptureZone catches him on contact. If Karl stays out of sight for
    /// longer than the config's lose-sight time, switch to Search at his last seen position.
    /// The motor still refuses to run off ledges, so a chasing guard stops at the edge instead of falling.
    /// </summary>
    public sealed class ChaseState : IEnemyState
    {
        private readonly EnemyBrain _brain;
        private float _outOfSightTimer;

        public ChaseState(EnemyBrain brain)
        {
            _brain = brain;
        }

        public void Enter()
        {
            _outOfSightTimer = 0f;
        }

        public void Tick(float deltaTime)
        {
            if (_brain.Vision.CanSeePlayer)
            {
                _outOfSightTimer = 0f;
            }
            else
            {
                _outOfSightTimer += deltaTime;
                if (_outOfSightTimer > _brain.Config.LoseSightTime)
                {
                    _brain.ChangeState(_brain.SearchState);
                    return;
                }
            }

            // Keep running to where Karl was last seen, also during the short out-of-sight grace time.
            EnemyMotor motor = _brain.Motor;
            float distanceX = _brain.Vision.LastSeenPosition.x - motor.Position.x;
            if (Mathf.Abs(distanceX) <= _brain.Config.ArriveDistance)
            {
                motor.Stop();
                return;
            }

            motor.Move(distanceX > 0f ? 1 : -1, _brain.Config.ChaseSpeed);
        }

        public void Exit()
        {
            _brain.Motor.Stop();
        }
    }
}
