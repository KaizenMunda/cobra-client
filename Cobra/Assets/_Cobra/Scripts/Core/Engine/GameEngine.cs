using System;
using System.Collections.Generic;
using System.Linq;
using Cobra.Core.Actions;
using Cobra.Core.Events;
using Cobra.Core.State;

namespace Cobra.Core.Engine
{
    public class GameEngine
    {
        public TableState State { get; private set; }

        public event Action<IGameEvent> OnEvent;

        public GameEngine(TableState initial)
        {
            State = initial;
        }

        public void Dispatch(IGameAction action)
        {
            try
            {
                Apply(action);
                OnEvent?.Invoke(new StateChanged());
            }
            catch (Exception ex)
            {
                OnEvent?.Invoke(new ErrorEvent(ex.Message));
            }
        }

        void Apply(IGameAction action)
        {
            switch (action)
            {
                case CreateTable a:
                    State = new TableState(a.TableId) { MaxTournamentPoints = a.MaxTournamentPoints, Phase = GamePhase.Lobby };
                    break;

                case AddPlayer a:
                    EnsurePhase(GamePhase.Lobby);
                    State.Players.Add(new PlayerState(a.PlayerId, a.DisplayName, a.IsBot));
                    break;

                case StartRound:
                    EnsurePhase(GamePhase.Lobby);
                    EnsureMinPlayers();
                    SetupNewRound();
                    break;

                case DiscardCards a:
                    EnsurePhase(GamePhase.Turn);
                    EnsureCurrentPlayer(a.PlayerId);
                    HandleDiscard(a.PlayerId, a.Cards);
                    break;

                case PickFromClosedDeck a:
                    EnsurePhase(GamePhase.Turn);
                    EnsureCurrentPlayer(a.PlayerId);
                    HandlePickFromClosed(a.PlayerId);
                    EndTurnAdvance();
                    break;

                case PickFromDiscard a:
                    EnsurePhase(GamePhase.Turn);
                    EnsureCurrentPlayer(a.PlayerId);
                    HandlePickFromDiscard(a.PlayerId);
                    EndTurnAdvance();
                    break;

                case Declare a:
                    EnsurePhase(GamePhase.Turn);
                    EnsureCurrentPlayer(a.PlayerId);
                    HandleDeclare(a.PlayerId);
                    break;

                default:
                    throw new InvalidOperationException("Unknown action");
            }
        }

        void SetupNewRound()
        {
            State.Phase = GamePhase.Dealing;

            // NOTE: placeholder deck; later will be server-authoritative.
            BuildDeckForPlayerCount(State.Players.Count);
            Shuffle(State.ClosedDeck);

            // Deal 7
            foreach (var p in State.Players)
            {
                p.Hand.Clear();
                for (int i = 0; i < 7; i++) p.Hand.Add(Draw());
            }

            // Open card + Joker indicator visible
            State.OpenCard = Draw();
            State.DiscardPile.Clear();
            State.DiscardPile.Add(State.OpenCard);

            State.JokerIndicator = Draw(); // visible indicator
            State.CurrentTurnIndex = 0;
            State.Phase = GamePhase.Turn;

            OnEvent?.Invoke(new RoundStarted());
            OnEvent?.Invoke(new TurnChanged(State.CurrentPlayer.PlayerId));
        }

        void HandleDiscard(string playerId, List<Card> cards)
        {
            if (cards == null || cards.Count == 0) throw new InvalidOperationException("Must discard at least 1 card.");
            var player = GetPlayer(playerId);

            // validate all same rank
            var r = cards[0].Rank;
            if (cards.Any(c => c.Rank != r)) throw new InvalidOperationException("All discarded cards must be same rank.");

            // validate player has them
            foreach (var c in cards)
            {
                if (!player.Hand.Remove(c))
                    throw new InvalidOperationException("You don't have one of the discarded cards.");
                State.DiscardPile.Add(c);
            }

            // Rule: if discard same as previous top discard, can skip pickup.
            // We handle skip by allowing player to discard then immediately EndTurnAdvance via UI calling no-pick action later.
        }

        void HandlePickFromClosed(string playerId)
        {
            var player = GetPlayer(playerId);
            player.Hand.Add(Draw());
        }

        void HandlePickFromDiscard(string playerId)
        {
            if (State.DiscardPile.Count == 0) throw new InvalidOperationException("Discard pile empty.");
            var top = State.DiscardPile[^1];
            State.DiscardPile.RemoveAt(State.DiscardPile.Count - 1);

            var player = GetPlayer(playerId);
            player.Hand.Add(top);
        }

