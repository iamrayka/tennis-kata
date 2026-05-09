namespace TennisKata.StateMachine.States;

/// <summary>
/// Both players at Forty (or returned to parity from Advantage).
/// The next point gives that player Advantage.
/// </summary>
public sealed record Deuce : GameState
{
    public override GameState OnPointWonBy(Player player) => new Advantage(player);
}