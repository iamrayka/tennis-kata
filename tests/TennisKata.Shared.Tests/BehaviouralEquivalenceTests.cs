using FluentAssertions;
using Xunit;

namespace TennisKata.Shared.Tests;

/// <summary>
/// Both implementations should be observationally indistinguishable for any
/// legal sequence of points. These tests prove that â€” and would catch any
/// future change that lets one implementation drift from the other.
/// </summary>
public class BehaviouralEquivalenceTests
{
    public static IEnumerable<object[]> SamplePointSequences()
    {
        yield return new object[] { Array.Empty<int>() };
        yield return new object[] { new[] { 1 } };
        yield return new object[] { new[] { 1, 2, 1, 2 } };
        yield return new object[] { new[] { 1, 2, 1, 2, 1, 2 } };
        yield return new object[] { new[] { 1, 2, 1, 2, 1, 2, 1 } };
        yield return new object[] { new[] { 1, 2, 1, 2, 1, 2, 1, 2 } };
        yield return new object[] { new[] { 1, 1, 1, 1 } };
        yield return new object[] { new[] { 1, 2, 1, 2, 1, 2, 1, 1 } };
    }

    [Theory]
    [MemberData(nameof(SamplePointSequences))]
    public void Both_implementations_produce_the_same_score_string(int[] sequence)
    {
        var counter = new CounterGameAdapter();
        var stateMachine = new StateMachineGameAdapter();

        Play(counter, sequence);
        Play(stateMachine, sequence);

        stateMachine.Score.Should().Be(counter.Score);
    }

    [Fact]
    public void Random_legal_sequences_agree()
    {
        var rng = new Random(42);

        for (var run = 0; run < 200; run++)
        {
            var counter = new CounterGameAdapter();
            var stateMachine = new StateMachineGameAdapter();

            for (var i = 0; i < 30; i++)
            {
                if (counter.Score.StartsWith("Win") || stateMachine.Score.StartsWith("Win"))
                {
                    break;
                }

                var pick = rng.Next(2) + 1;
                if (pick == 1)
                {
                    counter.PointToPlayerOne();
                    stateMachine.PointToPlayerOne();
                }
                else
                {
                    counter.PointToPlayerTwo();
                    stateMachine.PointToPlayerTwo();
                }

                stateMachine.Score.Should().Be(counter.Score);
            }
        }
    }

    private static void Play(IGameAdapter game, int[] sequence)
    {
        foreach (var p in sequence)
        {
            if (p == 1) game.PointToPlayerOne();
            else game.PointToPlayerTwo();
        }
    }
}