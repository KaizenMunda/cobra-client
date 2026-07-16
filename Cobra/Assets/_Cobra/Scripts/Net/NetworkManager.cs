using System;
using UnityEngine;
using Cobra.Core;
using Cobra.Core.Engine;

namespace Cobra.Net
{
    /// <summary>
    /// NetworkManager bridges the GameClient and GameEngine.
    /// Converts network events to game actions and vice versa.
    /// </summary>
    public class NetworkManager : MonoBehaviour
    {
        [SerializeField] private GameClient gameClient;
        [SerializeField] private GameEngine gameEngine;

        private string currentPlayerId;
        private string currentTableId;

        private void OnEnable()
        {
            if (gameClient == null)
                gameClient = GetComponent<GameClient>();

            // Note: GameEngine is assigned via SerializeField in the editor
            // since it's not a MonoBehaviour and cannot be found via FindFirstObjectByType

            if (gameClient != null)
            {
                gameClient.OnStateSnapshot += HandleStateSnapshot;
                gameClient.OnRoundEnd += HandleRoundEnd;
                gameClient.OnError += HandleServerError;
                gameClient.OnConnected += HandleConnected;
                gameClient.OnDisconnected += HandleDisconnected;
            }
        }

        private void OnDisable()
        {
            if (gameClient != null)
            {
                gameClient.OnStateSnapshot -= HandleStateSnapshot;
                gameClient.OnRoundEnd -= HandleRoundEnd;
                gameClient.OnError -= HandleServerError;
                gameClient.OnConnected -= HandleConnected;
                gameClient.OnDisconnected -= HandleDisconnected;
            }
        }

        // ==================== PUBLIC API ====================

        public void JoinMatchmakingTable(string playerName, int avatarId = 0)
        {
            var action = new JoinTableAction(playerName, avatarId);
            gameClient.SendAction(action);
        }

        public void JoinPrivateTable(string tableId, string playerName, int avatarId = 0)
        {
            var action = new JoinTableAction(playerName, avatarId, tableId);
            gameClient.SendAction(action);
        }

        public void CreatePrivateTable(int maxPlayers = 4, int turnTimerSec = 30)
        {
            var action = new CreateTableAction
            {
                maxPlayers = maxPlayers,
                turnTimerSec = turnTimerSec,
                isPrivate = true
            };
            gameClient.SendAction(action);
        }

        public void StartGame()
        {
            if (currentTableId == null)
            {
                Debug.LogWarning("Not in a table");
                return;
            }

            var action = new StartGameAction(currentTableId);
            gameClient.SendAction(action);
        }

        public void PickFromDeck()
        {
            gameClient.SendAction(new PickFromDeckAction());
        }

        public void PickFromDiscard()
        {
            gameClient.SendAction(new PickFromDiscardAction());
        }

        public void Discard(string cardId)
        {
            gameClient.SendAction(new DiscardAction(cardId));
        }

        public void Declare(string discardCardId)
        {
            gameClient.SendAction(new DeclareAction(discardCardId));
        }

        public void SendEmoji(string emojiId)
        {
            gameClient.SendAction(new EmojiAction(emojiId));
        }

        public bool IsConnected => gameClient.IsConnected;
        public string CurrentTableId => currentTableId;
        public string CurrentPlayerId => currentPlayerId;

        // ==================== EVENT HANDLERS ====================

        private void HandleConnected()
        {
            Debug.Log("🔗 Connected to server");
        }

        private void HandleDisconnected()
        {
            Debug.Log("🔌 Disconnected from server");
        }

        private void HandleStateSnapshot(StateSnapshot snapshot)
        {
            currentTableId = snapshot.tableId;

            // Log phase transition
            Debug.Log($"📊 Table {snapshot.tableId} Phase: {snapshot.phase} (Round {snapshot.round})");

            if (gameEngine == null)
            {
                Debug.LogWarning("GameEngine not found, cannot process state snapshot");
                return;
            }

            // TODO: Convert StateSnapshot to game engine state
            // For now, just log the snapshot for debugging
            foreach (var player in snapshot.players)
            {
                if (string.IsNullOrEmpty(currentPlayerId) && player.hand != null && player.hand.Length > 0)
                {
                    currentPlayerId = player.playerId;
                }

                Debug.Log($"  Player: {player.playerName} ({player.playerId}) - Cards: {player.cardCount}, Score: {player.score}, Connected: {player.isConnected}");
            }

            if (snapshot.phase == "IN_PROGRESS")
            {
                var currentPlayer = Array.Find(snapshot.players, p => p.playerId == snapshot.currentTurnPlayerId);
                if (currentPlayer != null)
                {
                    Debug.Log($"  ⏱️ Current turn: {currentPlayer.playerName} ({snapshot.turnPhase})");
                }
            }
        }

        private void HandleRoundEnd(RoundEndEvent roundEnd)
        {
            Debug.Log($"🏁 Round ended. Declare was {(roundEnd.isValidDeclare ? "valid ✓" : "invalid ✗")}");

            foreach (var result in roundEnd.playerResults)
            {
                int penalty = result.penalty > 0 ? result.penalty : 0;
                Debug.Log($"  {result.playerId}: {result.handTotal} points, Round: {result.roundScore} (+{penalty}), Total: {result.totalScore}");
            }
        }

        private void HandleServerError(ErrorEvent error)
        {
            Debug.LogError($"🚨 Server error [{error.code}]: {error.message}");
        }
    }
}