        void HandleDeclare(string playerId)
        {
            // Declaration must be made before discarding; we enforce by allowing declare anytime on turn
            // but UI should call declare before discard. We'll later lock this with turn-subphase.
            var player = GetPlayer(playerId);
            int score = ScoreHand(player.Hand, State.JokerIndicator);

            if (score > 10)
            {
                // Wrong show +40
                player.TotalTournamentPoints += 40;
                OnEvent?.Invoke(new DeclarationResolved(playerId, true, 40));
                EndRound();
                return;
            }

            OnEvent?.Invoke(new DeclarationResolved(playerId, false, 0));
            EndRound();
        }

        int ScoreHand(List<Card> hand, Card jokerIndicator)
        {
            // NOTE: We're keeping it simple right now (no melds).
            // Based on your rules: least score possible from face values; Joker = 0; Joker indicator implies that rank is joker (common in Indian games).
            // We'll finalize exact joker behavior later with your rules.
            int total = 0;
            foreach (var c in hand)
            {
                if (c.Rank == Rank.Joker) continue;

                // If indicator is Joker itself => treated as Ace. We'll handle later precisely.
                bool isJokerRank = c.Rank == jokerIndicator.Rank && c.Rank != Rank.Joker;
                if (isJokerRank) continue;

                total += CardPoints(c);
            }
            return total;
        }

        int CardPoints(Card c)
        {
            if (c.Rank == Rank.Ace) return 1;
            if (c.Rank is Rank.Jack or Rank.Queen or Rank.King) return 10;
            if (c.Rank == Rank.Ten) return 10;
            if ((int)c.Rank >= 2 && (int)c.Rank <= 9) return (int)c.Rank;
            return 0;
        }

        void EndTurnAdvance()
        {
            State.CurrentTurnIndex = (State.CurrentTurnIndex + 1) % State.Players.Count;
            OnEvent?.Invoke(new TurnChanged(State.CurrentPlayer.PlayerId));
        }

        void EndRound()
        {
            State.Phase = GamePhase.RoundEnd;
            OnEvent?.Invoke(new RoundEnded());
            // later: compute scores for all players, apply tournament elimination, next round
        }

        Card Draw()
        {
            if (State.ClosedDeck.Count == 0) throw new InvalidOperationException("Deck empty.");
            var c = State.ClosedDeck[^1];
            State.ClosedDeck.RemoveAt(State.ClosedDeck.Count - 1);
            return c;
        }

        PlayerState GetPlayer(string playerId)
        {
            var p = State.Players.FirstOrDefault(x => x.PlayerId == playerId);
            if (p == null) throw new InvalidOperationException("Player not found.");
            return p;
        }

        void EnsureCurrentPlayer(string playerId)
        {
            if (State.CurrentPlayer == null) throw new InvalidOperationException("No current player.");
            if (State.CurrentPlayer.PlayerId != playerId) throw new InvalidOperationException("Not your turn.");
        }

        void EnsureMinPlayers()
        {
            if (State.Players.Count < 2) throw new InvalidOperationException("Need at least 2 players.");
            if (State.Players.Count > 6) throw new InvalidOperationException("Max 6 players.");
        }

        void EnsurePhase(GamePhase expected)
        {
            if (State.Phase != expected) throw new InvalidOperationException($"Invalid phase. Expected {expected}, got {State.Phase}");
        }

        void BuildDeckForPlayerCount(int playerCount)
        {
            State.ClosedDeck.Clear();

            int decks = (playerCount <= 2) ? 1 : 2;
            int jokers = decks;

            for (int d = 0; d < decks; d++)
            {
                foreach (Suit s in Enum.GetValues(typeof(Suit)))
                {
                    foreach (Rank r in Enum.GetValues(typeof(Rank)))
                    {
                        if (r == Rank.Joker) continue;
                        if (r == Rank.Ace || (int)r <= (int)Rank.King)
                            State.ClosedDeck.Add(new Card(s, r));
                    }
                }
            }

            // Add jokers
            for (int j = 0; j < jokers; j++)
                State.ClosedDeck.Add(new Card(Suit.Spades, Rank.Joker));
        }

        void Shuffle(List<Card> list)
        {
            var rng = new Random();
            for (int i = list.Count - 1; i > 0; i--)
            {
                int k = rng.Next(i + 1);
                (list[i], list[k]) = (list[k], list[i]);
            }
        }
    }
}
