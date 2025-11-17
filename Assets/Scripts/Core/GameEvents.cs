using System;
using UnityEngine;

namespace DSM.Core
{
    public static class GameEvents
    {
        public static event Action<PlayerRole> OnRoleSelected;
        public static event Action<GameState> OnGameStateChanged;
        public static event Action<WinCondition> OnRoundEnded;
        public static event Action<float> OnTimerUpdated;
        public static event Action<int, int> OnCrumbsCollected;
        public static event Action<float> OnFlyHealthChanged;
        public static event Action OnFlyDied;
        public static event Action OnMatchStarted;
        public static event Action OnMatchPaused;
        public static event Action OnMatchResumed;

        public static void RaiseRoleSelected(PlayerRole role) => OnRoleSelected?.Invoke(role);
        public static void RaiseGameStateChanged(GameState state) => OnGameStateChanged?.Invoke(state);
        public static void RaiseRoundEnded(WinCondition condition) => OnRoundEnded?.Invoke(condition);
        public static void RaiseTimerUpdated(float timeRemaining) => OnTimerUpdated?.Invoke(timeRemaining);
        public static void RaiseCrumbsCollected(int current, int total) => OnCrumbsCollected?.Invoke(current, total);
        public static void RaiseFlyHealthChanged(float healthPercent) => OnFlyHealthChanged?.Invoke(healthPercent);
        public static void RaiseFlyDied() => OnFlyDied?.Invoke();
        public static void RaiseMatchStarted() => OnMatchStarted?.Invoke();
        public static void RaiseMatchPaused() => OnMatchPaused?.Invoke();
        public static void RaiseMatchResumed() => OnMatchResumed?.Invoke();
    }
}
