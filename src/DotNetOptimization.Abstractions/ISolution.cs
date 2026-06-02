namespace DotNetOptimization.Abstractions;

/// <summary>
/// A read-only snapshot of a candidate solution: its parameter vector (genes) and the
/// fitness value the objective assigned to it (lower is better). This is the shared
/// result shape across the DotNetOptimization family, so the output of one optimizer
/// (e.g. a global search) can seed another (e.g. a local refinement) without adapters.
/// </summary>
public interface ISolution
{
    /// <summary>
    /// Gets the genes (parameter vector) of the solution.
    /// </summary>
    public ReadOnlyMemory<double> Genes { get; }

    /// <summary>
    /// Gets the fitness function value of the solution. Lower values indicate better solutions.
    /// </summary>
    public double FitnessFunctionValue { get; }
}
