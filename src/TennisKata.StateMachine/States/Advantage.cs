namespace TennisKata.StateMachine.States;

/// <summary>
/// One player has the advantage; the next point either wins them the game
/// (if they win it) or returns to Deuce (if their opponent does).
/// </summary>
public sealed record Advantage(Player Leader) : GameState
{
    public override GameState OnPointWonBy(Player player) =>
        player == Leader ? new Won(Leader) : new Deuce();
}