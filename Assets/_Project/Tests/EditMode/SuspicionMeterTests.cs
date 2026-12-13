using System.Collections.Generic;
using EyesOfTheState.Enemies;
using NUnit.Framework;

namespace EyesOfTheState.Tests
{
    public sealed class SuspicionMeterTests
    {
        private const float Near = 2f;
        private const float Far = 0.5f;
        private const float Drain = 0.25f;
        private const float Suspicious = 0.25f;
        private const float AlertedExit = 0.6f;
        private const float Tolerance = 0.0001f;

        private SuspicionMeter _meter;

        [SetUp]
        public void SetUp()
        {
            _meter = new SuspicionMeter(Near, Far, Drain, Suspicious, AlertedExit);
        }

        [Test]
        public void StartsEmptyAndUnaware()
        {
            Assert.AreEqual(0f, _meter.Value);
            Assert.AreEqual(AlertLevel.Unaware, _meter.Level);
        }

        [Test]
        public void FillsAtNearRateWhenClose()
        {
            _meter.Tick(0.1f, true, 1f);
            Assert.AreEqual(0.2f, _meter.Value, Tolerance);
        }

        [Test]
        public void FillsAtFarRateAtEdgeOfView()
        {
            _meter.Tick(0.1f, true, 0f);
            Assert.AreEqual(0.05f, _meter.Value, Tolerance);
        }

        [Test]
        public void CloserFillsFaster()
        {
            var far = new SuspicionMeter(Near, Far, Drain, Suspicious, AlertedExit);
            far.Tick(0.1f, true, 0.2f);
            _meter.Tick(0.1f, true, 0.8f);
            Assert.Greater(_meter.Value, far.Value);
        }

        [Test]
        public void DrainsWhenNotSeenAndNeverGoesBelowZero()
        {
            _meter.Tick(0.2f, true, 1f); // 0.4
            _meter.Tick(1f, false, 0f); // 0.15
            Assert.AreEqual(0.15f, _meter.Value, Tolerance);

            _meter.Tick(10f, false, 0f);
            Assert.AreEqual(0f, _meter.Value);
        }

        [Test]
        public void NeverGoesAboveOne()
        {
            _meter.Tick(10f, true, 1f);
            Assert.AreEqual(1f, _meter.Value);
        }

        [Test]
        public void BecomesSuspiciousAtThreshold()
        {
            _meter.Tick(0.1f, true, 1f); // 0.2
            Assert.AreEqual(AlertLevel.Unaware, _meter.Level);

            _meter.Tick(0.05f, true, 1f); // 0.3
            Assert.AreEqual(AlertLevel.Suspicious, _meter.Level);
        }

        [Test]
        public void BecomesAlertedOnlyWhenFull()
        {
            _meter.Tick(0.45f, true, 1f); // 0.9
            Assert.AreEqual(AlertLevel.Suspicious, _meter.Level);

            _meter.Tick(0.1f, true, 1f); // 1.0
            Assert.AreEqual(AlertLevel.Alerted, _meter.Level);
        }

        [Test]
        public void StaysAlertedUntilBelowExitThreshold()
        {
            _meter.Tick(1f, true, 1f); // 1.0, Alerted
            _meter.Tick(1f, false, 0f); // 0.75: below full but above exit
            Assert.AreEqual(AlertLevel.Alerted, _meter.Level);

            _meter.Tick(1f, false, 0f); // 0.5: below exit
            Assert.AreEqual(AlertLevel.Suspicious, _meter.Level);
        }

        [Test]
        public void SuspiciousOnTheWayUpDoesNotUseAlertedExit()
        {
            _meter.Tick(0.35f, true, 1f); // 0.7, never was Alerted
            Assert.AreEqual(AlertLevel.Suspicious, _meter.Level);
        }

        [Test]
        public void DrainsBackToUnaware()
        {
            _meter.Tick(1f, true, 1f);
            _meter.Tick(10f, false, 0f);
            Assert.AreEqual(AlertLevel.Unaware, _meter.Level);
        }

        [Test]
        public void RaisesLevelChangedOncePerChange()
        {
            var levels = new List<AlertLevel>();
            _meter.LevelChanged += levels.Add;

            _meter.Tick(0.15f, true, 1f); // 0.3 Suspicious
            _meter.Tick(0.01f, true, 1f); // still Suspicious, no event
            _meter.Tick(1f, true, 1f); // Alerted
            _meter.Tick(10f, false, 0f); // Unaware (skips Suspicious in one big step)

            CollectionAssert.AreEqual(
                new[] { AlertLevel.Suspicious, AlertLevel.Alerted, AlertLevel.Unaware }, levels);
        }

        [Test]
        public void ResetEmptiesMeterAndRaisesUnaware()
        {
            _meter.Tick(1f, true, 1f);
            AlertLevel? raised = null;
            _meter.LevelChanged += level => raised = level;

            _meter.Reset();

            Assert.AreEqual(0f, _meter.Value);
            Assert.AreEqual(AlertLevel.Unaware, _meter.Level);
            Assert.AreEqual(AlertLevel.Unaware, raised);
        }

        [Test]
        public void LowerVisibilityFillsSlower()
        {
            _meter.Tick(0.1f, true, 1f, 0.5f);
            Assert.AreEqual(0.1f, _meter.Value, Tolerance);
        }

        [Test]
        public void VisibilityDoesNotChangeDraining()
        {
            _meter.Tick(0.2f, true, 1f); // 0.4
            _meter.Tick(1f, false, 0f, 0.5f); // drains at the normal rate: 0.15
            Assert.AreEqual(0.15f, _meter.Value, Tolerance);
        }

        [Test]
        public void ZeroDeltaTimeChangesNothing()
        {
            _meter.Tick(0f, true, 1f);
            Assert.AreEqual(0f, _meter.Value);
        }
    }
}
