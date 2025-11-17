using UnityEngine;
using UnityEngine.SceneManagement;
using DSM.Core;

namespace DSM.Core
{
    public class MatchManager : MonoBehaviour
    {
        public static MatchManager Instance { get; private set; }

        [SerializeField] private GameConfig gameConfig;
        [SerializeField] private string bootSceneName = "BootScene";
        [SerializeField] private string matchSceneName = "MatchScene";

        private GameState currentState = GameState.Lobby;
        private int collectedCrumbs;
        private bool isPaused;

        public GameState CurrentState => currentState;
        public int CollectedCrumbs => collectedCrumbs;
        public bool IsPaused => isPaused;
        public GameConfig Config => gameConfig;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (gameConfig == null)
            {
                gameConfig = ScriptableObject.CreateInstance<GameConfig>();
            }
        }

        private void Start()
        {
            GameEvents.OnFlyDied += OnFlyDied;
            GameEvents.OnTimerUpdated += OnTimerUpdated;
        }

        private void OnDestroy()
        {
            GameEvents.OnFlyDied -= OnFlyDied;
            GameEvents.OnTimerUpdated -= OnTimerUpdated;
        }

        public void SetGameState(GameState newState)
        {
            if (currentState == newState) return;

            Debug.Log($"[MatchManager] State changed: {currentState} -> {newState}");
            currentState = newState;
            GameEvents.RaiseGameStateChanged(newState);
        }

        public void StartMatch()
        {
            if (RoleManager.Instance.LocalPlayerRole == PlayerRole.None)
            {
                Debug.LogError("[MatchManager] Cannot start match without role selected");
                return;
            }

            collectedCrumbs = 0;
            SetGameState(GameState.Loading);
            SceneManager.LoadScene(matchSceneName);
        }

        public void OnMatchSceneLoaded()
        {
            SetGameState(GameState.Playing);
            GameEvents.RaiseMatchStarted();
            Debug.Log("[MatchManager] Match started!");
        }

        public void CollectCrumb()
        {
            collectedCrumbs++;
            GameEvents.RaiseCrumbsCollected(collectedCrumbs, gameConfig.crumbsToWin);

            Debug.Log($"[MatchManager] Crumb collected: {collectedCrumbs}/{gameConfig.crumbsToWin}");

            if (collectedCrumbs >= gameConfig.crumbsToWin)
            {
                EndRound(WinCondition.FlyCrumbCollection);
            }
        }

        public void EndRound(WinCondition condition)
        {
            if (currentState != GameState.Playing) return;

            SetGameState(GameState.RoundEnd);
            GameEvents.RaiseRoundEnded(condition);

            string winner = condition switch
            {
                WinCondition.HumanKilledFly => "Human",
                WinCondition.FlyTimeSurvival => "Fly (Time Survival)",
                WinCondition.FlyCrumbCollection => "Fly (Crumb Collection)",
                _ => "None"
            };

            Debug.Log($"[MatchManager] Round ended! Winner: {winner}");
        }

        public void PauseMatch()
        {
            if (!isPaused && currentState == GameState.Playing)
            {
                isPaused = true;
                Time.timeScale = 0f;
                GameEvents.RaiseMatchPaused();
            }
        }

        public void ResumeMatch()
        {
            if (isPaused)
            {
                isPaused = false;
                Time.timeScale = 1f;
                GameEvents.RaiseMatchResumed();
            }
        }

        public void RestartMatch()
        {
            ResumeMatch();
            collectedCrumbs = 0;
            SceneManager.LoadScene(matchSceneName);
        }

        public void QuitToLobby()
        {
            ResumeMatch();
            RoleManager.Instance.ResetRole();
            SetGameState(GameState.Lobby);
            SceneManager.LoadScene(bootSceneName);
        }

        private void OnFlyDied()
        {
            EndRound(WinCondition.HumanKilledFly);
        }

        private void OnTimerUpdated(float timeRemaining)
        {
            if (timeRemaining <= 0 && currentState == GameState.Playing)
            {
                EndRound(WinCondition.FlyTimeSurvival);
            }
        }
    }
}
