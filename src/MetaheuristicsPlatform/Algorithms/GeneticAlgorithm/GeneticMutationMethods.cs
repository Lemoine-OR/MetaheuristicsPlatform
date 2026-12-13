using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.GeneticAlgorithm;

/// <summary>Independent per-bit mutation for boolean arrays.</summary>
public sealed class BitFlipGeneticMutationMethod :
    IGeneticMutationMethod<bool[]>
{ // Keep the implementation and owned state for BitFlipGeneticMutationMethod within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="perBitProbability">Probability of attempting to flip each bit.</param>
    public BitFlipGeneticMutationMethod( // Initializes the component with the supplied settings.
        double perBitProbability) // Probability of attempting to flip each bit.
    { // Establish the initial state of BitFlipGeneticMutationMethod.
        ValidateProbability(
            perBitProbability,
            nameof(perBitProbability));

        PerBitProbability = perBitProbability;
    } // Complete BitFlipGeneticMutationMethod construction after its initialization steps.

    /// <summary>Probability of attempting mutation at each bit.</summary>
    public double PerBitProbability { get; } // Probability of attempting mutation at each bit.

    /// <summary>Applies the candidate mutation used by the genetic search.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The candidate produced by mutation.</returns>
    public bool[] Mutate( // Applies the candidate mutation used by the genetic search.
        bool[] solution, // Solution passed to the operation.
        IOptimizationProblem<bool[]> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Prepare the local state needed to produce the result of Mutate.
        ArgumentNullException.ThrowIfNull(solution);
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        for (int index = 0;
             index < solution.Length; // Keep this pass within the range ending at solution.Length.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            if (random.NextDouble() < PerBitProbability)
                solution[index] = !solution[index]; // Write the indexed entry from the solution representation into its indexed slot.
        } // Finish the current indexed update before advancing index.

        return solution; // Return the solution representation to the caller.
    } // End Mutate after resolving its result or failure path.

    internal static void ValidateProbability(
        double probability,
        string parameterName)
    { // Check the preconditions handled by ValidateProbability.
        if (!double.IsFinite(probability) ||
            probability < 0.0 ||
            probability > 1.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(parameterName);
        } // Keep the validation failure inside the guard condition.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up BitFlipGeneticMutationMethod.

/// <summary>
/// Per-gene uniform random resetting for bounded integer vectors.
/// Bounds use an inclusive lower endpoint and an exclusive upper endpoint.
/// </summary>
public sealed class IntegerRandomResetGeneticMutationMethod :
    IGeneticMutationMethod<int[]>
{ // Keep the implementation and owned state for IntegerRandomResetGeneticMutationMethod within this type.
    private readonly int[] _inclusiveLowerBounds;
    private readonly int[] _exclusiveUpperBounds;

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="inclusiveLowerBounds">Inclusive lower bounds for the integer coordinates.</param>
    /// <param name="exclusiveUpperBounds">Exclusive upper bounds for the integer coordinates.</param>
    /// <param name="perGeneProbability">Probability of attempting mutation at each gene.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public IntegerRandomResetGeneticMutationMethod( // Initializes the component with the supplied settings.
        IReadOnlyList<int> inclusiveLowerBounds, // Inclusive lower bounds for the integer coordinates.
        IReadOnlyList<int> exclusiveUpperBounds, // Exclusive upper bounds for the integer coordinates.
        double perGeneProbability) // Probability of attempting mutation at each gene.
    { // Establish the initial state of IntegerRandomResetGeneticMutationMethod.
        ArgumentNullException.ThrowIfNull(inclusiveLowerBounds);
        ArgumentNullException.ThrowIfNull(exclusiveUpperBounds);

        if (inclusiveLowerBounds.Count != exclusiveUpperBounds.Count)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Integer mutation bound vectors must have equal lengths.");
        } // Continue into the operation only when the guard permits it.

        BitFlipGeneticMutationMethod.ValidateProbability(
            perGeneProbability,
            nameof(perGeneProbability));

        _inclusiveLowerBounds = inclusiveLowerBounds.ToArray();
        _exclusiveUpperBounds = exclusiveUpperBounds.ToArray();

        for (int index = 0;
             index < _inclusiveLowerBounds.Length; // Keep this pass within the range ending at _inclusiveLowerBounds.Length.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            if (_exclusiveUpperBounds[index] <=
                _inclusiveLowerBounds[index])
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Each integer mutation interval must be non-empty.");
            } // Continue into the operation only when the guard permits it.

            long intervalWidth =
                (long)_exclusiveUpperBounds[index] -
                _inclusiveLowerBounds[index];

            if (intervalWidth > int.MaxValue)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Each integer mutation interval width must fit the IRandomSource.NextInt32 contract.");
            } // Continue into the operation only when the guard permits it.
        } // Finish the current indexed update before advancing index.

        PerGeneProbability = perGeneProbability;
    } // Complete IntegerRandomResetGeneticMutationMethod construction after its initialization steps.

    /// <summary>Probability of attempting mutation at each gene.</summary>
    public double PerGeneProbability { get; } // Probability of attempting mutation at each gene.

    /// <summary>Applies the candidate mutation used by the genetic search.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The candidate produced by mutation.</returns>
    public int[] Mutate( // Applies the candidate mutation used by the genetic search.
        int[] solution, // Solution passed to the operation.
        IOptimizationProblem<int[]> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Prepare the local state needed to produce the result of Mutate.
        ArgumentNullException.ThrowIfNull(solution);
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (solution.Length != _inclusiveLowerBounds.Length)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Integer solution and bound vectors must have equal lengths.",
                nameof(solution));
        } // Continue into the operation only when the guard permits it.

        for (int index = 0;
             index < solution.Length; // Keep this pass within the range ending at solution.Length.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            int lower = _inclusiveLowerBounds[index]; // Read the lower bound from the relevant indexed position.
            int upper = _exclusiveUpperBounds[index]; // Read the upper bound from the relevant indexed position.
            int current = solution[index]; // Read the incumbent solution from the relevant indexed position.

            if (current < lower || current >= upper)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(solution),
                    "Integer mutation requires the current solution inside configured bounds.");
            } // Continue into the operation only when the guard permits it.

            if (random.NextDouble() >= PerGeneProbability)
                continue; // Leave this entry out of the remaining work for the current pass.

            int range = checked(upper - lower);

            if (range <= 1)
                continue; // Leave this entry out of the remaining work for the current pass.

            int currentOffset = current - lower;
            int sampled = random.NextInt32(range - 1);
            int newOffset =
                sampled >= currentOffset // Resolve new offset using the condition that selects the appropriate value.
                    ? sampled + 1
                    : sampled;

            solution[index] = lower + newOffset; // Write the indexed entry from the solution representation into its indexed slot.
        } // Finish the current indexed update before advancing index.

        return solution; // Return the solution representation to the caller.
    } // End Mutate after resolving its result or failure path.
} // End the scope of the members that make up IntegerRandomResetGeneticMutationMethod.

