using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Keep the following types in the MetaheuristicsPlatform.Algorithms.GeneticAlgorithm namespace.

/// <summary>Independent per-bit mutation for boolean arrays.</summary>
public sealed class BitFlipGeneticMutationMethod : // Keep the state and operations for BitFlipGeneticMutationMethod together.
    IGeneticMutationMethod<bool[]> // Provide the IGeneticMutationMethod<bool[]> contract through this implementation.
{ // Keep the implementation and owned state for BitFlipGeneticMutationMethod within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="perBitProbability">Probability of attempting to flip each bit.</param>
    public BitFlipGeneticMutationMethod( // Initializes the component with the supplied settings.
        double perBitProbability) // Probability of attempting to flip each bit.
    { // Establish the initial state of BitFlipGeneticMutationMethod.
        ValidateProbability( // Check the preconditions enforced by ValidateProbability before continuing.
            perBitProbability, // Supply perBitProbability as input 1 to ValidateProbability.
            nameof(perBitProbability)); // Use the value computed by nameof as an input to ValidateProbability.

        PerBitProbability = perBitProbability; // Set the per bit probability for later work on this path.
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
        ArgumentNullException.ThrowIfNull(solution); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        for (int index = 0; // Process the indexed range using index to select the current entry.
             index < solution.Length; // Keep this pass within the range ending at solution.Length.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            if (random.NextDouble() < PerBitProbability) // Enter this case when the value reaches the lower side of the comparison boundary.
                solution[index] = !solution[index]; // Write the indexed entry from the solution representation into its indexed slot.
        } // Finish the current indexed update before advancing index.

        return solution; // Return the solution representation to the caller.
    } // End Mutate after resolving its result or failure path.

    internal static void ValidateProbability( // Check the supplied state or options before letting downstream operations use them.
        double probability, // Receive the probability through the double contract.
        string parameterName) // Receive the parameter name through the string contract.
    { // Check the preconditions handled by ValidateProbability.
        if (!double.IsFinite(probability) || // Reject the invalid input or state before the remaining operation can use it.
            probability < 0.0 || // Allow this condition as an alternative to the preceding predicate.
            probability > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(parameterName); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up BitFlipGeneticMutationMethod.

/// <summary>
/// Per-gene uniform random resetting for bounded integer vectors.
/// Bounds use an inclusive lower endpoint and an exclusive upper endpoint.
/// </summary>
public sealed class IntegerRandomResetGeneticMutationMethod : // Keep the state and operations for IntegerRandomResetGeneticMutationMethod together.
    IGeneticMutationMethod<int[]> // Provide the IGeneticMutationMethod<int[]> contract through this implementation.
{ // Keep the implementation and owned state for IntegerRandomResetGeneticMutationMethod within this type.
    private readonly int[] _inclusiveLowerBounds; // Keep the inclusive lower bounds as state owned by this type.
    private readonly int[] _exclusiveUpperBounds; // Keep the exclusive upper bounds as state owned by this type.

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
        ArgumentNullException.ThrowIfNull(inclusiveLowerBounds); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(exclusiveUpperBounds); // Apply the ThrowIfNull guard before using the current inputs.

        if (inclusiveLowerBounds.Count != exclusiveUpperBounds.Count) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Integer mutation bound vectors must have equal lengths."); // Supply this fixed value at argument 1 of ArgumentException.
        } // Continue into the operation only when the guard permits it.

        BitFlipGeneticMutationMethod.ValidateProbability( // Check the preconditions enforced by ValidateProbability before continuing.
            perGeneProbability, // Supply perGeneProbability as input 1 to ValidateProbability.
            nameof(perGeneProbability)); // Use the value computed by nameof as an input to ValidateProbability.

        _inclusiveLowerBounds = inclusiveLowerBounds.ToArray(); // Replace the inclusive lower bounds with the value returned by ToArray.
        _exclusiveUpperBounds = exclusiveUpperBounds.ToArray(); // Replace the exclusive upper bounds with the value returned by ToArray.

        for (int index = 0; // Process the indexed range using index to select the current entry.
             index < _inclusiveLowerBounds.Length; // Keep this pass within the range ending at _inclusiveLowerBounds.Length.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            if (_exclusiveUpperBounds[index] <= // Reject the invalid input or state before the remaining operation can use it.
                _inclusiveLowerBounds[index]) // Use this value on the right side of the range comparison.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Each integer mutation interval must be non-empty."); // Supply this fixed value at argument 1 of ArgumentException.
            } // Continue into the operation only when the guard permits it.

            long intervalWidth = // Keep the interval width local to the operation that uses it below.
                (long)_exclusiveUpperBounds[index] - // Use this value as the starting value of the difference.
                _inclusiveLowerBounds[index]; // Subtract this value from the first term.

            if (intervalWidth > int.MaxValue) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Each integer mutation interval width must fit the IRandomSource.NextInt32 contract."); // Supply this fixed value at argument 1 of ArgumentException.
            } // Continue into the operation only when the guard permits it.
        } // Finish the current indexed update before advancing index.

        PerGeneProbability = perGeneProbability; // Set the per gene probability for later work on this path.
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
        ArgumentNullException.ThrowIfNull(solution); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (solution.Length != _inclusiveLowerBounds.Length) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Integer solution and bound vectors must have equal lengths.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(solution)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        for (int index = 0; // Process the indexed range using index to select the current entry.
             index < solution.Length; // Keep this pass within the range ending at solution.Length.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            int lower = _inclusiveLowerBounds[index]; // Read the lower bound from the relevant indexed position.
            int upper = _exclusiveUpperBounds[index]; // Read the upper bound from the relevant indexed position.
            int current = solution[index]; // Read the incumbent solution from the relevant indexed position.

            if (current < lower || current >= upper) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(solution), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                    "Integer mutation requires the current solution inside configured bounds."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
            } // Continue into the operation only when the guard permits it.

            if (random.NextDouble() >= PerGeneProbability) // Enter this case when the value reaches the upper side of the comparison boundary.
                continue; // Leave this entry out of the remaining work for the current pass.

            int range = checked(upper - lower); // Keep the range local to the operation that uses it below.

            if (range <= 1) // Enter this case when the value reaches the lower side of the comparison boundary.
                continue; // Leave this entry out of the remaining work for the current pass.

            int currentOffset = current - lower; // Keep the current offset local to the operation that uses it below.
            int sampled = random.NextInt32(range - 1); // Keep the sampled local to the operation that uses it below.
            int newOffset = // Keep the new offset local to the operation that uses it below.
                sampled >= currentOffset // Resolve new offset using the condition that selects the appropriate value.
                    ? sampled + 1 // Use this value when the preceding condition holds.
                    : sampled; // Use this alternative when the preceding condition fails.

            solution[index] = lower + newOffset; // Write the indexed entry from the solution representation into its indexed slot.
        } // Finish the current indexed update before advancing index.

        return solution; // Return the solution representation to the caller.
    } // End Mutate after resolving its result or failure path.
} // End the scope of the members that make up IntegerRandomResetGeneticMutationMethod.

