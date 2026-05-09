# Comparison: Counter vs State Machine

This is the substantive analysis. The ADRs record decisions; this records observations.

## Lines of production code

- **Counter**: `Game.cs` (~50 lines) + `ScoreFormatter.cs` (~40 lines) + `Player.cs` (~10 lines) â‰ˆ **100 lines**.
- **State machine**: `Game.cs` (~30 lines) + `Player.cs` (~10) + `Score.cs` (~10) + 5 state files (~90 lines total, including the `Normal.Create` factory) â‰ˆ **140 lines**.

Roughly 40% more code in the state-machine version, distributed across more files. The factory adds a few lines but earns its keep â€” see below.

## Where the complexity lives

- **Counter**: complexity concentrates in `ScoreFormatter.Describe`. One pure function, three branches, easy to read and test.
- **State machine**: complexity is *distributed* across each state''s `OnPointWonBy`. Each state is simple, but you have to read all four to understand the whole.

Different shapes of cognitive load. Concentration is easier to grasp at a glance; distribution is easier to extend one piece at a time.

## The Forty-Forty / Deuce problem (and what we did about it)

`Normal(Forty, Forty)` and `Deuce` are functionally identical â€” same outgoing transitions, same display. The first version of this codebase left both representations live, and the formatter rendered `Normal(Forty, Forty)` as `"Forty-Forty"` rather than `"Deuce"`. The shared-equivalence tests caught this: the two implementations produced different score strings for the same point sequence.

The fix was a **smart factory**: `Normal.Create(p1, p2)` returns a `Deuce` whenever both arguments are `Forty`. All transitions inside the state machine route through `Create`, so `Normal(Forty, Forty)` is unreachable through normal flow.

This is a real design lesson: in the state-machine approach, **every distinct internal state must have a unique representation**, or the formatter has to compensate. The counter approach doesn''t face this problem because "deuce" isn''t a state â€” it''s a derived label for `p1 == p2 && p1 >= 3`. There are no representations to keep in sync.

The factory pattern solves the problem but doesn''t make it disappear. It''s overhead the counter approach simply doesn''t need. Score one for "make illegal states unrepresentable" being easier when you have *fewer* states to manage.

## Reading like the domain

The state machine *should* win this â€” and partly does. `Advantage(Leader).OnPointWonBy(player) => player == Leader ? new Won(Leader) : new Deuce()` reads beautifully â€” it''s the rulebook in C#.

But `Normal.OnPointWonBy` is uglier than expected, because Forty has two different outgoing transitions depending on the opponent''s score. So the "reads like the domain" advantage is partial.

The counter version doesn''t try to read like the domain at the state level; it tries to read like the domain at the *display* level. `if (p1 >= 3 && p2 >= 3) ...` is plainer C# but also unambiguous about what it''s checking.

## Extensibility

Imagine adding **no-ad scoring** (deuce + 1 point = win, no advantage state).

- **Counter**: change one branch in `ScoreFormatter.Describe` and one in the win condition. Small diff.
- **State machine**: remove the `Advantage` record, rewrite `Deuce.OnPointWonBy`. Bigger diff, but each change is local.

Imagine adding **sets and matches** (best-of-3 sets, etc.).

- Both approaches wrap cleanly in a `Set` class that holds a current `Game` and counts completed games. The wrapping layer is the same shape regardless of the inner Game''s design â€” so this extension doesn''t strongly favour either approach. The small public interface (`PointWonBy`, `Winner`, `Score`) is what makes the wrapping easy, in both cases.

## Test ergonomics

Both implementations pass an identical set of unit tests. The tests don''t care about internal representation â€” they only assert on `Score` and `Winner`. This is itself a vindication of the small-public-interface design: the test suite is reusable across implementations.

The behavioural-equivalence tests in `TennisKata.Shared.Tests` proved their value immediately: they caught the Forty-Forty / Deuce divergence during the first build. Without them, the two implementations would have shipped reporting different score strings for the same input.

## Verdict

For *this Kata, as stated*: the counter approach is better.

- Smaller (â‰ˆ40% less code, even after the state machine has been simplified with a factory).
- No duplicate-state class of bug â€” the canonicalisation work the state machine has to do is overhead the counter doesn''t need.
- Equally extensible to sets/matches via wrapping.
- Equally testable.
- The display-level domain reading is honest enough.

The state-machine approach would start to pay off if states grew richer behaviour â€” for example, if `Advantage` needed to track *how many times* the players had been at deuce, or if individual states needed distinct timing rules, audit metadata, or different display formats per state. None of that is in the spec.

The lesson is not "state machines are bad." It''s **match the modelling style to the actual variability in the domain**. Tennis scoring''s domain vocabulary is rich, but its *behavioural variability* is shallow â€” the same point either advances a counter or doesn''t. Counters fit shallow variability; state machines fit rich variability.

## What I''d do differently next time

- Start with the counter version. It''s faster to a passing test suite, and it''s the clearer baseline.
- Only reach for the state-machine version if there''s evidence the counter is straining (a sprawling formatter, multiple representations creeping in, transitions becoming non-uniform).
- Keep the public interface (`PointWonBy`, `Winner`, `Score`) small from the start. That''s what makes future change cheap, regardless of which internal model you pick.
- Write the equivalence tests first â€” they catch divergence between implementations far earlier than per-implementation unit tests can.