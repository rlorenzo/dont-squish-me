using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using System.Collections;
using DSM.Core;
using DSM.Gameplay;

namespace DSM.Tests
{
    public class PlayModeTests
    {
        private GameObject flyObject;
        private GameObject crumbObject;

        [UnitySetUp]
        public IEnumerator Setup()
        {
            flyObject = new GameObject("TestFly");
            flyObject.layer = LayerMask.NameToLayer("Fly");

            crumbObject = new GameObject("TestCrumb");
            crumbObject.layer = LayerMask.NameToLayer("Interactables");

            yield return null;
        }

        [UnityTearDown]
        public IEnumerator Teardown()
        {
            if (flyObject != null) Object.Destroy(flyObject);
            if (crumbObject != null) Object.Destroy(crumbObject);

            // Clean up singletons
            var roleManager = Object.FindFirstObjectByType<RoleManager>();
            if (roleManager != null) Object.Destroy(roleManager.gameObject);

            var matchManager = Object.FindFirstObjectByType<MatchManager>();
            if (matchManager != null) Object.Destroy(matchManager.gameObject);

            yield return null;
        }

        [UnityTest]
        public IEnumerator FlyFlightSystem_StaminaDrain_ReducesOverTime()
        {
            // Arrange
            var rb = flyObject.AddComponent<Rigidbody>();
            rb.useGravity = false;
            var flightSystem = flyObject.AddComponent<FlyFlightSystem>();

            yield return null; // Wait for Start

            float initialStamina = flightSystem.CurrentStamina;

            // Act - Simulate flying for a short time
            for (int i = 0; i < 10; i++)
            {
                flightSystem.HandleFlight(Vector2.up, Vector2.zero);
                yield return new WaitForFixedUpdate();
            }

            // Assert
            Assert.Less(flightSystem.CurrentStamina, initialStamina);
        }

        [UnityTest]
        public IEnumerator SprayTool_StartSpraying_DrainsPressure()
        {
            // Arrange
            var sprayObject = new GameObject("TestSpray");
            var spray = sprayObject.AddComponent<SprayTool>();

            yield return null;

            float initialPressure = spray.CurrentPressure;

            // Act
            spray.StartSpraying();
            yield return new WaitForSeconds(0.5f);
            spray.StopSpraying();

            // Assert
            Assert.Less(spray.CurrentPressure, initialPressure);

            Object.Destroy(sprayObject);
        }

        [UnityTest]
        public IEnumerator Health_DamageOverTime_AccumulatesCorrectly()
        {
            // Arrange
            var health = flyObject.AddComponent<Health>();
            var damageable = flyObject.AddComponent<Damageable>();

            yield return null;

            float initialHealth = health.CurrentHealth;

            // Act - Apply damage multiple times
            for (int i = 0; i < 5; i++)
            {
                damageable.TakeDamage(10f);
                yield return new WaitForSeconds(0.1f);
            }

            // Assert
            float expectedHealth = initialHealth - 50f;
            Assert.AreEqual(expectedHealth, health.CurrentHealth, 0.1f);
        }

        [UnityTest]
        public IEnumerator DetectionSystem_HiddenState_PreventsDetection()
        {
            // Arrange
            var detectionSystem = flyObject.AddComponent<DetectionSystem>();

            yield return null;

            // Act
            detectionSystem.SetHidden(true);
            yield return null;

            // Assert
            Assert.IsFalse(detectionSystem.IsDetected);
            Assert.IsTrue(detectionSystem.IsHidden);
        }

        [UnityTest]
        public IEnumerator SwatterTool_Cooldown_PreventsRapidSwings()
        {
            // Arrange
            var swatterObject = new GameObject("TestSwatter");
            var rb = swatterObject.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            var swatter = swatterObject.AddComponent<SwatterTool>();

            yield return null;

            // Act
            swatter.Swing();
            bool canSwingImmediately = swatter.CanSwing;

            yield return new WaitForSeconds(0.6f);
            bool canSwingAfterCooldown = swatter.CanSwing;

            // Assert
            Assert.IsFalse(canSwingImmediately);
            Assert.IsTrue(canSwingAfterCooldown);

            Object.Destroy(swatterObject);
        }
    }
}
