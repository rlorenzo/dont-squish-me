using UnityEngine;
using DSM.Core;

namespace DSM.Core
{
    public class RoundTimer : MonoBehaviour
    {
        [SerializeField] private float roundDuration = 180f;

        private float timeRemaining;
        private bool isRunning;

        public float TimeRemaining => timeRemaining;
        public float RoundDuration => roundDuration;
        public bool IsRunning => isRunning;

        private void Start()
        {
            if (MatchManager.Instance != null && MatchManager.Instance.Config != null)
            {
                roundDuration = MatchManager.Instance.Config.roundDuration;
            }

            GameEvents.OnMatchStarted += StartTimer;
            GameEvents.OnMatchPaused += PauseTimer;
            GameEvents.OnMatchResumed += ResumeTimer;
            GameEvents.OnRoundEnded += OnRoundEnded;
        }

        private void OnDestroy()
        {
            GameEvents.OnMatchStarted -= StartTimer;
            GameEvents.OnMatchPaused -= PauseTimer;
            GameEvents.OnMatchResumed -= ResumeTimer;
            GameEvents.OnRoundEnded -= OnRoundEnded;
        }

        private void Update()
        {
            if (!isRunning) return;

            timeRemaining -= Time.deltaTime;
            GameEvents.RaiseTimerUpdated(timeRemaining);

            if (timeRemaining <= 0)
            {
                timeRemaining = 0;
                StopTimer();
            }
        }

        public void StartTimer()
        {
            timeRemaining = roundDuration;
            isRunning = true;
            Debug.Log($"[RoundTimer] Timer started: {roundDuration}s");
        }

        public void StopTimer()
        {
            isRunning = false;
            Debug.Log("[RoundTimer] Timer stopped");
        }

        public void PauseTimer()
        {
            isRunning = false;
        }

        public void ResumeTimer()
        {
            if (MatchManager.Instance?.CurrentState == GameState.Playing)
            {
                isRunning = true;
            }
        }

        private void OnRoundEnded(WinCondition condition)
        {
            StopTimer();
        }

        public string GetFormattedTime()
        {
            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.FloorToInt(timeRemaining % 60f);
            return $"{minutes:00}:{seconds:00}";
        }
    }
}