/// <summary>Swaps two distinct positions in an array once per mutation invocation.</summary>
public sealed class SwapGeneticMutationMethod<T> :
    IGeneticMutationMethod<T[]>
{ // Keep the implementation and owned state for SwapGeneticMutationMethod within this type.
    /// <summary>Applies the candidate mutation used by the genetic search.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The candidate produced by mutation.</returns>
    public T[] Mutate( // Applies the candidate mutation used by the genetic search.
        T[] solution, // Solution passed to the operation.
        IOptimizationProblem<T[]> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Prepare the local state needed to produce the result of Mutate.
        ArgumentNullException.ThrowIfNull(solution);
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (solution.Length < 2)
            return solution; // Return the solution representation to the caller.

        int first = random.NextInt32(solution.Length);
        int second = random.NextInt32(solution.Length - 1);

        if (second >= first)
            second++;

        (solution[first], solution[second]) =
            (solution[second], solution[first]);

        return solution; // Return the solution representation to the caller.
    } // End Mutate after resolving its result or failure path.
} // End the scope of the members that make up SwapGeneticMutationMethod.

/// <summary>Reverses one non-empty contiguous segment once per mutation invocation.</summary>
public sealed class InversionGeneticMutationMethod<T> :
    IGeneticMutationMethod<T[]>
{ // Keep the implementation and owned state for InversionGeneticMutationMethod within this type.
    /// <summary>Applies the candidate mutation used by the genetic search.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The candidate produced by mutation.</returns>
    public T[] Mutate( // Applies the candidate mutation used by the genetic search.
        T[] solution, // Solution passed to the operation.
        IOptimizationProblem<T[]> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Prepare the local state needed to produce the result of Mutate.
        ArgumentNullException.ThrowIfNull(solution);
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (solution.Length < 2)
            return solution; // Return the solution representation to the caller.

        int left = random.NextInt32(solution.Length - 1);
        int right =
            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                left + 1, // Set the inclusive lower endpoint of the integer draw.
                solution.Length + 1); // Set the exclusive upper endpoint of the integer draw.

        int low = left;
        int high = right - 1;

        while (low < high)
        { // Perform one pass while the loop condition still permits progress.
            (solution[low], solution[high]) =
                (solution[high], solution[low]);
            low++;
            high--;
        } // Return to the condition before attempting another pass.

        return solution; // Return the solution representation to the caller.
    } // End Mutate after resolving its result or failure path.
} // End the scope of the members that make up InversionGeneticMutationMethod.

