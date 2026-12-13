using UnityEngine;

namespace EyesOfTheState.Level
{
    /// <summary>
    /// Moves kinematic bodies (doors, platforms, machines) by setting their velocity instead of teleporting them.
    /// That keeps interpolation smooth and lets Karl read the platform's velocity to ride along with it.
    /// </summary>
    public static class KinematicMotion
    {
        private const float ArriveDistance = 0.001f;

        /// <summary>Sets <paramref name="body"/>'s velocity so it moves toward <paramref name="target"/> at
        /// <paramref name="speed"/>, landing exactly on it in the final step. Call from FixedUpdate.</summary>
        /// <returns>True once the body is at the target (velocity is then zero).</returns>
        public static bool StepTowards(Rigidbody2D body, Vector2 target, float speed, float deltaTime)
        {
            Vector2 toTarget = target - body.position;
            float distance = toTarget.magnitude;

            if (distance <= ArriveDistance)
            {
                body.linearVelocity = Vector2.zero;
                return true;
            }

            float step = speed * deltaTime;
            body.linearVelocity = distance <= step ? toTarget / deltaTime : toTarget / distance * speed;
            return false;
        }

        /// <summary>Puts the body at <paramref name="position"/> immediately, at rest.</summary>
        public static void Snap(Rigidbody2D body, Vector2 position)
        {
            body.linearVelocity = Vector2.zero;
            body.position = position;
            body.transform.position = new Vector3(position.x, position.y, body.transform.position.z);
        }
    }
}
