using System;
using UnityEngine;

namespace EyesOfTheState.Enemies
{
    /// <summary>
    /// How sure a guard is that he has seen Karl, from 0 (nothing) to 1 (certain). Fills while Karl is seen — faster
    /// the closer he is — and drains while he is not. Plain C# so it can be unit-tested; <see cref="EnemyBrain"/>
    /// owns one per guard and feeds it from the <see cref="VisionSensor"/>.
    /// Levels: below the suspicious threshold = Unaware, above = Suspicious, full = Alerted. Once Alerted the guard
    /// stays Alerted until the meter drains below the alerted-exit threshold, so "!" does not flicker.
    /// </summary>
    public sealed class SuspicionMeter
    {
        private readonly float _nearFillRate;
        private readonly float _farFillRate;
        private readonly float _drainRate;
        private readonly float _suspiciousThreshold;
        private readonly float _alertedExitThreshold;

        /// <summary>Raised with the new level whenever <see cref="Level"/> changes.</summary>
        public event Action<AlertLevel> LevelChanged;

        public float Value { get; private set; }
        public AlertLevel Level { get; private set; } = AlertLevel.Unaware;

        public SuspicionMeter(float nearFillRate, float farFillRate, float drainRate, float suspiciousThreshold,
            float alertedExitThreshold)
        {
            _nearFillRate = Mathf.Max(0f, nearFillRate);
            _farFillRate = Mathf.Max(0f, farFillRate);
            _drainRate = Mathf.Max(0f, drainRate);
            _suspiciousThreshold = Mathf.Clamp01(suspiciousThreshold);
            _alertedExitThreshold = Mathf.Clamp01(alertedExitThreshold);
        }

        public SuspicionMeter(EnemyConfig config)
            : this(config.NearFillRate, config.FarFillRate, config.DrainRate, config.SuspiciousThreshold,
                config.AlertedExitThreshold)
        {
        }

        /// <summary>
        /// Advance the meter by <paramref name="deltaTime"/> seconds.
        /// <paramref name="closeness"/> is 1 when Karl is right next to the guard, 0 at the edge of his view distance.
        /// <paramref name="visibility"/> (0..1) scales the fill rate: crouching or standing in shadow fills it slower.
        /// </summary>
        public void Tick(float deltaTime, bool isPlayerSeen, float closeness, float visibility = 1f)
        {
            if (deltaTime <= 0f) return;

            float change = isPlayerSeen
                ? Mathf.Lerp(_farFillRate, _nearFillRate, Mathf.Clamp01(closeness)) * Mathf.Clamp01(visibility) * deltaTime
                : -_drainRate * deltaTime;

            Value = Mathf.Clamp01(Value + change);
            UpdateLevel();
        }

        /// <summary>Back to 0 and Unaware (respawn, Task 14). Raises <see cref="LevelChanged"/> if the level changes.</summary>
        public void Reset()
        {
            Value = 0f;
            UpdateLevel();
        }

        private void UpdateLevel()
        {
            AlertLevel next;
            if (Value >= 1f) next = AlertLevel.Alerted;
            else if (Level == AlertLevel.Alerted && Value >= _alertedExitThreshold) next = AlertLevel.Alerted;
            else if (Value >= _suspiciousThreshold) next = AlertLevel.Suspicious;
            else next = AlertLevel.Unaware;

            if (next == Level) return;
            Level = next;
            LevelChanged?.Invoke(next);
        }
    }
}
