using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.GeneticAlgorithm;

/// <summary>Classical one-point crossover for equal-length array representations.</summary>
public sealed class OnePointGeneticCrossoverMethod<T> :
    IGeneticCrossoverMethod<T[]>
{
    /// <summary>Combines two parent representations using the configured crossover.</summary>
    /// <param name="firstParent">First parent supplied to crossover.</param>
    /// <param name="secondParent">Second parent supplied to crossover.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The offspring produced by crossover.</returns>
    public GeneticOffspringPair<T[]> Crossover( // Combines two parent representations using the configured crossover.
        T[] firstParent, // First parent supplied to crossover.
        T[] secondParent, // Second parent supplied to crossover.
        IOptimizationProblem<T[]> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random) // Run-owned random source available to the operation.
    {
        ValidateParents(firstParent, secondParent, random);

        T[] firstChild = (T[])firstParent.Clone();
        T[] secondChild = (T[])secondParent.Clone();

        if (firstParent.Length < 2)
            return new(firstChild, secondChild);

        int cut =
            random.NextInt32(1, firstParent.Length);

        for (int index = cut;
             index < firstParent.Length;
             index++)
        {
            firstChild[index] = secondParent[index];
            secondChild[index] = firstParent[index];
        }

        return new(firstChild, secondChild);
    }

    internal static void ValidateParents(
        T[] firstParent,
        T[] secondParent,
        IRandomSource random)
    { // Check the preconditions handled by ValidateParents.
        ArgumentNullException.ThrowIfNull(firstParent);
        ArgumentNullException.ThrowIfNull(secondParent);
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (firstParent.Length != secondParent.Length)
        {
            throw new ArgumentException(
                "Sequence crossover requires parents with equal lengths.");
        }
    } // Return normally once the applicable validation checks have passed.
}

/// <summary>Classical two-point crossover for equal-length array representations.</summary>
public sealed class TwoPointGeneticCrossoverMethod<T> :
    IGeneticCrossoverMethod<T[]>
{
    /// <summary>Combines two parent representations using the configured crossover.</summary>
    /// <param name="firstParent">First parent supplied to crossover.</param>
    /// <param name="secondParent">Second parent supplied to crossover.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The offspring produced by crossover.</returns>
    public GeneticOffspringPair<T[]> Crossover( // Combines two parent representations using the configured crossover.
        T[] firstParent, // First parent supplied to crossover.
        T[] secondParent, // Second parent supplied to crossover.
        IOptimizationProblem<T[]> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random) // Run-owned random source available to the operation.
    {
        OnePointGeneticCrossoverMethod<T>.ValidateParents(
            firstParent,
            secondParent,
            random);

        T[] firstChild = (T[])firstParent.Clone();
        T[] secondChild = (T[])secondParent.Clone();

        if (firstParent.Length < 2)
            return new(firstChild, secondChild);

        int left =
            random.NextInt32(firstParent.Length - 1);

        int right =
            random.NextInt32(
                left + 1,
                firstParent.Length + 1);

        for (int index = left;
             index < right;
             index++)
        {
            firstChild[index] = secondParent[index];
            secondChild[index] = firstParent[index];
        }

        return new(firstChild, secondChild);
    }
}

/// <summary>Uniform crossover with an explicit per-locus exchange probability.</summary>
public sealed class UniformGeneticCrossoverMethod<T> :
    IGeneticCrossoverMethod<T[]>
{
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="exchangeProbability">Probability of exchanging a coordinate between parents.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public UniformGeneticCrossoverMethod( // Initializes the component with the supplied settings.
        double exchangeProbability = 0.5) // Probability of exchanging a coordinate between parents.
    { // Establish the initial state of UniformGeneticCrossoverMethod.
        if (!double.IsFinite(exchangeProbability) ||
            exchangeProbability < 0.0 ||
            exchangeProbability > 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(exchangeProbability));
        }

        ExchangeProbability = exchangeProbability;
    } // Complete UniformGeneticCrossoverMethod construction after its initialization steps.

    /// <summary>The probability of exchanging a gene at an eligible position.</summary>
    public double ExchangeProbability { get; } // The probability of exchanging a gene at an eligible position.

    /// <summary>Combines two parent representations using the configured crossover.</summary>
    /// <param name="firstParent">First parent supplied to crossover.</param>
    /// <param name="secondParent">Second parent supplied to crossover.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The offspring produced by crossover.</returns>
    public GeneticOffspringPair<T[]> Crossover( // Combines two parent representations using the configured crossover.
        T[] firstParent, // First parent supplied to crossover.
        T[] secondParent, // Second parent supplied to crossover.
        IOptimizationProblem<T[]> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random) // Run-owned random source available to the operation.
    {
        OnePointGeneticCrossoverMethod<T>.ValidateParents(
            firstParent,
            secondParent,
            random);

        T[] firstChild = (T[])firstParent.Clone();
        T[] secondChild = (T[])secondParent.Clone();

        for (int index = 0;
             index < firstParent.Length;
             index++)
        {
            if (random.NextDouble() < ExchangeProbability)
            {
                firstChild[index] = secondParent[index];
                secondChild[index] = firstParent[index];
            }
        }

        return new(firstChild, secondChild);
    }
}
