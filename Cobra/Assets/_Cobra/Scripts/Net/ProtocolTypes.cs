using System;
using System.Collections.Generic;
using UnityEngine;

namespace Cobra.Net
{
    /// <summary>
    /// Client action messages sent to the server.
    /// All JSON payloads must include an "action" field.
    /// </summary>
    [System.Serializable]
    public class ClientAction
    {
        [SerializeField] public string action;
    }

    [System.Serializable]
    public class JoinTableAction : ClientAction
    {
        public string tableId;
        public string playerName;
        public int avatarId;

        public JoinTableAction(string playerName, int avatarId = 0, string tableId = "")
        {
            this.action = "JOIN_TABLE";
            this.playerName = playerName;
            this.avatarId = avatarId;
            this.tableId = tableId;
        }
    }

    [System.Serializable]
    public class CreateTableAction : ClientAction
    {
        public int maxPlayers = 4;
        public int turnTimerSec = 30;
        public bool isPrivate = false;

        public CreateTableAction()
        {
            this.action = "CREATE_TABLE";
        }
    }

    [System.Serializable]
    public class StartGameAction : ClientAction
    {
        public string tableId;

        public StartGameAction(string tableId)
        {
            this.action = "START_GAME";
            this.tableId = tableId;
        }
    }

    [System.Serializable]
    public class PickFromDeckAction : ClientAction
    {
        public PickFromDeckAction()
        {
            this.action = "PICK_FROM_DECK";
        }
    }

    [System.Serializable]
    public class PickFromDiscardAction : ClientAction
    {
        public PickFromDiscardAction()
        {
            this.action = "PICK_FROM_DISCARD";
        }
    }

    [System.Serializable]
    public class DiscardAction : ClientAction
    {
        public string cardId;

        public DiscardAction(string cardId)
        {
            this.action = "DISCARD";
            this.cardId = cardId;
        }
    }

    [System.Serializable]
    public class DeclareAction : ClientAction
    {
        public string discardCardId;

        public DeclareAction(string discardCardId)
        {
            this.action = "DECLARE";
            this.discardCardId = discardCardId;
        }
    }

    [System.Serializable]
    public class EmojiAction : ClientAction
    {
        public string emojiId;

        public EmojiAction(string emojiId)
        {
            this.action = "EMOJI";
            this.emojiId = emojiId;
        }
    }

    // ==================== SERVER EVENTS ====================

    [System.Serializable]
    public class ServerEvent
    {
        [SerializeField] public string @event;
    }

    [System.Serializable]
    public class Card
    {
        public string id;           // e.g. "H7", "SQ", "JK1"
        public string suit;         // H, D, C, S, JK
        public string rank;         // A, 2-10, J, Q, K, JK
        public int points;
        public bool isWildJoker;
    }

    [System.Serializable]
    public class PlayerState
    {
        public string playerId;
        public string playerName;
        public int avatarId;
        public int cardCount;
        public Card[] hand;         // Only populated for current player
        public int score;
        public bool isConnected;
        public bool isBot;
    }

    [System.Serializable]
    public class StateSnapshot : ServerEvent
    {
        public string tableId;
        public string phase;        // WAITING, DEALING, IN_PROGRESS, DECLARING, ROUND_END, GAME_OVER
        public int round;
        public PlayerState[] players;
        public string currentTurnPlayerId;
        public string turnPhase;    // PICK, DISCARD
        public int turnTimerRemainingMs;
        public Card discardPileTop;
        public int deckCardsRemaining;
        public string wildJokerRank;
    }

    [System.Serializable]
    public class PlayerResult
    {
        public string playerId;
        public Card[] hand;
        public int handTotal;
        public int penalty;
        public int roundScore;
        public int totalScore;
    }

    [System.Serializable]
    public class RoundEndEvent : ServerEvent
    {
        public string declarerId;
        public bool isValidDeclare;
        public PlayerResult[] playerResults;
    }

    [System.Serializable]
    public class ErrorEvent : ServerEvent
    {
        public string code;
        public string message;
    }

    [System.Serializable]
    public class TableCreatedEvent : ServerEvent
    {
        public string tableId;
    }
}
