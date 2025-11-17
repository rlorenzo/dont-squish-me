using UnityEngine;

namespace DSM.Core
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "DSM/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [Header("Round Settings")]
        public float roundDuration = 180f;
        public int crumbsToWin = 5;
        public int totalCrumbsInLevel = 10;

        [Header("Fly Settings")]
        public float flyMaxHealth = 100f;
        public float flyMoveSpeed = 2f;
        public float flyFlightSpeed = 3f;
        public float flyDashSpeed = 8f;
        public float flyDashDuration = 0.3f;
        public float flyDashCooldown = 3f;
        public float flyStaminaMax = 100f;
        public float flyStaminaDrainRate = 20f;
        public float flyStaminaRegenRate = 15f;
        public float flyLandStaminaBonus = 10f;
        public float flyColliderRadius = 0.05f;
        public float flyScale = 0.02f;
        public float flySnapTurnAngle = 45f;

        [Header("Human Settings")]
        public float humanDashSpeed = 4f;
        public float humanDashDuration = 0.2f;
        public float humanDashCooldown = 1f;

        [Header("Swatter Settings")]
        public float swatterDamage = 60f;
        public float swatterCooldown = 0.5f;
        public float swatterSwingForce = 10f;
        public float swatterHitRadius = 0.15f;

        [Header("Spray Settings")]
        public float sprayDamagePerSecond = 25f;
        public float spraySlowMultiplier = 0.5f;
        public float sprayMaxPressure = 100f;
        public float sprayDrainRate = 20f;
        public float sprayRechargeRate = 10f;
        public float sprayConeAngle = 30f;
        public float sprayRange = 2f;

        [Header("Detection Settings")]
        public float humanHearingRange = 5f;
        public float flyBuzzRadius = 3f;
        public float humanVisionAngle = 120f;
        public float humanVisionRange = 10f;

        [Header("Audio Settings")]
        public float flyBuzzMinPitch = 0.8f;
        public float flyBuzzMaxPitch = 1.2f;
        public float humanFootstepInterval = 0.5f;
    }
}
