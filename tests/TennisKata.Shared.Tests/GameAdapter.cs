namespace TennisKata.Shared.Tests;

/// <summary>
/// Shared abstraction over the two Game implementations so the same test
/// can drive both. Lives only in the test project â€” production code never
/// shares a contract between the two implementations.
/// </summary>
public interface IGameAdapter
{
    void PointToPlayerOne();
    void PointToPlayerTwo();
    string Score { get; }
}

internal sealed class CounterGameAdapter : IGameAdapter
{
    private readonly Counter.Game game = new();
    public void PointToPlayerOne() => game.PointWonBy(Counter.Player.One);
    public void PointToPlayerTwo() => game.PointWonBy(Counter.Player.Two);
    public string Score => game.Score;
}

internal sealed class StateMachineGameAdapter : IGameAdapter
{
    private readonly StateMachine.Game game = new();
    public void PointToPlayerOne() => game.PointWonBy(StateMachine.Player.One);
    public void PointToPlayerTwo() => game.PointWonBy(StateMachine.Player.Two);
    public string Score => game.Score;
}