/// <summary>
/// Independent bounded Gaussian mutation for real vectors, using projection to configured bounds.
/// </summary>
public sealed class BoundedGaussianGeneticMutationMethod :
    IGeneticMutationMethod<double[]>
{ // Keep the implementation and owned state for BoundedGaussianGeneticMutationMethod within this type.
    private readonly double[] _lowerBounds;
    private readonly double[] _upperBounds;

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="lowerBounds">Lower bounds for the candidate coordinates.</param>
    /// <param name="upperBounds">Upper bounds for the candidate coordinates.</param>
    /// <param name="standardDeviation">Spread of the Gaussian perturbation.</param>
    /// <param name="perGeneProbability">Probability of attempting mutation at each gene.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public BoundedGaussianGeneticMutationMethod( // Initializes the component with the supplied settings.
        IReadOnlyList<double> lowerBounds, // Lower bounds for the candidate coordinates.
        IReadOnlyList<double> upperBounds, // Upper bounds for the candidate coordinates.
        double standardDeviation, // Spread of the Gaussian perturbation.
        double perGeneProbability) // Probability of attempting mutation at each gene.
    { // Establish the initial state of BoundedGaussianGeneticMutationMethod.
        (_lowerBounds, _upperBounds) =
            RealMutationUtilities.CopyAndValidateBounds(
                lowerBounds,
                upperBounds);

        if (!double.IsFinite(standardDeviation) || standardDeviation < 0.0)
            throw new ArgumentOutOfRangeException(nameof(standardDeviation));

        BitFlipGeneticMutationMethod.ValidateProbability(
            perGeneProbability,
            nameof(perGeneProbability));

        StandardDeviation = standardDeviation;
        PerGeneProbability = perGeneProbability;
    } // Complete BoundedGaussianGeneticMutationMethod construction after its initialization steps.

    /// <summary>Spread of the sampling distribution.</summary>
    public double StandardDeviation { get; } // Spread of the sampling distribution.
    /// <summary>Probability of attempting mutation at each gene.</summary>
    public double PerGeneProbability { get; } // Probability of attempting mutation at each gene.

    /// <summary>Applies the candidate mutation used by the genetic search.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The candidate produced by mutation.</returns>
    public double[] Mutate( // Applies the candidate mutation used by the genetic search.
        double[] solution, // Solution passed to the operation.
        IOptimizationProblem<double[]> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Prepare the local state needed to produce the result of Mutate.
        RealMutationUtilities.ValidateSolution(
            solution, // Pass the solution representation to ValidateSolution.
            _lowerBounds,
            _upperBounds,
            random); // Pass the caller's random stream to ValidateSolution.

        for (int index = 0;
             index < solution.Length; // Keep this pass within the range ending at solution.Length.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            if (random.NextDouble() >= PerGeneProbability)
                continue; // Leave this entry out of the remaining work for the current pass.

            if (_lowerBounds[index] == _upperBounds[index])
            {
                solution[index] = _lowerBounds[index]; // Load the indexed entry from the solution representation from the selected buffer position.
                continue; // Leave this entry out of the remaining work for the current pass.
            }

            double z =
                RealMutationUtilities.NextStandardNormal(random);

            solution[index] = // Write the indexed entry from the solution representation into its indexed slot.
                Math.Clamp( // Project the value into the lower and upper limits supplied below.
                    solution[index] + StandardDeviation * z, // Include the indexed entry from the solution representation as an additive contribution.
                    _lowerBounds[index], // Supply the smallest value admitted by the projection.
                    _upperBounds[index]); // Supply the largest value admitted by the projection.
        } // Finish the current indexed update before advancing index.

        return solution; // Return the solution representation to the caller.
    } // End Mutate after resolving its result or failure path.
} // End the scope of the members that make up BoundedGaussianGeneticMutationMethod.

