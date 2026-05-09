# 3. Test strategy: TDD, ordered tests, behavioural equivalence

Date: 2026-05-09

## Status

Accepted.

## Context

The Tennis Kata is a classic TDD exercise. NaÃ¯ve test orders ("write tests as you think of them") produce messier implementations than deliberate orders ("simplest case outward"). Furthermore, with two parallel implementations, we want a test layer that proves they agree.

## Decision

1. **Per-implementation unit tests** in each test project, ordered from the simplest case outward (Love-Love â†’ 1-0 â†’ 4-0 â†’ 3-3 â†’ 4-3 â†’ 5-3 â†’ ...).
2. **Shared behavioural-equivalence tests** in `TennisKata.Shared.Tests`, including both fixed sample sequences and a randomised property-style fuzz (200 random games, agreement asserted at every step).
3. **FluentAssertions** for readable failure messages.
4. **xUnit** as the test runner, consistent with .NET community practice.

## Consequences

- Test ordering choice is documented; future contributors understand why tests appear in the order they do.
- Equivalence tests catch any future change that lets one implementation drift from the other.
- The randomised fuzz uses a fixed seed (42) so failures are reproducible.