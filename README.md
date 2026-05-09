# Tennis Kata â€” Two Approaches

This repository implements the [Tennis Kata](https://codingdojo.org/kata/Tennis/) twice â€” once with a **counter-based** model, once with a **state-machine** model â€” and compares them. The Kata uses *Wii Tennis* simplified scoring: each set is one game.

The interesting question is not "can I make it pass tests" but **"how should I model the domain?"** Two reasonable approaches lead to noticeably different code shapes, and the comparison is the point.

## Layout

```
TennisKata/
â”œâ”€â”€ docs/
â”‚   â”œâ”€â”€ adr/                          Architecture Decision Records
â”‚   â””â”€â”€ comparison.md                 Side-by-side analysis
â”œâ”€â”€ src/
â”‚   â”œâ”€â”€ TennisKata.Counter/           Approach 1: two ints, derived display
â”‚   â””â”€â”€ TennisKata.StateMachine/      Approach 2: discriminated-union states
â””â”€â”€ tests/
    â”œâ”€â”€ TennisKata.Counter.Tests/
    â”œâ”€â”€ TennisKata.StateMachine.Tests/
    â””â”€â”€ TennisKata.Shared.Tests/      Behavioural-equivalence tests
```

## Running

```bash
dotnet build
dotnet test
```

## Reading order

1. `docs/comparison.md` â€” the headline analysis
2. `src/TennisKata.Counter/Game.cs` â€” approach 1
3. `src/TennisKata.StateMachine/Game.cs` and `States/` â€” approach 2
4. `docs/adr/` â€” decision records

## Why this exists

This is a learning artefact. The Kata is small; the structure is deliberately portfolio-shaped to demonstrate how I think about modelling, testing, and documenting design decisions.