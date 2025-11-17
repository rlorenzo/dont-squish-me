using UnityEngine;
using UnityEngine.XR.Management;
using System.Collections;
using DSM.Core;

namespace DSM.XR
{
    public class XRSetupBootstrap : MonoBehaviour
    {
        [SerializeField] private bool autoInitializeXR = true;
        [SerializeField] private float xrInitTimeout = 10f;
        [SerializeField] private GameObject desktopFallbackRig;
        [SerializeField] private GameObject xrOriginRig;

        public bool IsXRActive { get; private set; }
        public bool InitializationComplete { get; private set; }

        public static XRSetupBootstrap Instance { get; private set; }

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

        private void Start()
        {
            if (autoInitializeXR)
            {
                StartCoroutine(InitializeXRCoroutine());
            }
        }

        private IEnumerator InitializeXRCoroutine()
        {
            Debug.Log("[XR] Starting XR initialization...");

            if (XRGeneralSettings.Instance == null)
            {
                Debug.LogWarning("[XR] XRGeneralSettings not found. Falling back to desktop mode.");
                EnableDesktopMode();
                yield break;
            }

            var xrManager = XRGeneralSettings.Instance.Manager;
            if (xrManager == null)
            {
                Debug.LogWarning("[XR] XR Manager not found. Falling back to desktop mode.");
                EnableDesktopMode();
                yield break;
            }

            if (!xrManager.isInitializationComplete)
            {
                yield return xrManager.InitializeLoader();
            }

            float elapsedTime = 0f;
            while (!xrManager.isInitializationComplete && elapsedTime < xrInitTimeout)
            {
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            if (xrManager.activeLoader == null)
            {
                Debug.LogWarning("[XR] No XR loader found. Falling back to desktop mode.");
                EnableDesktopMode();
                yield break;
            }

            xrManager.StartSubsystems();
            IsXRActive = true;
            EnableXRMode();

            Debug.Log($"[XR] XR initialized successfully with {xrManager.activeLoader.name}");
        }

        private void EnableXRMode()
        {
            if (xrOriginRig != null)
            {
                xrOriginRig.SetActive(true);
            }

            if (desktopFallbackRig != null)
            {
                desktopFallbackRig.SetActive(false);
            }

            InitializationComplete = true;
            Debug.Log("[XR] XR mode enabled");
        }

        private void EnableDesktopMode()
        {
            IsXRActive = false;

            if (desktopFallbackRig != null)
            {
                desktopFallbackRig.SetActive(true);
            }

            if (xrOriginRig != null)
            {
                xrOriginRig.SetActive(false);
            }

            InitializationComplete = true;
            Debug.Log("[XR] Desktop fallback mode enabled");
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void OnApplicationQuit()
        {
            if (XRGeneralSettings.Instance != null && XRGeneralSettings.Instance.Manager != null)
            {
                XRGeneralSettings.Instance.Manager.StopSubsystems();
                XRGeneralSettings.Instance.Manager.DeinitializeLoader();
            }
        }

        public void ForceDesktopMode()
        {
            if (XRGeneralSettings.Instance != null && XRGeneralSettings.Instance.Manager != null)
            {
                XRGeneralSettings.Instance.Manager.StopSubsystems();
            }
            EnableDesktopMode();
        }

        public void ValidateXRConfiguration()
        {
            Debug.Log("[XR] Validating XR configuration...");

            if (XRGeneralSettings.Instance == null)
            {
                Debug.LogError("[XR] XRGeneralSettings is missing!");
                return;
            }

            var manager = XRGeneralSettings.Instance.Manager;
            if (manager == null)
            {
                Debug.LogError("[XR] XR Manager is missing!");
                return;
            }

            Debug.Log($"[XR] Active Loader: {manager.activeLoader?.name ?? "None"}");
            Debug.Log($"[XR] Initialization Complete: {manager.isInitializationComplete}");
        }
    }
}
