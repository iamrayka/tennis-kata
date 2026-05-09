using TennisKata.StateMachine.States;

namespace TennisKata.StateMachine;

/// <summary>
/// A single Wii-tennis-style game. State is held as a <see cref="GameState"/>
/// from a closed set of variants; each point transitions the state.
/// </summary>
public class Game
{
    private GameState state = Normal.Create(global::TennisKata.StateMachine.Score.Love, global::TennisKata.StateMachine.Score.Love);

    /// <summary>
    /// Records that the given player has won a point.
    /// Throws if the game is already finished.
    /// </summary>
    public void PointWonBy(Player player)
    {
        state = state.OnPointWonBy(player);
    }

    /// <summary>
    /// The winning player, or null if the game is still in progress.
    /// </summary>
    public Player? Winner => state is Won w ? w.Winner : null;

    /// <summary>
    /// A human-readable description of the current score.
    /// </summary>
    public string Score => state switch
    {
        Won w => $"Win for Player {w.Winner}",
        Deuce => "Deuce",
        Advantage a => $"Advantage Player {a.Leader}",
        Normal n => $"{n.P1}-{n.P2}",
        _ => throw new InvalidOperationException($"Unknown state: {state.GetType().Name}")
    };
}