/// <summary>Bounded polynomial mutation for real vectors.</summary>
public sealed class BoundedPolynomialGeneticMutationMethod :
    IGeneticMutationMethod<double[]>
{ // Keep the implementation and owned state for BoundedPolynomialGeneticMutationMethod within this type.
    private readonly double[] _lowerBounds;
    private readonly double[] _upperBounds;

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="lowerBounds">Lower bounds for the candidate coordinates.</param>
    /// <param name="upperBounds">Upper bounds for the candidate coordinates.</param>
    /// <param name="distributionIndex">Distribution index controlling the spread of the variation operator.</param>
    /// <param name="perGeneProbability">Probability of attempting mutation at each gene.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public BoundedPolynomialGeneticMutationMethod( // Initializes the component with the supplied settings.
        IReadOnlyList<double> lowerBounds, // Lower bounds for the candidate coordinates.
        IReadOnlyList<double> upperBounds, // Upper bounds for the candidate coordinates.
        double distributionIndex = 20.0, // Distribution index controlling the spread of the variation operator.
        double perGeneProbability = 0.01) // Probability of attempting mutation at each gene.
    { // Establish the initial state of BoundedPolynomialGeneticMutationMethod.
        (_lowerBounds, _upperBounds) =
            RealMutationUtilities.CopyAndValidateBounds(
                lowerBounds,
                upperBounds);

        if (!double.IsFinite(distributionIndex) || distributionIndex < 0.0)
            throw new ArgumentOutOfRangeException(nameof(distributionIndex));

        BitFlipGeneticMutationMethod.ValidateProbability(
            perGeneProbability,
            nameof(perGeneProbability));

        DistributionIndex = distributionIndex;
        PerGeneProbability = perGeneProbability;
    } // Complete BoundedPolynomialGeneticMutationMethod construction after its initialization steps.

    /// <summary>Index governing the spread of the variation distribution.</summary>
    public double DistributionIndex { get; } // Index governing the spread of the variation distribution.
    /// <summary>Probability of attempting mutation at each gene.</summary>
    public double PerGeneProbability { get; } // Probability of attempting mutation at each gene.

    /// <summary>Applies the candidate mutation used by the genetic search.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The candidate produced by mutation.</returns>
    public double[] Mutate( // Applies the candidate mutation used by the genetic search.
        double[] solution, // Solution passed to the operation.
        IOptimizationProblem<double[]> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Prepare the local state needed to produce the result of Mutate.
        RealMutationUtilities.ValidateSolution(
            solution, // Pass the solution representation to ValidateSolution.
            _lowerBounds,
            _upperBounds,
            random); // Pass the caller's random stream to ValidateSolution.

        double mutationPower =
            1.0 / (DistributionIndex + 1.0);

        for (int index = 0;
             index < solution.Length; // Keep this pass within the range ending at solution.Length.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            if (random.NextDouble() >= PerGeneProbability)
                continue; // Leave this entry out of the remaining work for the current pass.

            double lower = _lowerBounds[index]; // Read the lower bound from the relevant indexed position.
            double upper = _upperBounds[index]; // Read the upper bound from the relevant indexed position.

            if (lower == upper)
            {
                solution[index] = lower; // Write the indexed entry from the solution representation into its indexed slot.
                continue; // Leave this entry out of the remaining work for the current pass.
            }

            double value = solution[index];
            double range = upper - lower;
            double delta1 = (value - lower) / range;
            double delta2 = (upper - value) / range;
            double randomValue = random.NextDouble();
            double deltaQ;

            if (randomValue <= 0.5)
            { // Keep the work that requires this condition separate from its alternative.
                double xy = 1.0 - delta1;
                double term =
                    2.0 * randomValue +
                    (1.0 - 2.0 * randomValue) *
                    Math.Pow(xy, DistributionIndex + 1.0);

                deltaQ =
                    Math.Pow(term, mutationPower) - 1.0;
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                double xy = 1.0 - delta2;
                double term =
                    2.0 * (1.0 - randomValue) +
                    2.0 * (randomValue - 0.5) *
                    Math.Pow(xy, DistributionIndex + 1.0);

                deltaQ =
                    1.0 - Math.Pow(term, mutationPower);
            } // Finish the alternative path before continuing.

            solution[index] = // Write the indexed entry from the solution representation into its indexed slot.
                Math.Clamp( // Project the value into the lower and upper limits supplied below.
                    value + deltaQ * range, // Project this proposed value into the permitted interval.
                    lower, // Pass the lower bound to Clamp.
                    upper); // Pass the upper bound to Clamp.
        } // Finish the current indexed update before advancing index.

        return solution; // Return the solution representation to the caller.
    } // End Mutate after resolving its result or failure path.
} // End the scope of the members that make up BoundedPolynomialGeneticMutationMethod.

