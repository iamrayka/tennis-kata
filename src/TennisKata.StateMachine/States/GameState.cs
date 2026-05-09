namespace TennisKata.StateMachine.States;

/// <summary>
/// Base type for the discriminated union of game states.
/// Each concrete state knows how to transition itself when a point is won.
/// </summary>
public abstract record GameState
{
    /// <summary>
    /// Returns the new state that results from the given player winning a point.
    /// </summary>
    public abstract GameState OnPointWonBy(Player player);
}