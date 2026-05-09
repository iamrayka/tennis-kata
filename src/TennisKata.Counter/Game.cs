namespace TennisKata.Counter;

/// <summary>
/// A single Wii-tennis-style game. State is two integer point counters;
/// all tennis vocabulary (Love/Fifteen/Thirty/Forty/Deuce/Advantage) is
/// derived from those counters by <see cref="ScoreFormatter"/>.
/// </summary>
public class Game
{
    private int p1Points;
    private int p2Points;

    /// <summary>
    /// Records that the given player has won a point.
    /// Throws if the game is already finished.
    /// </summary>
    public void PointWonBy(Player player)
    {
        if (Winner.HasValue)
        {
            throw new InvalidOperationException("Cannot score a point on a finished game.");
        }

        if (player == Player.One)
        {
            p1Points++;
        }
        else
        {
            p2Points++;
        }
    }

    /// <summary>
    /// The winning player, or null if the game is still in progress.
    /// A player wins by reaching at least four points and being at least
    /// two points ahead of the opponent.
    /// </summary>
    public Player? Winner
    {
        get
        {
            if (p1Points >= 4 && p1Points - p2Points >= 2)
            {
                return Player.One;
            }
            if (p2Points >= 4 && p2Points - p1Points >= 2)
            {
                return Player.Two;
            }
            return null;
        }
    }

    /// <summary>
    /// A human-readable description of the current score.
    /// </summary>
    public string Score => ScoreFormatter.Describe(p1Points, p2Points);
}