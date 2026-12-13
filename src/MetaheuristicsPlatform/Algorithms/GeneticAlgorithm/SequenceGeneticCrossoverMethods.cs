using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Keep the following types in the MetaheuristicsPlatform.Algorithms.GeneticAlgorithm namespace.

/// <summary>Classical one-point crossover for equal-length array representations.</summary>
public sealed class OnePointGeneticCrossoverMethod<T> : // Keep the state and operations for OnePointGeneticCrossoverMethod together.
    IGeneticCrossoverMethod<T[]> // Provide the IGeneticCrossoverMethod<T[]> contract through this implementation.
{ // Keep the implementation and owned state for OnePointGeneticCrossoverMethod within this type.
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
    { // Prepare the local state needed to produce the result of Crossover.
        ValidateParents(firstParent, secondParent, random); // Check the preconditions enforced by ValidateParents before continuing.

        T[] firstChild = (T[])firstParent.Clone(); // Keep the first child local to the operation that uses it below.
        T[] secondChild = (T[])secondParent.Clone(); // Keep the second child local to the operation that uses it below.

        if (firstParent.Length < 2) // Enter this case when the value reaches the lower side of the comparison boundary.
            return new(firstChild, secondChild); // Package the values below in the result type declared by this method.

        int cut = // Keep the cut local to the operation that uses it below.
            random.NextInt32(1, firstParent.Length); // Draw an integer from the current random source.

        for (int index = cut; // Process the indexed range using index to select the current entry.
             index < firstParent.Length; // Keep this pass within the range ending at firstParent.Length.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            firstChild[index] = secondParent[index]; // Store this step's value in the selected entry of firstChild.
            secondChild[index] = firstParent[index]; // Store this step's value in the selected entry of secondChild.
        } // Finish the current indexed update before advancing index.

        return new(firstChild, secondChild); // Package the values below in the result type declared by this method.
    } // End Crossover after resolving its result or failure path.

    internal static void ValidateParents( // Check the supplied state or options before letting downstream operations use them.
        T[] firstParent, // Receive the first parent through the T[] contract.
        T[] secondParent, // Receive the second parent through the T[] contract.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Check the preconditions handled by ValidateParents.
        ArgumentNullException.ThrowIfNull(firstParent); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(secondParent); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (firstParent.Length != secondParent.Length) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Sequence crossover requires parents with equal lengths."); // Supply this fixed value at argument 1 of ArgumentException.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up OnePointGeneticCrossoverMethod.

/// <summary>Classical two-point crossover for equal-length array representations.</summary>
public sealed class TwoPointGeneticCrossoverMethod<T> : // Keep the state and operations for TwoPointGeneticCrossoverMethod together.
    IGeneticCrossoverMethod<T[]> // Provide the IGeneticCrossoverMethod<T[]> contract through this implementation.
{ // Keep the implementation and owned state for TwoPointGeneticCrossoverMethod within this type.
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
    { // Prepare the local state needed to produce the result of Crossover.
        OnePointGeneticCrossoverMethod<T>.ValidateParents( // Check the preconditions enforced by ValidateParents before continuing.
            firstParent, // Supply firstParent as input 1 to ValidateParents.
            secondParent, // Supply secondParent as input 2 to ValidateParents.
            random); // Pass the caller's random stream to ValidateParents.

        T[] firstChild = (T[])firstParent.Clone(); // Keep the first child local to the operation that uses it below.
        T[] secondChild = (T[])secondParent.Clone(); // Keep the second child local to the operation that uses it below.

        if (firstParent.Length < 2) // Enter this case when the value reaches the lower side of the comparison boundary.
            return new(firstChild, secondChild); // Package the values below in the result type declared by this method.

        int left = // Keep the left local to the operation that uses it below.
            random.NextInt32(firstParent.Length - 1); // Draw an integer from the current random source.

        int right = // Keep the right local to the operation that uses it below.
            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                left + 1, // Set the inclusive lower endpoint of the integer draw.
                firstParent.Length + 1); // Set the exclusive upper endpoint of the integer draw.

        for (int index = left; // Process the indexed range using index to select the current entry.
             index < right; // Keep this pass within the range ending at right.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            firstChild[index] = secondParent[index]; // Store this step's value in the selected entry of firstChild.
            secondChild[index] = firstParent[index]; // Store this step's value in the selected entry of secondChild.
        } // Finish the current indexed update before advancing index.

        return new(firstChild, secondChild); // Package the values below in the result type declared by this method.
    } // End Crossover after resolving its result or failure path.
} // End the scope of the members that make up TwoPointGeneticCrossoverMethod.

/// <summary>Uniform crossover with an explicit per-locus exchange probability.</summary>
public sealed class UniformGeneticCrossoverMethod<T> : // Keep the state and operations for UniformGeneticCrossoverMethod together.
    IGeneticCrossoverMethod<T[]> // Provide the IGeneticCrossoverMethod<T[]> contract through this implementation.
{ // Keep the implementation and owned state for UniformGeneticCrossoverMethod within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="exchangeProbability">Probability of exchanging a coordinate between parents.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public UniformGeneticCrossoverMethod( // Initializes the component with the supplied settings.
        double exchangeProbability = 0.5) // Probability of exchanging a coordinate between parents.
    { // Establish the initial state of UniformGeneticCrossoverMethod.
        if (!double.IsFinite(exchangeProbability) || // Reject the invalid input or state before the remaining operation can use it.
            exchangeProbability < 0.0 || // Allow this condition as an alternative to the preceding predicate.
            exchangeProbability > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(exchangeProbability)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        ExchangeProbability = exchangeProbability; // Set the exchange probability for later work on this path.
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
    { // Prepare the local state needed to produce the result of Crossover.
        OnePointGeneticCrossoverMethod<T>.ValidateParents( // Check the preconditions enforced by ValidateParents before continuing.
            firstParent, // Supply firstParent as input 1 to ValidateParents.
            secondParent, // Supply secondParent as input 2 to ValidateParents.
            random); // Pass the caller's random stream to ValidateParents.

        T[] firstChild = (T[])firstParent.Clone(); // Keep the first child local to the operation that uses it below.
        T[] secondChild = (T[])secondParent.Clone(); // Keep the second child local to the operation that uses it below.

        for (int index = 0; // Process the indexed range using index to select the current entry.
             index < firstParent.Length; // Keep this pass within the range ending at firstParent.Length.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            if (random.NextDouble() < ExchangeProbability) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that depends on this condition within the guarded path.
                firstChild[index] = secondParent[index]; // Store this step's value in the selected entry of firstChild.
                secondChild[index] = firstParent[index]; // Store this step's value in the selected entry of secondChild.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the current indexed update before advancing index.

        return new(firstChild, secondChild); // Package the values below in the result type declared by this method.
    } // End Crossover after resolving its result or failure path.
} // End the scope of the members that make up UniformGeneticCrossoverMethod.
