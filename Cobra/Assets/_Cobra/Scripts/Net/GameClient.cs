using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Cobra.Net
{
    /// <summary>
    /// GameClient handles WebSocket connection to the Cobra server.
    /// Manages sending actions and receiving game state updates.
    /// </summary>
    public class GameClient : MonoBehaviour
    {
        [SerializeField] private string serverUrl = "ws://localhost:8080";

        private ClientWebSocket webSocket;
        private CancellationTokenSource cancellationTokenSource;
        private Task receiveTask;
        private bool isConnected = false;

        // Events for game state updates
        public event Action<StateSnapshot> OnStateSnapshot;
        public event Action<RoundEndEvent> OnRoundEnd;
        public event Action<ErrorEvent> OnError;
        public event Action OnConnected;
        public event Action OnDisconnected;

        private byte[] receiveBuffer = new byte[4096];
        private Queue<string> messageQueue = new Queue<string>();
        private object messageQueueLock = new object();

        private void Awake()
        {
            // Ensure only one GameClient exists
            var existingInstances = FindObjectsByType<GameClient>(FindObjectsSortMode.None);
            if (existingInstances.Length > 1)
            {
                Destroy(gameObject);
                return;
            }
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            Connect();
        }

        public async void Connect()
        {
            if (isConnected)
            {
                Debug.LogWarning("Already connected");
                return;
            }

            try
            {
                webSocket = new ClientWebSocket();
                cancellationTokenSource = new CancellationTokenSource();

                var uri = new Uri(serverUrl);
                await webSocket.ConnectAsync(uri, cancellationTokenSource.Token);

                isConnected = true;
                Debug.Log($"✅ Connected to {serverUrl}");
                OnConnected?.Invoke();

                // Start receiving messages on a background thread
                receiveTask = ReceiveLoop();
            }
            catch (Exception ex)
            {
                Debug.LogError($"❌ Connection failed: {ex.Message}");
                isConnected = false;
            }
        }

        private async Task ReceiveLoop()
        {
            try
            {
                while (webSocket.State == WebSocketState.Open && !cancellationTokenSource.Token.IsCancellationRequested)
                {
                    WebSocketReceiveResult result = await webSocket.ReceiveAsync(
                        new ArraySegment<byte>(receiveBuffer),
                        cancellationTokenSource.Token
                    );

                    if (result.MessageType == WebSocketMessageType.Text)
                    {
                        string message = Encoding.UTF8.GetString(receiveBuffer, 0, result.Count);

                        // Queue message for main thread processing
                        lock (messageQueueLock)
                        {
                            messageQueue.Enqueue(message);
                        }
                    }
                    else if (result.MessageType == WebSocketMessageType.Close)
                    {
                        await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", CancellationToken.None);
                    }
                }
            }
            catch (Exception ex)
            {
                if (!cancellationTokenSource.Token.IsCancellationRequested)
                {
                    Debug.LogError($"Receive loop error: {ex.Message}");
                }
            }
            finally
            {
                Disconnect();
            }
        }

        private void Update()
        {
            // Process queued messages on main thread
            lock (messageQueueLock)
            {
                while (messageQueue.Count > 0)
                {
                    string message = messageQueue.Dequeue();
                    ProcessMessage(message);
                }
            }
        }

        private void ProcessMessage(string json)
        {
            try
            {
                // Parse the event type first to determine which class to deserialize to
                var eventWrapper = JsonUtility.FromJson<ServerEvent>(json);

                switch (eventWrapper.@event)
                {
                    case "STATE_SNAPSHOT":
                        var snapshot = JsonUtility.FromJson<StateSnapshot>(json);
                        OnStateSnapshot?.Invoke(snapshot);
                        break;

                    case "ROUND_END":
                        var roundEnd = JsonUtility.FromJson<RoundEndEvent>(json);
                        OnRoundEnd?.Invoke(roundEnd);
                        break;

                    case "ERROR":
                        var error = JsonUtility.FromJson<ErrorEvent>(json);
                        OnError?.Invoke(error);
                        Debug.LogWarning($"Server error: {error.code} - {error.message}");
                        break;

                    default:
                        Debug.LogWarning($"Unknown event: {eventWrapper.@event}");
                        break;
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to parse message: {ex.Message}\nJSON: {json}");
            }
        }

        public async void SendAction(ClientAction action)
        {
            if (!isConnected || webSocket == null || webSocket.State != WebSocketState.Open)
            {
                Debug.LogWarning("Not connected to server");
                return;
            }

            try
            {
                string json = JsonUtility.ToJson(action);
                byte[] data = Encoding.UTF8.GetBytes(json);

                await webSocket.SendAsync(
                    new ArraySegment<byte>(data),
                    WebSocketMessageType.Text,
                    true,
                    cancellationTokenSource.Token
                );

                Debug.Log($"Sent action: {action.action}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to send action: {ex.Message}");
            }
        }

        public void Disconnect()
        {
            if (!isConnected)
                return;

            try
            {
                if (webSocket != null)
                {
                    if (webSocket.State == WebSocketState.Open)
                    {
                        webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Disconnecting", CancellationToken.None).Wait();
                    }
                    webSocket.Dispose();
                }

                cancellationTokenSource?.Cancel();
                cancellationTokenSource?.Dispose();

                isConnected = false;
                Debug.Log("Disconnected from server");
                OnDisconnected?.Invoke();
            }
            catch (Exception ex)
            {
                Debug.LogError($"Error during disconnect: {ex.Message}");
            }
        }

        public bool IsConnected => isConnected;

        private void OnDestroy()
        {
            Disconnect();
        }
    }
}
