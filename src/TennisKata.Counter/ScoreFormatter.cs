namespace TennisKata.Counter;

/// <summary>
/// Pure function from a pair of point counts to a human-readable score string.
/// Kept separate from <see cref="Game"/> so it can be tested in isolation
/// without instantiating a game and feeding points through it.
/// </summary>
internal static class ScoreFormatter
{
    public static string Describe(int p1, int p2)
    {
        // 1. Won â€” must be checked first so that 5-3 from advantage is not
        //    mistaken for "advantage" by the deuce-zone branch below.
        if (p1 >= 4 && p1 - p2 >= 2)
        {
            return "Win for Player One";
        }
        if (p2 >= 4 && p2 - p1 >= 2)
        {
            return "Win for Player Two";
        }

        // 2. Deuce / Advantage zone â€” both players at three or more.
        if (p1 >= 3 && p2 >= 3)
        {
            if (p1 == p2)
            {
                return "Deuce";
            }
            return p1 > p2 ? "Advantage Player One" : "Advantage Player Two";
        }

        // 3. Normal scoring zone.
        return $"{Label(p1)}-{Label(p2)}";
    }

    private static string Label(int points) => points switch
    {
        0 => "Love",
        1 => "Fifteen",
        2 => "Thirty",
        3 => "Forty",
        _ => throw new InvalidOperationException(
            $"Point count {points} is not valid in the normal scoring zone.")
    };
}