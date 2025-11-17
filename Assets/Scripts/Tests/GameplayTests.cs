using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using System.Collections;
using DSM.Core;
using DSM.Gameplay;

namespace DSM.Tests
{
    public class GameplayTests
    {
        private GameObject testObject;

        [SetUp]
        public void Setup()
        {
            testObject = new GameObject("TestObject");
        }

        [TearDown]
        public void Teardown()
        {
            if (testObject != null)
            {
                Object.DestroyImmediate(testObject);
            }
        }

        [Test]
        public void Health_TakeDamage_ReducesHealth()
        {
            // Arrange
            var health = testObject.AddComponent<Health>();
            float initialHealth = health.CurrentHealth;

            // Act
            health.TakeDamage(25f);

            // Assert
            Assert.Less(health.CurrentHealth, initialHealth);
            Assert.AreEqual(75f, health.CurrentHealth, 0.01f);
        }

        [Test]
        public void Health_TakeFatalDamage_TriggersDeathEvent()
        {
            // Arrange
            var health = testObject.AddComponent<Health>();
            bool deathTriggered = false;
            health.OnDeath += () => deathTriggered = true;

            // Act
            health.TakeDamage(150f);

            // Assert
            Assert.IsTrue(deathTriggered);
            Assert.IsTrue(health.IsDead);
        }

        [Test]
        public void Health_Invulnerable_NoDamage()
        {
            // Arrange
            var health = testObject.AddComponent<Health>();
            health.SetInvulnerable(true);
            float initialHealth = health.CurrentHealth;

            // Act
            health.TakeDamage(50f);

            // Assert
            Assert.AreEqual(initialHealth, health.CurrentHealth);
        }

        [Test]
        public void Health_Heal_IncreasesHealth()
        {
            // Arrange
            var health = testObject.AddComponent<Health>();
            health.TakeDamage(50f);
            float damagedHealth = health.CurrentHealth;

            // Act
            health.Heal(25f);

            // Assert
            Assert.Greater(health.CurrentHealth, damagedHealth);
        }

        [Test]
        public void Health_CannotHealPastMax()
        {
            // Arrange
            var health = testObject.AddComponent<Health>();
            float maxHealth = health.MaxHealth;

            // Act
            health.Heal(50f);

            // Assert
            Assert.AreEqual(maxHealth, health.CurrentHealth);
        }

        [Test]
        public void RoleManager_SelectRole_SetsLocalRole()
        {
            // Arrange
            var roleManager = testObject.AddComponent<RoleManager>();

            // Act
            roleManager.SelectRole(PlayerRole.Fly);

            // Assert
            Assert.AreEqual(PlayerRole.Fly, roleManager.LocalPlayerRole);
        }

        [Test]
        public void RoleManager_GetOppositeRole_ReturnsCorrectRole()
        {
            // Arrange
            var roleManager = testObject.AddComponent<RoleManager>();
            roleManager.SelectRole(PlayerRole.Human);

            // Act
            var oppositeRole = roleManager.GetOppositeRole();

            // Assert
            Assert.AreEqual(PlayerRole.Fly, oppositeRole);
        }

        [Test]
        public void RoleManager_ResetRole_ClearsRole()
        {
            // Arrange
            var roleManager = testObject.AddComponent<RoleManager>();
            roleManager.SelectRole(PlayerRole.Human);

            // Act
            roleManager.ResetRole();

            // Assert
            Assert.AreEqual(PlayerRole.None, roleManager.LocalPlayerRole);
        }
    }

    public class RoundTimerTests
    {
        private GameObject testObject;

        [SetUp]
        public void Setup()
        {
            testObject = new GameObject("TestObject");
        }

        [TearDown]
        public void Teardown()
        {
            if (testObject != null)
            {
                Object.DestroyImmediate(testObject);
            }
        }

        [Test]
        public void RoundTimer_FormattedTime_ReturnsCorrectFormat()
        {
            // Arrange
            var timer = testObject.AddComponent<RoundTimer>();

            // Use reflection to set the time
            var field = typeof(RoundTimer).GetField("timeRemaining",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            field.SetValue(timer, 125f); // 2:05

            // Act
            string formatted = timer.GetFormattedTime();

            // Assert
            Assert.AreEqual("02:05", formatted);
        }

        [Test]
        public void RoundTimer_GetFormattedTime_HandlesZero()
        {
            // Arrange
            var timer = testObject.AddComponent<RoundTimer>();
            var field = typeof(RoundTimer).GetField("timeRemaining",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            field.SetValue(timer, 0f);

            // Act
            string formatted = timer.GetFormattedTime();

            // Assert
            Assert.AreEqual("00:00", formatted);
        }
    }

    public class WinConditionTests
    {
        [Test]
        public void WinCondition_HumanKilledFly_IsValidCondition()
        {
            // Assert
            Assert.AreEqual(1, (int)WinCondition.HumanKilledFly);
        }

        [Test]
        public void WinCondition_FlyTimeSurvival_IsValidCondition()
        {
            // Assert
            Assert.AreEqual(2, (int)WinCondition.FlyTimeSurvival);
        }

        [Test]
        public void WinCondition_FlyCrumbCollection_IsValidCondition()
        {
            // Assert
            Assert.AreEqual(3, (int)WinCondition.FlyCrumbCollection);
        }
    }
}
