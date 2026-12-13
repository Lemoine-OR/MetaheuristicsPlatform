using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Keep the following types in the MetaheuristicsPlatform.Algorithms.GeneticAlgorithm namespace.

/// <summary>
/// Bounded Simulated Binary Crossover (SBX) for real-valued arrays.
/// The bounded formulas follow the widely used NSGA-II form while preserving the original SBX semantics.
/// </summary>
public sealed class BoundedSimulatedBinaryGeneticCrossoverMethod : // Keep the state and operations for BoundedSimulatedBinaryGeneticCrossoverMethod together.
    IGeneticCrossoverMethod<double[]> // Provide the IGeneticCrossoverMethod<double[]> contract through this implementation.
{ // Keep the implementation and owned state for BoundedSimulatedBinaryGeneticCrossoverMethod within this type.
    private readonly double[] _lowerBounds; // Keep the lower bounds as state owned by this type.
    private readonly double[] _upperBounds; // Keep the upper bounds as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="lowerBounds">Lower bounds for the candidate coordinates.</param>
    /// <param name="upperBounds">Upper bounds for the candidate coordinates.</param>
    /// <param name="distributionIndex">Distribution index controlling the spread of the variation operator.</param>
    /// <param name="perVariableCrossoverProbability">Probability of attempting crossover at each coordinate.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public BoundedSimulatedBinaryGeneticCrossoverMethod( // Initializes the component with the supplied settings.
        IReadOnlyList<double> lowerBounds, // Lower bounds for the candidate coordinates.
        IReadOnlyList<double> upperBounds, // Upper bounds for the candidate coordinates.
        double distributionIndex = 20.0, // Distribution index controlling the spread of the variation operator.
        double perVariableCrossoverProbability = 0.5) // Probability of attempting crossover at each coordinate.
    { // Establish the initial state of BoundedSimulatedBinaryGeneticCrossoverMethod.
        ArgumentNullException.ThrowIfNull(lowerBounds); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(upperBounds); // Apply the ThrowIfNull guard before using the current inputs.

        if (lowerBounds.Count != upperBounds.Count) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Lower and upper bound vectors must have equal lengths."); // Supply this fixed value at argument 1 of ArgumentException.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(distributionIndex) || distributionIndex < 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(distributionIndex)); // Stop this path and report the exception instead of returning a partial result.

        if (!double.IsFinite(perVariableCrossoverProbability) || // Reject the invalid input or state before the remaining operation can use it.
            perVariableCrossoverProbability < 0.0 || // Allow this condition as an alternative to the preceding predicate.
            perVariableCrossoverProbability > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(perVariableCrossoverProbability)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        _lowerBounds = lowerBounds.ToArray(); // Replace the lower bounds with the value returned by ToArray.
        _upperBounds = upperBounds.ToArray(); // Replace the upper bounds with the value returned by ToArray.

        for (int index = 0; // Process the indexed range using index to select the current entry.
             index < _lowerBounds.Length; // Keep this pass within the range ending at _lowerBounds.Length.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            if (!double.IsFinite(_lowerBounds[index]) || // Reject the invalid input or state before the remaining operation can use it.
                !double.IsFinite(_upperBounds[index]) || // Allow this alternative condition to satisfy the check.
                _lowerBounds[index] > _upperBounds[index]) // Allow this final alternative to satisfy the branch condition.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Bounds must be finite and lower <= upper."); // Supply this fixed value at argument 1 of ArgumentException.
            } // Keep the validation failure inside the guard condition.
        } // Finish the current indexed update before advancing index.

        DistributionIndex = distributionIndex; // Set the distribution index for later work on this path.
        PerVariableCrossoverProbability = // Set the per variable crossover probability for later work on this path.
            perVariableCrossoverProbability; // Use this value for the per variable crossover probability update.
    } // Complete BoundedSimulatedBinaryGeneticCrossoverMethod construction after its initialization steps.

    /// <summary>Index governing the spread of the variation distribution.</summary>
    public double DistributionIndex { get; } // Index governing the spread of the variation distribution.
    /// <summary>Probability of attempting crossover at each coordinate.</summary>
    public double PerVariableCrossoverProbability { get; } // Probability of attempting crossover at each coordinate.

    /// <summary>Combines two parent representations using the configured crossover.</summary>
    /// <param name="firstParent">First parent supplied to crossover.</param>
    /// <param name="secondParent">Second parent supplied to crossover.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The offspring produced by crossover.</returns>
    public GeneticOffspringPair<double[]> Crossover( // Combines two parent representations using the configured crossover.
        double[] firstParent, // First parent supplied to crossover.
        double[] secondParent, // Second parent supplied to crossover.
        IOptimizationProblem<double[]> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Prepare the local state needed to produce the result of Crossover.
        ArgumentNullException.ThrowIfNull(firstParent); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(secondParent); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (firstParent.Length != secondParent.Length || // Reject the invalid input or state before the remaining operation can use it.
            firstParent.Length != _lowerBounds.Length) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "SBX parents and bound vectors must have equal lengths."); // Supply this fixed value at argument 1 of ArgumentException.
        } // Continue into the operation only when the guard permits it.

        ValidateInsideBounds(firstParent); // Check the preconditions enforced by ValidateInsideBounds before continuing.
        ValidateInsideBounds(secondParent); // Check the preconditions enforced by ValidateInsideBounds before continuing.

        double[] firstChild = (double[])firstParent.Clone(); // Keep the first child local to the operation that uses it below.
        double[] secondChild = (double[])secondParent.Clone(); // Keep the second child local to the operation that uses it below.

        double exponent = // Keep the exponent local to the operation that uses it below.
            1.0 / (DistributionIndex + 1.0); // Provide the initial value for the exponent.

        for (int index = 0; // Process the indexed range using index to select the current entry.
             index < firstParent.Length; // Keep this pass within the range ending at firstParent.Length.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            if (random.NextDouble() >= PerVariableCrossoverProbability) // Enter this case when the value reaches the upper side of the comparison boundary.
                continue; // Leave this entry out of the remaining work for the current pass.

            double parentA = firstParent[index]; // Keep the parent a local to the operation that uses it below.
            double parentB = secondParent[index]; // Keep the parent b local to the operation that uses it below.
            double lower = _lowerBounds[index]; // Read the lower bound from the relevant indexed position.
            double upper = _upperBounds[index]; // Read the upper bound from the relevant indexed position.

            if (lower == upper || // Take this branch when any of the stated alternatives holds.
                Math.Abs(parentA - parentB) <= 1e-14) // Use the magnitude so the sign does not affect this quantity.
            { // Keep the work that depends on this condition within the guarded path.
                firstChild[index] = lower == upper ? lower : parentA; // Store this step's value in the selected entry of firstChild.
                secondChild[index] = lower == upper ? lower : parentB; // Store this step's value in the selected entry of secondChild.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Rejoin the enclosing operation after handling this condition.

            double y1 = Math.Min(parentA, parentB); // Keep the y1 local to the operation that uses it below.
            double y2 = Math.Max(parentA, parentB); // Keep the y2 local to the operation that uses it below.
            double randomValue = random.NextDouble(); // Keep the random value local to the operation that uses it below.

            double beta = // Keep the beta local to the operation that uses it below.
                1.0 + // Include this value in the accumulated sum.
                2.0 * (y1 - lower) / (y2 - y1); // Add this contribution to the preceding terms.

            double alpha = // Keep the alpha local to the operation that uses it below.
                2.0 - // Use this value as the starting value of the difference.
                Math.Pow(beta, -(DistributionIndex + 1.0)); // Subtract this value from the first term.

            double betaQ = // Keep the beta q local to the operation that uses it below.
                randomValue <= 1.0 / alpha // Resolve beta q using the condition that selects the appropriate value.
                    ? Math.Pow(randomValue * alpha, exponent) // Use this value when the preceding condition holds.
                    : Math.Pow(1.0 / (2.0 - randomValue * alpha), exponent); // Use this alternative when the preceding condition fails.

            double childLow = // Keep the child low local to the operation that uses it below.
                0.5 * // Use this value as a factor in the product.
                ((y1 + y2) - betaQ * (y2 - y1)); // Use this value as a factor in the product.

            beta = // Set the beta for later work on this path.
                1.0 + // Include this value in the accumulated sum.
                2.0 * (upper - y2) / (y2 - y1); // Add this contribution to the preceding terms.

            alpha = // Set the alpha for later work on this path.
                2.0 - // Use this value as the starting value of the difference.
                Math.Pow(beta, -(DistributionIndex + 1.0)); // Subtract this value from the first term.

            betaQ = // Set the beta q for later work on this path.
                randomValue <= 1.0 / alpha // Select the next beta q through the condition below.
                    ? Math.Pow(randomValue * alpha, exponent) // Use this value when the preceding condition holds.
                    : Math.Pow(1.0 / (2.0 - randomValue * alpha), exponent); // Use this alternative when the preceding condition fails.

            double childHigh = // Keep the child high local to the operation that uses it below.
                0.5 * // Use this value as a factor in the product.
                ((y1 + y2) + betaQ * (y2 - y1)); // Use this value as a factor in the product.

            childLow = Math.Clamp(childLow, lower, upper); // Replace the child low with the value returned by Clamp.
            childHigh = Math.Clamp(childHigh, lower, upper); // Replace the child high with the value returned by Clamp.

            if (random.NextDouble() < 0.5) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that requires this condition separate from its alternative.
                firstChild[index] = childHigh; // Store this step's value in the selected entry of firstChild.
                secondChild[index] = childLow; // Store this step's value in the selected entry of secondChild.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                firstChild[index] = childLow; // Store this step's value in the selected entry of firstChild.
                secondChild[index] = childHigh; // Store this step's value in the selected entry of secondChild.
            } // Finish the alternative path before continuing.
        } // Finish the current indexed update before advancing index.

        return new(firstChild, secondChild); // Package the values below in the result type declared by this method.
    } // End Crossover after resolving its result or failure path.

    private void ValidateInsideBounds( // Check the supplied state or options before letting downstream operations use them.
        IReadOnlyList<double> values) // Use the coordinate values supplied by the caller.
    { // Check the preconditions handled by ValidateInsideBounds.
        for (int index = 0; // Process the indexed range using index to select the current entry.
             index < values.Count; // Keep this pass within the range ending at values.Count.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            double value = values[index]; // Keep the value local to the operation that uses it below.

            if (!double.IsFinite(value) || // Reject the invalid input or state before the remaining operation can use it.
                value < _lowerBounds[index] || // Allow this condition as an alternative to the preceding predicate.
                value > _upperBounds[index]) // Allow this final alternative to satisfy the branch condition.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(values), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                    "SBX requires finite parents inside the configured bounds."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
            } // Keep the validation failure inside the guard condition.
        } // Finish the current indexed update before advancing index.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up BoundedSimulatedBinaryGeneticCrossoverMethod.
