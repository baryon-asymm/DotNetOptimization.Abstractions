# DotNetOptimization.Abstractions

[![NuGet](https://img.shields.io/nuget/v/DotNetOptimization.Abstractions.svg)](https://www.nuget.org/packages/DotNetOptimization.Abstractions/)
[![Downloads](https://img.shields.io/nuget/dt/DotNetOptimization.Abstractions.svg)](https://www.nuget.org/packages/DotNetOptimization.Abstractions/)
[![CI](https://github.com/baryon-asymm/DotNetOptimization.Abstractions/actions/workflows/ci.yml/badge.svg)](https://github.com/baryon-asymm/DotNetOptimization.Abstractions/actions/workflows/ci.yml)
[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4.svg)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://github.com/baryon-asymm/DotNetOptimization.Abstractions/blob/main/LICENSE)

## Introduction

`DotNetOptimization.Abstractions` is a tiny, dependency-free package holding the **shared
contracts** for the DotNetOptimization family of .NET optimizers — for example
[DotNetDifferentialEvolution](https://github.com/baryon-asymm/DotNetDifferentialEvolution) and
DotNetNelderMead.

Because every optimizer in the family speaks these same contracts, a **single objective
implementation drives all of them** with no adapters, and the result of one optimizer (e.g. a
global search) can seed another (e.g. a local refinement) seamlessly.

All objectives are **minimized**: lower fitness values are better.

## What's inside

| Type | Purpose |
|------|---------|
| `IFitnessFunctionEvaluator` | The objective contract. Two `Evaluate` overloads — one plain, one with a `workerIndex` for multi-threaded execution. |
| `BaseRandomProvider` | Abstraction over a random source, so a deterministic seeded provider can be substituted in tests. |
| `RandomProvider` | The default `BaseRandomProvider`, backed by the thread-safe `Random.Shared`. |
| `ISolution` | A read-only solution snapshot: `Genes` (parameter vector) + `FitnessFunctionValue`. The shared result shape. |

## Installation

To use this library, you need .NET SDK version 8.0 or higher.

```sh
dotnet add package DotNetOptimization.Abstractions
```

Typically you do not reference this package directly — it comes in transitively when you install
one of the family's optimizers. Reference it explicitly only when you write a library that should
remain optimizer-agnostic.

## Usage

Implement the objective once; reuse it with any optimizer in the family:

```csharp
using DotNetOptimization.Abstractions;

public sealed class RosenbrockEvaluator : IFitnessFunctionEvaluator
{
    public const double A = 1.0;
    public const double B = 100.0;

    public double Evaluate(ReadOnlySpan<double> genes)
    {
        var x = genes[0];
        var y = genes[1];
        return Math.Pow(A - x, 2) + B * Math.Pow(y - x * x, 2);
    }

    public double Evaluate(int workerIndex, ReadOnlySpan<double> genes) => Evaluate(genes);
}
```

The same `RosenbrockEvaluator` can be handed to a Differential Evolution run and to a
Nelder–Mead refinement without any glue.

## Compatibility

This package is a **forever-stable contract**. It evolves only additively (new members are added
via C# default-interface-methods so existing implementations keep compiling). Consumers reference a
floor version (`>= 1.0.0`); .NET's nearest-wins resolution handles diamond dependencies.

## License

This project is licensed under the MIT License. See the `LICENSE` file for more details.