internal static class RealMutationUtilities
{ // Keep the implementation and owned state for RealMutationUtilities within this type.
    public static (double[] Lower,double[] Upper) CopyAndValidateBounds(
        IReadOnlyList<double> lowerBounds,
        IReadOnlyList<double> upperBounds)
    { // Perform this transfer without exposing intermediate buffer state.
        ArgumentNullException.ThrowIfNull(lowerBounds);
        ArgumentNullException.ThrowIfNull(upperBounds);

        if (lowerBounds.Count != upperBounds.Count)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Real mutation bound vectors must have equal lengths.");
        } // Continue into the operation only when the guard permits it.

        double[] lower = lowerBounds.ToArray(); // Compute the lower bound once for the operations that follow.
        double[] upper = upperBounds.ToArray(); // Compute the upper bound once for the operations that follow.

        for (int index = 0;
             index < lower.Length; // Keep this pass within the range ending at lower.Length.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            if (!double.IsFinite(lower[index]) ||
                !double.IsFinite(upper[index]) ||
                lower[index] > upper[index])
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Real mutation bounds must be finite and lower <= upper.");
            } // Keep the validation failure inside the guard condition.
        } // Finish the current indexed update before advancing index.

        return (lower, upper);
    } // Finish the transfer before its destination is used by subsequent operations.

    public static void ValidateSolution(
        double[] solution, // Use the solution representation supplied by the caller.
        IReadOnlyList<double> lowerBounds,
        IReadOnlyList<double> upperBounds,
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Check the preconditions handled by ValidateSolution.
        ArgumentNullException.ThrowIfNull(solution);
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (solution.Length != lowerBounds.Count)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Real solution and bound vectors must have equal lengths.",
                nameof(solution));
        } // Continue into the operation only when the guard permits it.

        for (int index = 0;
             index < solution.Length; // Keep this pass within the range ending at solution.Length.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            if (!double.IsFinite(solution[index]) ||
                solution[index] < lowerBounds[index] ||
                solution[index] > upperBounds[index])
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(solution),
                    "Real mutation requires a finite solution inside configured bounds.");
            } // Keep the validation failure inside the guard condition.
        } // Finish the current indexed update before advancing index.
    } // Return normally once the applicable validation checks have passed.

    public static double NextStandardNormal(
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the local state needed to produce the result of NextStandardNormal.
        double u1 = 1.0 - random.NextDouble();
        double u2 = random.NextDouble();

        return Math.Sqrt(-2.0 * Math.Log(u1)) *
               Math.Cos(2.0 * Math.PI * u2);
    } // End NextStandardNormal after resolving its result or failure path.
} // End the scope of the members that make up RealMutationUtilities.
