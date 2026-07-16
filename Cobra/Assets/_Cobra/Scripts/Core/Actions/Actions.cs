using System.Collections.Generic;
using Cobra.Core.State;

namespace Cobra.Core.Actions
{
    public interface IGameAction { }

    // Meta actions
    public record CreateTable(string TableId, int MaxTournamentPoints) : IGameAction;
    public record AddPlayer(string PlayerId, string DisplayName, bool IsBot) : IGameAction;
    public record StartRound() : IGameAction;

    // Turn actions
    public record DiscardCards(string PlayerId, List<Card> Cards) : IGameAction;
    public record PickFromClosedDeck(string PlayerId) : IGameAction;
    public record PickFromDiscard(string PlayerId) : IGameAction;

    // Declare
    public record Declare(string PlayerId) : IGameAction;

    // Admin / system
    public record TimeoutTurn(string PlayerId) : IGameAction;
    public record ForceEndRound() : IGameAction;
}
