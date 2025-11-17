using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DSM.Core;

namespace DSM.UI
{
    public class RoundEndUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject endPanel;
        [SerializeField] private TextMeshProUGUI winnerText;
        [SerializeField] private TextMeshProUGUI conditionText;
        [SerializeField] private Button rematchButton;
        [SerializeField] private Button lobbyButton;

        private void Start()
        {
            SetupButtons();
            HideEndPanel();

            GameEvents.OnRoundEnded += ShowEndPanel;
        }

        private void OnDestroy()
        {
            GameEvents.OnRoundEnded -= ShowEndPanel;
        }

        private void SetupButtons()
        {
            if (rematchButton != null)
            {
                rematchButton.onClick.AddListener(Rematch);
            }

            if (lobbyButton != null)
            {
                lobbyButton.onClick.AddListener(GoToLobby);
            }
        }

        private void ShowEndPanel(WinCondition condition)
        {
            if (endPanel != null)
            {
                endPanel.SetActive(true);
            }

            UpdateWinnerDisplay(condition);
        }

        private void HideEndPanel()
        {
            if (endPanel != null)
            {
                endPanel.SetActive(false);
            }
        }

        private void UpdateWinnerDisplay(WinCondition condition)
        {
            string winner = "";
            string conditionMessage = "";

            switch (condition)
            {
                case WinCondition.HumanKilledFly:
                    winner = "HUMAN WINS!";
                    conditionMessage = "The fly has been squished!";
                    break;
                case WinCondition.FlyTimeSurvival:
                    winner = "FLY WINS!";
                    conditionMessage = "Survived until time ran out!";
                    break;
                case WinCondition.FlyCrumbCollection:
                    winner = "FLY WINS!";
                    conditionMessage = "All crumbs collected and returned to nest!";
                    break;
                default:
                    winner = "DRAW";
                    conditionMessage = "No winner determined";
                    break;
            }

            if (winnerText != null)
            {
                winnerText.text = winner;

                // Color based on winner
                if (condition == WinCondition.HumanKilledFly)
                {
                    winnerText.color = Color.red;
                }
                else
                {
                    winnerText.color = Color.green;
                }
            }

            if (conditionText != null)
            {
                conditionText.text = conditionMessage;
            }
        }

        private void Rematch()
        {
            HideEndPanel();
            MatchManager.Instance?.RestartMatch();
        }

        private void GoToLobby()
        {
            HideEndPanel();
            MatchManager.Instance?.QuitToLobby();
        }
    }
}
