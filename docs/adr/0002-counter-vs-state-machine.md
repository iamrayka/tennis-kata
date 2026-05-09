# 2. Implement Tennis Kata twice — counter and state-machine

Date: 2026-05-09

## Status

Accepted.

## Context

The Tennis Kata is small enough that any reasonable implementation passes the same tests. The interesting question is *how to model the domain*. Two approaches stand out:

1. **Counter approach.** Hold two integer point counters; derive all tennis vocabulary (Love/Fifteen/Thirty/Forty/Deuce/Advantage/Win) from those counters at display time.
2. **State-machine approach.** Model the tennis vocabulary directly as a discriminated union (`Normal | Deuce | Advantage | Won`); each point triggers an explicit state transition.

A learning artefact only comparing one approach to *nothing* would not surface the trade-offs. A repo containing both, with shared behavioural-equivalence tests, makes the comparison concrete.

## Decision

We implement both approaches as parallel, independent libraries (`TennisKata.Counter`, `TennisKata.StateMachine`), each with its own unit tests, plus a third test project (`TennisKata.Shared.Tests`) that proves the two implementations are observationally equivalent for any legal point sequence.

The two source projects do **not** reference each other and do **not** share a production-code "contracts" project. Any shared abstraction lives only in the test project, in the form of a small `IGameAdapter` interface that wraps each `Game` for use in equivalence tests.

## Consequences

- Some duplication (e.g. `Player` enum) across the two source projects. Accepted: the projects are conceptually two separate solutions, related only by behaviour.
- The repo communicates a strong design message — separation, equivalence, and discipline about what's shared versus what's parallel.
- A third test project is needed; the cost is small and the value (catching drift between implementations) is high.
- See `docs/comparison.md` for the substantive analysis comparing the two approaches.

## Notes from implementation

During the first build, the shared equivalence tests in `TennisKata.Shared.Tests` caught a divergence: the state machine emitted `"Forty-Forty"` for the same input where the counter emitted `"Deuce"`. Root cause was that `Normal(Forty, Forty)` and `Deuce` were two representations of the same situation, with no canonicalisation. Fixed by adding a `Normal.Create` static factory that returns `Deuce` whenever both arguments are `Forty`; all internal transitions route through `Create`. This vindicates the decision to maintain shared equivalence tests — without them, the divergence would likely have shipped. See `docs/comparison.md` for the substantive trade-off discussion.
