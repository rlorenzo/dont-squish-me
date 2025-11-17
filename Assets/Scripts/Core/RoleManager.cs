using UnityEngine;
using DSM.Core;

namespace DSM.Core
{
    public class RoleManager : MonoBehaviour
    {
        public static RoleManager Instance { get; private set; }

        [SerializeField] private PlayerRole localPlayerRole = PlayerRole.None;

        public PlayerRole LocalPlayerRole => localPlayerRole;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void SelectRole(PlayerRole role)
        {
            if (localPlayerRole != PlayerRole.None)
            {
                Debug.LogWarning($"[RoleManager] Role already selected: {localPlayerRole}");
                return;
            }

            localPlayerRole = role;
            Debug.Log($"[RoleManager] Local player selected role: {role}");
            GameEvents.RaiseRoleSelected(role);
        }

        public void ResetRole()
        {
            localPlayerRole = PlayerRole.None;
            Debug.Log("[RoleManager] Role reset");
        }

        public bool IsRoleAvailable(PlayerRole role)
        {
            // In a networked game, this would check if the role is taken
            // For POC, we'll allow any role selection
            return role != PlayerRole.None;
        }

        public PlayerRole GetOppositeRole()
        {
            return localPlayerRole switch
            {
                PlayerRole.Human => PlayerRole.Fly,
                PlayerRole.Fly => PlayerRole.Human,
                _ => PlayerRole.None
            };
        }
    }
}