/// <summary>Swaps two distinct positions in an array once per mutation invocation.</summary>
public sealed class SwapGeneticMutationMethod<T> : // Keep the state and operations for SwapGeneticMutationMethod together.
    IGeneticMutationMethod<T[]> // Provide the IGeneticMutationMethod<T[]> contract through this implementation.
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
        ArgumentNullException.ThrowIfNull(solution); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (solution.Length < 2) // Enter this case when the value reaches the lower side of the comparison boundary.
            return solution; // Return the solution representation to the caller.

        int first = random.NextInt32(solution.Length); // Keep the first local to the operation that uses it below.
        int second = random.NextInt32(solution.Length - 1); // Keep the second local to the operation that uses it below.

        if (second >= first) // Enter this case when the value reaches the upper side of the comparison boundary.
            second++; // Advance the second after processing the current value.

        (solution[first], solution[second]) = // Assign the returned values to their respective local slots.
            (solution[second], solution[first]); // Store the updated value for later work in this operation.

        return solution; // Return the solution representation to the caller.
    } // End Mutate after resolving its result or failure path.
} // End the scope of the members that make up SwapGeneticMutationMethod.

/// <summary>Reverses one non-empty contiguous segment once per mutation invocation.</summary>
public sealed class InversionGeneticMutationMethod<T> : // Keep the state and operations for InversionGeneticMutationMethod together.
    IGeneticMutationMethod<T[]> // Provide the IGeneticMutationMethod<T[]> contract through this implementation.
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
        ArgumentNullException.ThrowIfNull(solution); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (solution.Length < 2) // Enter this case when the value reaches the lower side of the comparison boundary.
            return solution; // Return the solution representation to the caller.

        int left = random.NextInt32(solution.Length - 1); // Keep the left local to the operation that uses it below.
        int right = // Keep the right local to the operation that uses it below.
            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                left + 1, // Set the inclusive lower endpoint of the integer draw.
                solution.Length + 1); // Set the exclusive upper endpoint of the integer draw.

        int low = left; // Keep the low local to the operation that uses it below.
        int high = right - 1; // Keep the high local to the operation that uses it below.

        while (low < high) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            (solution[low], solution[high]) = // Assign the returned values to their respective local slots.
                (solution[high], solution[low]); // Store the updated value for later work in this operation.
            low++; // Advance the low after processing the current value.
            high--; // Reduce the high after the current step.
        } // Return to the condition before attempting another pass.

        return solution; // Return the solution representation to the caller.
    } // End Mutate after resolving its result or failure path.
} // End the scope of the members that make up InversionGeneticMutationMethod.

