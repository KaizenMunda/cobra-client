using UnityEngine;
using TMPro;

namespace Cobra.Net
{
    /// <summary>
    /// TestNetworkScene: Simple test UI to verify network connectivity.
    /// Attach this to a GameObject in a test scene and add UI text elements.
    /// </summary>
    public class TestNetworkScene : MonoBehaviour
    {
        [SerializeField] private GameClient gameClient;
        [SerializeField] private NetworkManager networkManager;

        [SerializeField] private TextMeshProUGUI statusText;
        [SerializeField] private TextMeshProUGUI logText;

        private string playerName = "TestPlayer";

        private void OnEnable()
        {
            if (gameClient == null)
                gameClient = FindFirstObjectByType<GameClient>();

            if (networkManager == null)
                networkManager = FindFirstObjectByType<NetworkManager>();

            if (gameClient != null)
            {
                gameClient.OnConnected += OnConnected;
                gameClient.OnDisconnected += OnDisconnected;
            }
        }

        private void OnDisable()
        {
            if (gameClient != null)
            {
                gameClient.OnConnected -= OnConnected;
                gameClient.OnDisconnected -= OnDisconnected;
            }
        }

        private void Update()
        {
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            if (statusText != null)
            {
                statusText.text = gameClient.IsConnected
                    ? "🟢 Connected"
                    : "🔴 Disconnected";
            }
        }

        private void OnConnected()
        {
            Log("✅ Connected to server");
        }

        private void OnDisconnected()
        {
            Log("❌ Disconnected from server");
        }

        // ==================== UI BUTTONS ====================

        public void OnJoinMatchmakingClicked()
        {
            if (!gameClient.IsConnected)
            {
                Log("⚠️ Not connected");
                return;
            }

            networkManager.JoinMatchmakingTable(playerName, Random.Range(0, 5));
            Log($"Joining matchmaking table as {playerName}...");
        }

        public void OnCreateTableClicked()
        {
            if (!gameClient.IsConnected)
            {
                Log("⚠️ Not connected");
                return;
            }

            networkManager.CreatePrivateTable(maxPlayers: 4);
            Log("Creating private table...");
        }

        public void OnStartGameClicked()
        {
            if (!gameClient.IsConnected)
            {
                Log("⚠️ Not connected");
                return;
            }

            networkManager.StartGame();
            Log("Starting game...");
        }

        public void OnPickDeckClicked()
        {
            networkManager.PickFromDeck();
            Log("Picking from deck...");
        }

        public void OnPickDiscardClicked()
        {
            networkManager.PickFromDiscard();
            Log("Picking from discard pile...");
        }

        public void OnDiscardClicked(string cardId = "H7")
        {
            networkManager.Discard(cardId);
            Log($"Discarding {cardId}...");
        }

        public void OnDeclareClicked(string cardId = "H7")
        {
            networkManager.Declare(cardId);
            Log($"Declaring with {cardId}...");
        }

        // ==================== LOGGING ====================

        private void Log(string message)
        {
            Debug.Log(message);

            if (logText != null)
            {
                logText.text += "\n" + message;

                // Limit log lines to last 10
                string[] lines = logText.text.Split('\n');
                if (lines.Length > 10)
                {
                    logText.text = string.Join("\n", lines, lines.Length - 10, 10);
                }
            }
        }

        public void ClearLog()
        {
            if (logText != null)
                logText.text = "";
        }
    }
}
