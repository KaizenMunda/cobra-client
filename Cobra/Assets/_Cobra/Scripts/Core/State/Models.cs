using System;
using System.Collections.Generic;

namespace Cobra.Core.State
{
    public enum GamePhase
    {
        None,
        Lobby,
        Dealing,
        Turn,
        DeclarePending,
        RoundEnd,
        TournamentEnd
    }

    public enum Suit { Clubs, Diamonds, Hearts, Spades }
    public enum Rank
    {
        Ace = 1, Two, Three, Four, Five, Six, Seven, Eight, Nine, Ten,
        Jack, Queen, King,
        Joker = 99
    }

    [Serializable]
    public readonly struct Card : IEquatable<Card>
    {
        public readonly Suit Suit;
        public readonly Rank Rank;

        public Card(Suit suit, Rank rank)
        {
            Suit = suit;
            Rank = rank;
        }

        public bool Equals(Card other) => Suit == other.Suit && Rank == other.Rank;
        public override bool Equals(object obj) => obj is Card other && Equals(other);
        public override int GetHashCode() => HashCode.Combine((int)Suit, (int)Rank);

        public override string ToString()
        {
            if (Rank == Rank.Joker) return "JOKER";
            return $"{Rank} of {Suit}";
        }
    }

    [Serializable]
    public class PlayerState
    {
        public string PlayerId;
        public string DisplayName;
        public bool IsBot;

        public List<Card> Hand = new();
        public int TotalTournamentPoints;
        public bool Eliminated;

        public PlayerState(string playerId, string displayName, bool isBot)
        {
            PlayerId = playerId;
            DisplayName = displayName;
            IsBot = isBot;
        }
    }

    [Serializable]
    public class TableState
    {
        public string TableId;
        public List<PlayerState> Players = new();

        public GamePhase Phase = GamePhase.None;
        public int CurrentTurnIndex = -1;

        public List<Card> ClosedDeck = new();
        public List<Card> DiscardPile = new();

        public Card JokerIndicator; // the visible joker indicator card
        public Card OpenCard;       // initial open card visible

        public int MaxTournamentPoints = 200;

        public PlayerState CurrentPlayer =>
            (CurrentTurnIndex >= 0 && CurrentTurnIndex < Players.Count) ? Players[CurrentTurnIndex] : null;

        public TableState(string tableId)
        {
            TableId = tableId;
        }
    }
}
