using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.GeneticAlgorithm;

/// <summary>
/// Bounded Simulated Binary Crossover (SBX) for real-valued arrays.
/// The bounded formulas follow the widely used NSGA-II form while preserving the original SBX semantics.
/// </summary>
public sealed class BoundedSimulatedBinaryGeneticCrossoverMethod :
    IGeneticCrossoverMethod<double[]>
{ // Keep the implementation and owned state for BoundedSimulatedBinaryGeneticCrossoverMethod within this type.
    private readonly double[] _lowerBounds;
    private readonly double[] _upperBounds;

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
        ArgumentNullException.ThrowIfNull(lowerBounds);
        ArgumentNullException.ThrowIfNull(upperBounds);

        if (lowerBounds.Count != upperBounds.Count)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Lower and upper bound vectors must have equal lengths.");
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(distributionIndex) || distributionIndex < 0.0)
            throw new ArgumentOutOfRangeException(nameof(distributionIndex));

        if (!double.IsFinite(perVariableCrossoverProbability) ||
            perVariableCrossoverProbability < 0.0 ||
            perVariableCrossoverProbability > 1.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(perVariableCrossoverProbability));
        } // Keep the validation failure inside the guard condition.

        _lowerBounds = lowerBounds.ToArray();
        _upperBounds = upperBounds.ToArray();

        for (int index = 0;
             index < _lowerBounds.Length; // Keep this pass within the range ending at _lowerBounds.Length.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            if (!double.IsFinite(_lowerBounds[index]) ||
                !double.IsFinite(_upperBounds[index]) ||
                _lowerBounds[index] > _upperBounds[index])
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Bounds must be finite and lower <= upper.");
            } // Keep the validation failure inside the guard condition.
        } // Finish the current indexed update before advancing index.

        DistributionIndex = distributionIndex;
        PerVariableCrossoverProbability =
            perVariableCrossoverProbability;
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
        ArgumentNullException.ThrowIfNull(firstParent);
        ArgumentNullException.ThrowIfNull(secondParent);
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (firstParent.Length != secondParent.Length ||
            firstParent.Length != _lowerBounds.Length)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "SBX parents and bound vectors must have equal lengths.");
        } // Continue into the operation only when the guard permits it.

        ValidateInsideBounds(firstParent);
        ValidateInsideBounds(secondParent);

        double[] firstChild = (double[])firstParent.Clone();
        double[] secondChild = (double[])secondParent.Clone();

        double exponent =
            1.0 / (DistributionIndex + 1.0);

        for (int index = 0;
             index < firstParent.Length; // Keep this pass within the range ending at firstParent.Length.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            if (random.NextDouble() >= PerVariableCrossoverProbability)
                continue; // Leave this entry out of the remaining work for the current pass.

            double parentA = firstParent[index];
            double parentB = secondParent[index];
            double lower = _lowerBounds[index]; // Read the lower bound from the relevant indexed position.
            double upper = _upperBounds[index]; // Read the upper bound from the relevant indexed position.

            if (lower == upper ||
                Math.Abs(parentA - parentB) <= 1e-14)
            {
                firstChild[index] = lower == upper ? lower : parentA; // Store this step's value in the selected entry of firstChild.
                secondChild[index] = lower == upper ? lower : parentB; // Store this step's value in the selected entry of secondChild.
                continue; // Leave this entry out of the remaining work for the current pass.
            }

            double y1 = Math.Min(parentA, parentB);
            double y2 = Math.Max(parentA, parentB);
            double randomValue = random.NextDouble();

            double beta =
                1.0 +
                2.0 * (y1 - lower) / (y2 - y1);

            double alpha =
                2.0 -
                Math.Pow(beta, -(DistributionIndex + 1.0));

            double betaQ =
                randomValue <= 1.0 / alpha // Resolve beta q using the condition that selects the appropriate value.
                    ? Math.Pow(randomValue * alpha, exponent)
                    : Math.Pow(1.0 / (2.0 - randomValue * alpha), exponent);

            double childLow =
                0.5 *
                ((y1 + y2) - betaQ * (y2 - y1));

            beta =
                1.0 +
                2.0 * (upper - y2) / (y2 - y1);

            alpha =
                2.0 -
                Math.Pow(beta, -(DistributionIndex + 1.0));

            betaQ =
                randomValue <= 1.0 / alpha
                    ? Math.Pow(randomValue * alpha, exponent)
                    : Math.Pow(1.0 / (2.0 - randomValue * alpha), exponent);

            double childHigh =
                0.5 *
                ((y1 + y2) + betaQ * (y2 - y1));

            childLow = Math.Clamp(childLow, lower, upper);
            childHigh = Math.Clamp(childHigh, lower, upper);

            if (random.NextDouble() < 0.5)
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

    private void ValidateInsideBounds(
        IReadOnlyList<double> values) // Use the coordinate values supplied by the caller.
    { // Check the preconditions handled by ValidateInsideBounds.
        for (int index = 0;
             index < values.Count; // Keep this pass within the range ending at values.Count.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            double value = values[index];

            if (!double.IsFinite(value) ||
                value < _lowerBounds[index] ||
                value > _upperBounds[index])
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(values),
                    "SBX requires finite parents inside the configured bounds.");
            } // Keep the validation failure inside the guard condition.
        } // Finish the current indexed update before advancing index.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up BoundedSimulatedBinaryGeneticCrossoverMethod.
