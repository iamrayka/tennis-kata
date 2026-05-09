namespace TennisKata.StateMachine.States;

/// <summary>
/// The normal scoring phase, before either player reaches Forty-Forty.
/// Construction goes through <see cref="Create"/> so that the
/// <c>Forty-Forty</c> case is collapsed into <see cref="Deuce"/> and never
/// represented as a Normal â€” eliminating duplicate state representation.
/// </summary>
public sealed record Normal(Score P1, Score P2) : GameState
{
    /// <summary>
    /// Constructs the appropriate state for a pair of in-game scores.
    /// Returns <see cref="Deuce"/> when both are <see cref="Score.Forty"/>;
    /// otherwise a <see cref="Normal"/>.
    /// </summary>
    public static GameState Create(Score p1, Score p2) =>
        p1 == Score.Forty && p2 == Score.Forty
            ? new Deuce()
            : new Normal(p1, p2);

    public override GameState OnPointWonBy(Player player)
    {
        var (mine, theirs) = player == Player.One ? (P1, P2) : (P2, P1);

        // Forty + point: either Win (opponent below Forty) or transition to
        // Advantage (opponent also at Forty â€” though Create would have made
        // that situation Deuce already, so this branch is defensive).
        if (mine == Score.Forty)
        {
            return theirs != Score.Forty
                ? new Won(player)
                : new Advantage(player);
        }

        // Otherwise, advance the scorer''s score by one step. Use Create so
        // that Forty-Forty is canonicalised to Deuce.
        var next = (Score)((int)mine + 1);
        return player == Player.One
            ? Create(next, P2)
            : Create(P1, next);
    }
}