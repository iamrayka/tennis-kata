# Tennis Kata — Two Approaches

This repository implements the [Tennis Kata](https://codingdojo.org/kata/Tennis/) twice — once with a **counter-based** model, once with a **state-machine** model — and compares them. The Kata uses *Wii Tennis* simplified scoring: each set is one game.

The interesting question is not "can I make it pass tests" but **"how should I model the domain?"** Two reasonable approaches lead to noticeably different code shapes, and the comparison is the point.

## Layout

```
TennisKata/
├── docs/
│   ├── adr/                          Architecture Decision Records
│   └── comparison.md                 Side-by-side analysis
├── src/
│   ├── TennisKata.Counter/           Approach 1: two ints, derived display
│   └── TennisKata.StateMachine/      Approach 2: discriminated-union states
└── tests/
    ├── TennisKata.Counter.Tests/
    ├── TennisKata.StateMachine.Tests/
    └── TennisKata.Shared.Tests/      Behavioural-equivalence tests
```

## Running

```bash
dotnet build
dotnet test
```

## Reading order

1. `docs/comparison.md` — the headline analysis
2. `src/TennisKata.Counter/Game.cs` — approach 1
3. `src/TennisKata.StateMachine/Game.cs` and `States/` — approach 2
4. `docs/adr/` — decision records

## Why this exists

This is a learning artefact. The Kata is small; the structure is deliberately portfolio-shaped to demonstrate how I think about modelling, testing, and documenting design decisions.
