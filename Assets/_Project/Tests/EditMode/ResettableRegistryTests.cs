using EyesOfTheState.Core;
using NUnit.Framework;

namespace EyesOfTheState.Tests
{
    public sealed class ResettableRegistryTests
    {
        private sealed class FakeResettable : IResettable
        {
            public int Saves;
            public int Resets;

            public void SaveState() => Saves++;
            public void ResetState() => Resets++;
        }

        /// <summary>Unregisters itself while being reset (like an object disabled by a reset).</summary>
        private sealed class SelfRemovingResettable : IResettable
        {
            public int Resets;

            public void SaveState() { }

            public void ResetState()
            {
                Resets++;
                ResettableRegistry.Unregister(this);
            }
        }

        [SetUp]
        public void SetUp() => ResettableRegistry.Clear();

        [TearDown]
        public void TearDown() => ResettableRegistry.Clear();

        [Test]
        public void SaveAllAndResetAllReachEveryRegisteredObject()
        {
            var a = new FakeResettable();
            var b = new FakeResettable();
            ResettableRegistry.Register(a);
            ResettableRegistry.Register(b);

            ResettableRegistry.SaveAll();
            ResettableRegistry.ResetAll();

            Assert.AreEqual(1, a.Saves);
            Assert.AreEqual(1, a.Resets);
            Assert.AreEqual(1, b.Saves);
            Assert.AreEqual(1, b.Resets);
        }

        [Test]
        public void RegisteringTwiceCountsOnce()
        {
            var a = new FakeResettable();
            ResettableRegistry.Register(a);
            ResettableRegistry.Register(a);

            ResettableRegistry.ResetAll();

            Assert.AreEqual(1, ResettableRegistry.Count);
            Assert.AreEqual(1, a.Resets);
        }

        [Test]
        public void UnregisteredObjectIsNotReset()
        {
            var a = new FakeResettable();
            ResettableRegistry.Register(a);
            ResettableRegistry.Unregister(a);

            ResettableRegistry.ResetAll();

            Assert.AreEqual(0, ResettableRegistry.Count);
            Assert.AreEqual(0, a.Resets);
        }

        [Test]
        public void UnregisteringDuringResetDoesNotSkipOthers()
        {
            var leaving = new SelfRemovingResettable();
            var other = new FakeResettable();
            ResettableRegistry.Register(leaving);
            ResettableRegistry.Register(other);

            Assert.DoesNotThrow(ResettableRegistry.ResetAll);

            Assert.AreEqual(1, leaving.Resets);
            Assert.AreEqual(1, other.Resets);
            Assert.AreEqual(1, ResettableRegistry.Count);
        }

        [Test]
        public void ClearForgetsEverything()
        {
            ResettableRegistry.Register(new FakeResettable());
            ResettableRegistry.Clear();

            Assert.AreEqual(0, ResettableRegistry.Count);
        }
    }
}