/// <summary>
/// Independent bounded Gaussian mutation for real vectors, using projection to configured bounds.
/// </summary>
public sealed class BoundedGaussianGeneticMutationMethod : // Keep the state and operations for BoundedGaussianGeneticMutationMethod together.
    IGeneticMutationMethod<double[]> // Provide the IGeneticMutationMethod<double[]> contract through this implementation.
{ // Keep the implementation and owned state for BoundedGaussianGeneticMutationMethod within this type.
    private readonly double[] _lowerBounds; // Keep the lower bounds as state owned by this type.
    private readonly double[] _upperBounds; // Keep the upper bounds as state owned by this type.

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
        (_lowerBounds, _upperBounds) = // Assign the returned values to their respective local slots.
            RealMutationUtilities.CopyAndValidateBounds( // Supply the final input to CopyAndValidateBounds before using its outcome.
                lowerBounds, // Supply lowerBounds as input 1 to CopyAndValidateBounds.
                upperBounds); // Supply upperBounds as input 2 to CopyAndValidateBounds.

        if (!double.IsFinite(standardDeviation) || standardDeviation < 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(standardDeviation)); // Stop this path and report the exception instead of returning a partial result.

        BitFlipGeneticMutationMethod.ValidateProbability( // Check the preconditions enforced by ValidateProbability before continuing.
            perGeneProbability, // Supply perGeneProbability as input 1 to ValidateProbability.
            nameof(perGeneProbability)); // Use the value computed by nameof as an input to ValidateProbability.

        StandardDeviation = standardDeviation; // Set the standard deviation for later work on this path.
        PerGeneProbability = perGeneProbability; // Set the per gene probability for later work on this path.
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
        RealMutationUtilities.ValidateSolution( // Check the preconditions enforced by ValidateSolution before continuing.
            solution, // Pass the solution representation to ValidateSolution.
            _lowerBounds, // Supply _lowerBounds as input 2 to ValidateSolution.
            _upperBounds, // Supply _upperBounds as input 3 to ValidateSolution.
            random); // Pass the caller's random stream to ValidateSolution.

        for (int index = 0; // Process the indexed range using index to select the current entry.
             index < solution.Length; // Keep this pass within the range ending at solution.Length.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            if (random.NextDouble() >= PerGeneProbability) // Enter this case when the value reaches the upper side of the comparison boundary.
                continue; // Leave this entry out of the remaining work for the current pass.

            if (_lowerBounds[index] == _upperBounds[index]) // Apply the case that requires these values to match.
            { // Keep the work that depends on this condition within the guarded path.
                solution[index] = _lowerBounds[index]; // Load the indexed entry from the solution representation from the selected buffer position.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Rejoin the enclosing operation after handling this condition.

            double z = // Keep the z local to the operation that uses it below.
                RealMutationUtilities.NextStandardNormal(random); // Use the result of NextStandardNormal as the z for subsequent work.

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
public sealed class BoundedPolynomialGeneticMutationMethod : // Keep the state and operations for BoundedPolynomialGeneticMutationMethod together.
    IGeneticMutationMethod<double[]> // Provide the IGeneticMutationMethod<double[]> contract through this implementation.
{ // Keep the implementation and owned state for BoundedPolynomialGeneticMutationMethod within this type.
    private readonly double[] _lowerBounds; // Keep the lower bounds as state owned by this type.
    private readonly double[] _upperBounds; // Keep the upper bounds as state owned by this type.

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
        (_lowerBounds, _upperBounds) = // Assign the returned values to their respective local slots.
            RealMutationUtilities.CopyAndValidateBounds( // Supply the final input to CopyAndValidateBounds before using its outcome.
                lowerBounds, // Supply lowerBounds as input 1 to CopyAndValidateBounds.
                upperBounds); // Supply upperBounds as input 2 to CopyAndValidateBounds.

        if (!double.IsFinite(distributionIndex) || distributionIndex < 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(distributionIndex)); // Stop this path and report the exception instead of returning a partial result.

        BitFlipGeneticMutationMethod.ValidateProbability( // Check the preconditions enforced by ValidateProbability before continuing.
            perGeneProbability, // Supply perGeneProbability as input 1 to ValidateProbability.
            nameof(perGeneProbability)); // Use the value computed by nameof as an input to ValidateProbability.

        DistributionIndex = distributionIndex; // Set the distribution index for later work on this path.
        PerGeneProbability = perGeneProbability; // Set the per gene probability for later work on this path.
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
        RealMutationUtilities.ValidateSolution( // Check the preconditions enforced by ValidateSolution before continuing.
            solution, // Pass the solution representation to ValidateSolution.
            _lowerBounds, // Supply _lowerBounds as input 2 to ValidateSolution.
            _upperBounds, // Supply _upperBounds as input 3 to ValidateSolution.
            random); // Pass the caller's random stream to ValidateSolution.

        double mutationPower = // Keep the mutation power local to the operation that uses it below.
            1.0 / (DistributionIndex + 1.0); // Provide the initial value for the mutation power.

        for (int index = 0; // Process the indexed range using index to select the current entry.
             index < solution.Length; // Keep this pass within the range ending at solution.Length.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            if (random.NextDouble() >= PerGeneProbability) // Enter this case when the value reaches the upper side of the comparison boundary.
                continue; // Leave this entry out of the remaining work for the current pass.

            double lower = _lowerBounds[index]; // Read the lower bound from the relevant indexed position.
            double upper = _upperBounds[index]; // Read the upper bound from the relevant indexed position.

            if (lower == upper) // Apply the case that requires these values to match.
            { // Keep the work that depends on this condition within the guarded path.
                solution[index] = lower; // Write the indexed entry from the solution representation into its indexed slot.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Rejoin the enclosing operation after handling this condition.

            double value = solution[index]; // Keep the value local to the operation that uses it below.
            double range = upper - lower; // Keep the range local to the operation that uses it below.
            double delta1 = (value - lower) / range; // Keep the delta1 local to the operation that uses it below.
            double delta2 = (upper - value) / range; // Keep the delta2 local to the operation that uses it below.
            double randomValue = random.NextDouble(); // Keep the random value local to the operation that uses it below.
            double deltaQ; // Reserve the local delta q for the value established below.

            if (randomValue <= 0.5) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that requires this condition separate from its alternative.
                double xy = 1.0 - delta1; // Keep the xy local to the operation that uses it below.
                double term = // Keep the term local to the operation that uses it below.
                    2.0 * randomValue + // Provide the initial value for the term.
                    (1.0 - 2.0 * randomValue) * // Use this value as a factor in the product.
                    Math.Pow(xy, DistributionIndex + 1.0); // Use this value as a factor in the product.

                deltaQ = // Set the delta q for later work on this path.
                    Math.Pow(term, mutationPower) - 1.0; // Compute the next delta q from the following expression.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                double xy = 1.0 - delta2; // Keep the xy local to the operation that uses it below.
                double term = // Keep the term local to the operation that uses it below.
                    2.0 * (1.0 - randomValue) + // Provide the initial value for the term.
                    2.0 * (randomValue - 0.5) * // Add this contribution to the preceding terms.
                    Math.Pow(xy, DistributionIndex + 1.0); // Use this value as a factor in the product.

                deltaQ = // Set the delta q for later work on this path.
                    1.0 - Math.Pow(term, mutationPower); // Compute the next delta q from the following expression.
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

internal static class RealMutationUtilities // Keep the state and operations for RealMutationUtilities together.
{ // Keep the implementation and owned state for RealMutationUtilities within this type.
    public static (double[] Lower,double[] Upper) CopyAndValidateBounds( // Expose the result of copy and validate bounds through the (double[] Lower,double[] Upper) contract.
        IReadOnlyList<double> lowerBounds, // Receive the lower bounds through the IReadOnlyList<double> contract.
        IReadOnlyList<double> upperBounds) // Receive the upper bounds through the IReadOnlyList<double> contract.
    { // Perform this transfer without exposing intermediate buffer state.
        ArgumentNullException.ThrowIfNull(lowerBounds); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(upperBounds); // Apply the ThrowIfNull guard before using the current inputs.

        if (lowerBounds.Count != upperBounds.Count) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Real mutation bound vectors must have equal lengths."); // Supply this fixed value at argument 1 of ArgumentException.
        } // Continue into the operation only when the guard permits it.

        double[] lower = lowerBounds.ToArray(); // Compute the lower bound once for the operations that follow.
        double[] upper = upperBounds.ToArray(); // Compute the upper bound once for the operations that follow.

        for (int index = 0; // Process the indexed range using index to select the current entry.
             index < lower.Length; // Keep this pass within the range ending at lower.Length.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            if (!double.IsFinite(lower[index]) || // Reject the invalid input or state before the remaining operation can use it.
                !double.IsFinite(upper[index]) || // Allow this alternative condition to satisfy the check.
                lower[index] > upper[index]) // Allow this final alternative to satisfy the branch condition.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Real mutation bounds must be finite and lower <= upper."); // Supply this fixed value at argument 1 of ArgumentException.
            } // Keep the validation failure inside the guard condition.
        } // Finish the current indexed update before advancing index.

        return (lower, upper); // Return the result of this expression to the caller.
    } // Finish the transfer before its destination is used by subsequent operations.

    public static void ValidateSolution( // Check the supplied state or options before letting downstream operations use them.
        double[] solution, // Use the solution representation supplied by the caller.
        IReadOnlyList<double> lowerBounds, // Receive the lower bounds through the IReadOnlyList<double> contract.
        IReadOnlyList<double> upperBounds, // Receive the upper bounds through the IReadOnlyList<double> contract.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Check the preconditions handled by ValidateSolution.
        ArgumentNullException.ThrowIfNull(solution); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (solution.Length != lowerBounds.Count) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Real solution and bound vectors must have equal lengths.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(solution)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        for (int index = 0; // Process the indexed range using index to select the current entry.
             index < solution.Length; // Keep this pass within the range ending at solution.Length.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            if (!double.IsFinite(solution[index]) || // Reject the invalid input or state before the remaining operation can use it.
                solution[index] < lowerBounds[index] || // Allow this condition as an alternative to the preceding predicate.
                solution[index] > upperBounds[index]) // Allow this final alternative to satisfy the branch condition.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(solution), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                    "Real mutation requires a finite solution inside configured bounds."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
            } // Keep the validation failure inside the guard condition.
        } // Finish the current indexed update before advancing index.
    } // Return normally once the applicable validation checks have passed.

    public static double NextStandardNormal( // Expose the result of next standard normal through the double contract.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the local state needed to produce the result of NextStandardNormal.
        double u1 = 1.0 - random.NextDouble(); // Keep the u1 local to the operation that uses it below.
        double u2 = random.NextDouble(); // Keep the u2 local to the operation that uses it below.

        return Math.Sqrt(-2.0 * Math.Log(u1)) * // Return the computed value without retaining local intermediate state.
               Math.Cos(2.0 * Math.PI * u2); // Use this value as a factor in the product.
    } // End NextStandardNormal after resolving its result or failure path.
} // End the scope of the members that make up RealMutationUtilities.
