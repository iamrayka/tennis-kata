using FluentAssertions;
using Xunit;

namespace TennisKata.StateMachine.Tests;

public class GameTests
{
    [Fact]
    public void New_game_starts_at_Love_Love()
    {
        var game = new Game();
        game.Score.Should().Be("Love-Love");
    }

    [Theory]
    [InlineData(1, 0, "Fifteen-Love")]
    [InlineData(2, 0, "Thirty-Love")]
    [InlineData(3, 0, "Forty-Love")]
    [InlineData(0, 1, "Love-Fifteen")]
    [InlineData(1, 1, "Fifteen-Fifteen")]
    [InlineData(2, 2, "Thirty-Thirty")]
    public void Reports_normal_scores(int p1, int p2, string expected)
    {
        var game = PlaySequence(p1, p2);
        game.Score.Should().Be(expected);
    }

    [Fact]
    public void Three_three_is_deuce()
    {
        var game = PlaySequence(3, 3);
        game.Score.Should().Be("Deuce");
    }

    [Fact]
    public void Player_one_one_ahead_in_deuce_zone_has_advantage()
    {
        var game = PlaySequence(4, 3);
        game.Score.Should().Be("Advantage Player One");
    }

    [Fact]
    public void Player_two_one_ahead_in_deuce_zone_has_advantage()
    {
        var game = PlaySequence(3, 4);
        game.Score.Should().Be("Advantage Player Two");
    }

    [Fact]
    public void Returning_to_parity_from_advantage_is_deuce_again()
    {
        var game = PlaySequence(4, 4);
        game.Score.Should().Be("Deuce");
    }

    [Fact]
    public void Four_zero_wins_for_player_one()
    {
        var game = PlaySequence(4, 0);
        game.Score.Should().Be("Win for Player One");
        game.Winner.Should().Be(Player.One);
    }

    [Fact]
    public void Five_three_wins_from_advantage()
    {
        var game = PlaySequence(5, 3);
        game.Score.Should().Be("Win for Player One");
        game.Winner.Should().Be(Player.One);
    }

    [Fact]
    public void Scoring_after_game_won_throws()
    {
        var game = PlaySequence(4, 0);
        var act = () => game.PointWonBy(Player.One);
        act.Should().Throw<InvalidOperationException>();
    }

    /// <summary>
    /// Plays an alternating sequence of points so deuce / advantage states
    /// can actually be reached. Any imbalance in the requested counts is
    /// played out at the end (e.g. PlaySequence(5, 3) plays P1, P2, P1, P2,
    /// P1, P2, P1, P1 â€” three rallies, then two extra P1 points).
    /// </summary>
    private static Game PlaySequence(int p1Points, int p2Points)
    {
        var game = new Game();
        var rallies = Math.Min(p1Points, p2Points);

        for (var i = 0; i < rallies; i++)
        {
            game.PointWonBy(Player.One);
            game.PointWonBy(Player.Two);
        }

        for (var i = 0; i < p1Points - rallies; i++)
        {
            game.PointWonBy(Player.One);
        }
        for (var i = 0; i < p2Points - rallies; i++)
        {
            game.PointWonBy(Player.Two);
        }

        return game;
    }
}