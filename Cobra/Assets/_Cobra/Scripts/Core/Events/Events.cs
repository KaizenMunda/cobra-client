namespace Cobra.Core.Events
{
    public interface IGameEvent { }

    public record StateChanged() : IGameEvent;
    public record ErrorEvent(string Message) : IGameEvent;

    public record RoundStarted() : IGameEvent;
    public record TurnChanged(string PlayerId) : IGameEvent;

    public record DeclarationResolved(string PlayerId, bool IsWrongShow, int PenaltyPoints) : IGameEvent;
    public record RoundEnded() : IGameEvent;
}
