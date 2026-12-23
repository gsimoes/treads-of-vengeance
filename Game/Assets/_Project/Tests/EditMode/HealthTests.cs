using NUnit.Framework;
using ThreadsOfVengeance.Core;
using UnityEngine;

namespace ThreadsOfVengeance.Tests
{
    public sealed class HealthTests
    {
        private GameObject owner;
        private Health health;

        [SetUp]
        public void SetUp()
        {
            owner = new GameObject("Health test");
            health = owner.AddComponent<Health>();
            health.Fill(100f);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(owner);

        [Test]
        public void StopsAtZeroAndReportsWhatWasLost()
        {
            Assert.AreEqual(70f, health.Damage(70f));
            Assert.AreEqual(30f, health.Damage(70f));
            Assert.IsTrue(health.Dead);
        }

        [Test]
        public void HealingStopsAtTheTop()
        {
            health.Damage(10f);
            Assert.AreEqual(10f, health.Heal(25f));
            Assert.AreEqual(100f, health.Current);
        }

        [Test]
        public void TheDeadCannotBeHealed()
        {
            health.Damage(100f);
            Assert.AreEqual(0f, health.Heal(50f));
            Assert.IsTrue(health.Dead);
        }
    }
}
