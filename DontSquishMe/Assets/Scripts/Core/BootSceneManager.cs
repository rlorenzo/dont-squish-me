using UnityEngine;
using UnityEngine.SceneManagement;
using DSM.XR;
using DSM.Networking;
using System.Collections;

namespace DSM.Core
{
    public class BootSceneManager : MonoBehaviour
    {
        [Header("Managers")]
        [SerializeField] private GameObject roleManagerPrefab;
        [SerializeField] private GameObject matchManagerPrefab;
        [SerializeField] private GameObject xrBootstrapPrefab;
        [SerializeField] private GameObject networkLobbyPrefab;
        [SerializeField] private GameObject audioManagerPrefab;

        [Header("Settings")]
        [SerializeField] private bool autoInitialize = true;
        [SerializeField] private float initDelay = 0.5f;

        private void Start()
        {
            if (autoInitialize)
            {
                StartCoroutine(InitializeGameSystems());
            }
        }

        private IEnumerator InitializeGameSystems()
        {
            Debug.Log("[BootSceneManager] Initializing game systems...");

            // Create core managers if they don't exist
            EnsureManagerExists<RoleManager>(roleManagerPrefab);
            EnsureManagerExists<MatchManager>(matchManagerPrefab);
            EnsureManagerExists<XRSetupBootstrap>(xrBootstrapPrefab);
            EnsureManagerExists<NetworkLobby>(networkLobbyPrefab);
            EnsureManagerExists<DSM.Audio.AudioManager>(audioManagerPrefab);

            yield return new WaitForSeconds(initDelay);

            // Wait for XR initialization
            if (XRSetupBootstrap.Instance != null)
            {
                while (!XRSetupBootstrap.Instance.InitializationComplete)
                {
                    yield return null;
                }
            }

            Debug.Log("[BootSceneManager] All systems initialized");

            // Set game state to lobby
            if (MatchManager.Instance != null)
            {
                MatchManager.Instance.SetGameState(GameState.Lobby);
            }
        }

        private void EnsureManagerExists<T>(GameObject prefab) where T : MonoBehaviour
        {
            if (FindFirstObjectByType<T>() == null)
            {
                if (prefab != null)
                {
                    Instantiate(prefab);
                }
                else
                {
                    var go = new GameObject(typeof(T).Name);
                    go.AddComponent<T>();
                }
                Debug.Log($"[BootSceneManager] Created {typeof(T).Name}");
            }
        }

        public void LoadMatchScene()
        {
            MatchManager.Instance?.StartMatch();
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
