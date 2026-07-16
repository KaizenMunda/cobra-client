using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Cobra.UI;

namespace Cobra.Gameplay
{
    /// <summary>
    /// Controls the game screen state and UI updates
    /// </summary>
    public class GameController : ScreenBase
    {
        [SerializeField] private TextMeshProUGUI roundLabel;
        [SerializeField] private TextMeshProUGUI timerLabel;
        [SerializeField] private TextMeshProUGUI statusLabel;
        [SerializeField] private RectTransform opponentRing;
        [SerializeField] private RectTransform handContainer;
        [SerializeField] private TextMeshProUGUI handCountLabel;
        [SerializeField] private Button declareButton;
        [SerializeField] private Button discardButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private ScreenRouter router;

        private float turnTimeRemaining = 120f; // 2 minutes per turn
        private float turnTimeMax = 120f;
        private bool isPlayerTurn = false;
        private int handCardCount = 7;

        private void OnEnable()
        {
            // Wire up button listeners
            if (declareButton != null)
                declareButton.onClick.AddListener(OnDeclareClicked);
            if (discardButton != null)
                discardButton.onClick.AddListener(OnDiscardClicked);
            if (closeButton != null)
                closeButton.onClick.AddListener(OnCloseClicked);
        }

        private void OnDisable()
        {
            // Clean up listeners
            if (declareButton != null)
                declareButton.onClick.RemoveListener(OnDeclareClicked);
            if (discardButton != null)
                discardButton.onClick.RemoveListener(OnDiscardClicked);
            if (closeButton != null)
                closeButton.onClick.RemoveListener(OnCloseClicked);
        }

        private void Update()
        {
            if (isPlayerTurn)
            {
                UpdateTimer();
            }
        }

        /// <summary>
        /// Update turn timer and handle timeout
        /// </summary>
        private void UpdateTimer()
        {
            turnTimeRemaining -= Time.deltaTime;

            if (turnTimeRemaining <= 0)
            {
                turnTimeRemaining = 0;
                isPlayerTurn = false;
                HandleTurnTimeout();
            }

            UpdateTimerDisplay();
        }

        /// <summary>
        /// Update timer display with color change at <10s
        /// </summary>
        private void UpdateTimerDisplay()
        {
            int minutes = Mathf.FloorToInt(turnTimeRemaining / 60f);
            int seconds = Mathf.FloorToInt(turnTimeRemaining % 60f);

            if (timerLabel != null)
            {
                timerLabel.text = $"{minutes:00}:{seconds:00}";

                // Change color to red/amber when time is running out
                if (turnTimeRemaining < 10f)
                {
                    timerLabel.color = new Color(1f, 0.5f, 0f); // Amber
                }
                else
                {
                    timerLabel.color = Color.white; // Ivory
                }
            }
        }

        /// <summary>
        /// Update all UI elements based on game state
        /// </summary>
        public void UpdateGameState()
        {
            // Update round label
            if (roundLabel != null)
            {
                roundLabel.text = "ROUND 3 · CLASSIC";
            }

            // Update hand count
            UpdateHandDisplay();

            // Update opponent ring
            UpdateOpponentDisplay();

            // Update status line
            UpdateStatusLine();

            // Update button states
            UpdateButtonStates();
        }

        /// <summary>
        /// Update player hand display
        /// </summary>
        private void UpdateHandDisplay()
        {
            if (handCountLabel != null)
            {
                handCountLabel.text = $"HAND {handCardCount}";
            }

            // Check if hand <= 10 for declare button glow
            if (declareButton != null && handCardCount <= 10)
            {
                // Add glow effect to declare button
                AddButtonGlow(declareButton);
            }
        }

        /// <summary>
        /// Update opponent information display
        /// </summary>
        private void UpdateOpponentDisplay()
        {
            // This would normally bind to NetworkManager opponent state
            // For now, it's a placeholder
            if (opponentRing != null)
            {
                // Update opponent avatars, names, point counts
            }
        }

        /// <summary>
        /// Update status line showing whose turn it is
        /// </summary>
        private void UpdateStatusLine()
        {
            if (statusLabel != null)
            {
                if (isPlayerTurn)
                {
                    statusLabel.text = "Your turn — discard";
                    PulseStatusLine();
                }
                else
                {
                    statusLabel.text = "Waiting for players...";
                }
            }
        }

        /// <summary>
        /// Add pulsing animation to status line
        /// </summary>
        private void PulseStatusLine()
        {
            if (statusLabel != null)
            {
                MotionTokens.Pulse(statusLabel, 0.7f, 1.0f, 1.1f).Play();
            }
        }

        /// <summary>
        /// Update button enabled/disabled states based on game state
        /// </summary>
        private void UpdateButtonStates()
        {
            if (declareButton != null)
            {
                // Declare button only enabled when hand <= 10
                declareButton.interactable = handCardCount <= 10;
            }

            if (discardButton != null)
            {
                // Discard button only enabled on player's turn
                discardButton.interactable = isPlayerTurn;
            }
        }

        /// <summary>
        /// Add glow effect to a button
        /// </summary>
        private void AddButtonGlow(Button button)
        {
            var image = button.GetComponent<Image>();
            if (image != null)
            {
                // Apply glow through CanvasGroup or outline
                image.color = new Color(1f, 0f, 0f, 0.9f); // Red tint for declare button
            }
        }

        /// <summary>
        /// Handle turn timeout
        /// </summary>
        private void HandleTurnTimeout()
        {
            if (statusLabel != null)
            {
                statusLabel.text = "Time's up!";
            }

            // Auto-discard or pass turn
            // This would normally communicate with GameManager
        }

        /// <summary>
        /// Called when DECLARE COBRA button is clicked
        /// </summary>
        private void OnDeclareClicked()
        {
            // Navigate to declare screen
            if (router != null)
                router.Go(Route.Declare);
        }

        /// <summary>
        /// Called when discard button is clicked
        /// </summary>
        private void OnDiscardClicked()
        {
            // Handle card discard
            // This would normally animate the selected card to discard pile
            // and communicate with network manager
        }

        /// <summary>
        /// Called when close/exit button is clicked
        /// </summary>
        private void OnCloseClicked()
        {
            // Return to home screen
            if (router != null)
                router.Go(Route.Home);
        }

        /// <summary>
        /// Start a turn for the player
        /// </summary>
        public void StartPlayerTurn()
        {
            isPlayerTurn = true;
            turnTimeRemaining = turnTimeMax;
            UpdateStatusLine();
        }

        /// <summary>
        /// End the player's turn
        /// </summary>
        public void EndPlayerTurn()
        {
            isPlayerTurn = false;
            UpdateStatusLine();
        }

        /// <summary>
        /// Update hand card count (when card is drawn or discarded)
        /// </summary>
        public void UpdateHandCount(int newCount)
        {
            handCardCount = newCount;
            UpdateHandDisplay();
        }
    }
}
