namespace TennisKata.StateMachine.States;

/// <summary>
/// The game is finished. Further point events are an error.
/// </summary>
public sealed record Won(Player Winner) : GameState
{
    public override GameState OnPointWonBy(Player player) =>
        throw new InvalidOperationException("Cannot score a point on a finished game.");
}