using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DSM.Core;

namespace DSM.UI
{
    public class PauseMenu : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private TextMeshProUGUI pauseTitle;

        private bool isPaused;

        private void Start()
        {
            SetupButtons();
            HidePauseMenu();

            GameEvents.OnMatchPaused += ShowPauseMenu;
            GameEvents.OnMatchResumed += HidePauseMenu;
        }

        private void OnDestroy()
        {
            GameEvents.OnMatchPaused -= ShowPauseMenu;
            GameEvents.OnMatchResumed -= HidePauseMenu;
        }

        private void Update()
        {
            // Check for pause input (Escape or Menu button)
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.JoystickButton7))
            {
                TogglePause();
            }
        }

        private void SetupButtons()
        {
            if (resumeButton != null)
            {
                resumeButton.onClick.AddListener(Resume);
            }

            if (restartButton != null)
            {
                restartButton.onClick.AddListener(Restart);
            }

            if (quitButton != null)
            {
                quitButton.onClick.AddListener(QuitToLobby);
            }
        }

        public void TogglePause()
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }

        private void Pause()
        {
            isPaused = true;
            MatchManager.Instance?.PauseMatch();
        }

        private void Resume()
        {
            isPaused = false;
            MatchManager.Instance?.ResumeMatch();
        }

        private void Restart()
        {
            isPaused = false;
            MatchManager.Instance?.RestartMatch();
        }

        private void QuitToLobby()
        {
            isPaused = false;
            MatchManager.Instance?.QuitToLobby();
        }

        private void ShowPauseMenu()
        {
            if (pausePanel != null)
            {
                pausePanel.SetActive(true);
            }
        }

        private void HidePauseMenu()
        {
            if (pausePanel != null)
            {
                pausePanel.SetActive(false);
            }
        }
    }
}
