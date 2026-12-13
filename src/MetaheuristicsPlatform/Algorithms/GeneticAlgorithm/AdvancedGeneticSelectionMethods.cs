using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Keep the following types in the MetaheuristicsPlatform.Algorithms.GeneticAlgorithm namespace.

/// <summary>
/// Uniformly selects one parent from the best configured fraction of the population.
/// </summary>
public sealed class TruncationGeneticParentSelectionMethod<TSolution> : // Keep the state and operations for TruncationGeneticParentSelectionMethod together.
    IGeneticParentSelectionMethod<TSolution> // Provide the IGeneticParentSelectionMethod<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for TruncationGeneticParentSelectionMethod within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="selectedFraction">Fraction of ranked candidates eligible for truncation selection.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public TruncationGeneticParentSelectionMethod( // Initializes the component with the supplied settings.
        double selectedFraction = 0.5) // Fraction of ranked candidates eligible for truncation selection.
    { // Establish the initial state of TruncationGeneticParentSelectionMethod.
        if (!double.IsFinite(selectedFraction) || // Reject the invalid input or state before the remaining operation can use it.
            selectedFraction <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            selectedFraction > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(selectedFraction)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        SelectedFraction = selectedFraction; // Set the selected fraction for later work on this path.
    } // Complete TruncationGeneticParentSelectionMethod construction after its initialization steps.

    /// <summary>Fraction of ranked candidates eligible for selection.</summary>
    public double SelectedFraction { get; } // Fraction of ranked candidates eligible for selection.

    /// <summary>Selects a parent from the current genetic population.</summary>
    /// <param name="population">Population from which candidates may be selected.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The selected parent.</returns>
    public int SelectParent( // Selects a parent from the current genetic population.
        IReadOnlyList<GeneticPopulationMember<TSolution>> population, // Population from which candidates may be selected.
        OptimizationSense sense, // Direction in which objective values are compared.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        GeneticSelectionUtilities.ValidatePopulation(population, random); // Check the preconditions enforced by ValidatePopulation before continuing.

        int[] ranked = // Keep the ranked local to the operation that uses it below.
            GeneticSelectionUtilities.RankBestFirst( // Compute ranked from the inputs supplied in the following call.
                population, // Pass the parent population to RankBestFirst.
                sense); // Pass the objective direction to RankBestFirst.

        int eligible = // Keep the eligible local to the operation that uses it below.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                1, // Use this as the first value in the max comparison.
                (int)Math.Ceiling( // Compare against this second value before choosing the max.
                    population.Count * SelectedFraction)); // Use the scaled result as input 1 to Ceiling.

        return ranked[random.NextInt32(eligible)]; // Return the result of this expression to the caller.
    } // Return the selected item or outcome before the caller applies the next update.
} // End the scope of the members that make up TruncationGeneticParentSelectionMethod.

/// <summary>
/// Linear rank selection with selective pressure in [1,2].
/// Rank zero is best and receives probability s/N.
/// </summary>
public sealed class LinearRankingGeneticParentSelectionMethod<TSolution> : // Keep the state and operations for LinearRankingGeneticParentSelectionMethod together.
    IGeneticParentSelectionMethod<TSolution> // Provide the IGeneticParentSelectionMethod<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for LinearRankingGeneticParentSelectionMethod within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="selectivePressure">Ranking parameter controlling the bias toward higher-ranked candidates.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public LinearRankingGeneticParentSelectionMethod( // Initializes the component with the supplied settings.
        double selectivePressure = 1.5) // Ranking parameter controlling the bias toward higher-ranked candidates.
    { // Establish the initial state of LinearRankingGeneticParentSelectionMethod.
        if (!double.IsFinite(selectivePressure) || // Reject the invalid input or state before the remaining operation can use it.
            selectivePressure < 1.0 || // Allow this condition as an alternative to the preceding predicate.
            selectivePressure > 2.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(selectivePressure)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        SelectivePressure = selectivePressure; // Set the selective pressure for later work on this path.
    } // Complete LinearRankingGeneticParentSelectionMethod construction after its initialization steps.

    /// <summary>Ranking parameter controlling the bias toward higher-ranked candidates.</summary>
    public double SelectivePressure { get; } // Ranking parameter controlling the bias toward higher-ranked candidates.

    /// <summary>Selects a parent from the current genetic population.</summary>
    /// <param name="population">Population from which candidates may be selected.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The selected parent.</returns>
    public int SelectParent( // Selects a parent from the current genetic population.
        IReadOnlyList<GeneticPopulationMember<TSolution>> population, // Population from which candidates may be selected.
        OptimizationSense sense, // Direction in which objective values are compared.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        GeneticSelectionUtilities.ValidatePopulation(population, random); // Check the preconditions enforced by ValidatePopulation before continuing.

        if (population.Count == 1) // Apply the case that requires these values to match.
            return 0; // Report the fixed numeric outcome for this case.

        int[] ranked = // Keep the ranked local to the operation that uses it below.
            GeneticSelectionUtilities.RankBestFirst( // Compute ranked from the inputs supplied in the following call.
                population, // Pass the parent population to RankBestFirst.
                sense); // Pass the objective direction to RankBestFirst.

        double[] weights = // Allocate storage for the configured weight data before filling its entries.
            new double[population.Count]; // Allocate the array that will hold the configured weight data.

        for (int rank = 0; // Process the indexed range using rank to select the current entry.
             rank < weights.Length; // Keep this pass within the range ending at weights.Length.
             rank++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the rank index.
            weights[rank] = // Write the indexed entry from the configured weight data into its indexed slot.
                SelectivePressure - // Use the selective pressure as the starting value of the difference.
                (2.0 * (SelectivePressure - 1.0) * rank / // Subtract this value from the first term.
                 (weights.Length - 1)); // Use this denominator to scale the numerator.
        } // Finish the current indexed update before advancing rank.

        int rankedIndex = // Record the ranked index for later lookup or update.
            GeneticSelectionUtilities.SampleWeights( // Compute ranked index from the inputs supplied in the following call.
                weights, // Use the configured weight data when determining the next selection.
                random); // Continue sampling from the stream supplied by the caller.

        return ranked[rankedIndex]; // Return the result of this expression to the caller.
    } // Return the selected item or outcome before the caller applies the next update.
} // End the scope of the members that make up LinearRankingGeneticParentSelectionMethod.

/// <summary>
/// Exponential rank selection with weights exp(-decay * rank), rank zero being best.
/// </summary>
public sealed class ExponentialRankingGeneticParentSelectionMethod<TSolution> : // Keep the state and operations for ExponentialRankingGeneticParentSelectionMethod together.
    IGeneticParentSelectionMethod<TSolution> // Provide the IGeneticParentSelectionMethod<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for ExponentialRankingGeneticParentSelectionMethod within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="decay">Decay factor used to downweight lower ranks.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public ExponentialRankingGeneticParentSelectionMethod( // Initializes the component with the supplied settings.
        double decay = 0.25) // Decay factor used to downweight lower ranks.
    { // Establish the initial state of ExponentialRankingGeneticParentSelectionMethod.
        if (!double.IsFinite(decay) || decay <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(decay)); // Stop this path and report the exception instead of returning a partial result.

        Decay = decay; // Set the decay for later work on this path.
    } // Complete ExponentialRankingGeneticParentSelectionMethod construction after its initialization steps.

    /// <summary>The decay factor applied across ranks when weighting parents.</summary>
    public double Decay { get; } // The decay factor applied across ranks when weighting parents.

    /// <summary>Selects a parent from the current genetic population.</summary>
    /// <param name="population">Population from which candidates may be selected.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The selected parent.</returns>
    public int SelectParent( // Selects a parent from the current genetic population.
        IReadOnlyList<GeneticPopulationMember<TSolution>> population, // Population from which candidates may be selected.
        OptimizationSense sense, // Direction in which objective values are compared.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        GeneticSelectionUtilities.ValidatePopulation(population, random); // Check the preconditions enforced by ValidatePopulation before continuing.

        int[] ranked = // Keep the ranked local to the operation that uses it below.
            GeneticSelectionUtilities.RankBestFirst( // Compute ranked from the inputs supplied in the following call.
                population, // Pass the parent population to RankBestFirst.
                sense); // Pass the objective direction to RankBestFirst.

        double[] weights = // Allocate storage for the configured weight data before filling its entries.
            new double[population.Count]; // Allocate the array that will hold the configured weight data.

        for (int rank = 0; // Process the indexed range using rank to select the current entry.
             rank < weights.Length; // Keep this pass within the range ending at weights.Length.
             rank++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the rank index.
            weights[rank] = // Write the indexed entry from the configured weight data into its indexed slot.
                Math.Exp(-Decay * rank); // Use the result of Exp to refresh the selected buffer entry.
        } // Finish the current indexed update before advancing rank.

        int rankedIndex = // Record the ranked index for later lookup or update.
            GeneticSelectionUtilities.SampleWeights( // Compute ranked index from the inputs supplied in the following call.
                weights, // Use the configured weight data when determining the next selection.
                random); // Continue sampling from the stream supplied by the caller.

        return ranked[rankedIndex]; // Return the result of this expression to the caller.
    } // Return the selected item or outcome before the caller applies the next update.
} // End the scope of the members that make up ExponentialRankingGeneticParentSelectionMethod.

/// <summary>
/// Fitness-proportionate parent selection using explicit user-supplied non-negative weights.
/// Objective values are never silently assumed to already be valid roulette-wheel fitnesses.
/// </summary>
public sealed class ExplicitFitnessProportionateGeneticParentSelectionMethod<TSolution> : // Keep the state and operations for ExplicitFitnessProportionateGeneticParentSelectionMethod together.
    IGeneticParentSelectionMethod<TSolution> // Provide the IGeneticParentSelectionMethod<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for ExplicitFitnessProportionateGeneticParentSelectionMethod within this type.
    private readonly Func<GeneticPopulationMember<TSolution>,OptimizationSense,double> _weightSelector; // Keep the weight selector as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="weightSelector">Function used to obtain a selection weight for a candidate.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public ExplicitFitnessProportionateGeneticParentSelectionMethod( // Initializes the component with the supplied settings.
        Func<GeneticPopulationMember<TSolution>,OptimizationSense,double> weightSelector) // Function used to obtain a selection weight for a candidate.
    { // Establish the initial state of ExplicitFitnessProportionateGeneticParentSelectionMethod.
        _weightSelector = // Set the weight selector for later work on this path.
            weightSelector ?? // Compute the next weight selector from the following expression.
            throw new ArgumentNullException(nameof(weightSelector)); // Supply the fallback when the preferred value is unavailable.
    } // Complete ExplicitFitnessProportionateGeneticParentSelectionMethod construction after its initialization steps.

    /// <summary>Selects a parent from the current genetic population.</summary>
    /// <param name="population">Population from which candidates may be selected.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The selected parent.</returns>
    public int SelectParent( // Selects a parent from the current genetic population.
        IReadOnlyList<GeneticPopulationMember<TSolution>> population, // Population from which candidates may be selected.
        OptimizationSense sense, // Direction in which objective values are compared.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        GeneticSelectionUtilities.ValidatePopulation(population, random); // Check the preconditions enforced by ValidatePopulation before continuing.

        double[] weights = // Allocate storage for the configured weight data before filling its entries.
            new double[population.Count]; // Allocate the array that will hold the configured weight data.

        for (int index = 0; // Process the indexed range using index to select the current entry.
             index < population.Count; // Keep this pass within the range ending at population.Count.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            double weight = // Compute the configured weight data once for the operations that follow.
                _weightSelector( // Compute the configured weight data using the operation and inputs below.
                    population[index], // Use the indexed entry from the parent population when determining the next selection.
                    sense); // Use the objective direction when determining the next selection.

            if (!double.IsFinite(weight) || weight < 0.0) // Reject the invalid input or state before the remaining operation can use it.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Fitness-proportionate selection requires finite non-negative explicit weights."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.

            weights[index] = weight; // Write the indexed entry from the configured weight data into its indexed slot.
        } // Finish the current indexed update before advancing index.

        return GeneticSelectionUtilities.SampleWeights( // Return the result of the operation configured by the following arguments.
            weights, // Use the configured weight data when determining the next selection.
            random); // Continue sampling from the stream supplied by the caller.
    } // Return the selected item or outcome before the caller applies the next update.
} // End the scope of the members that make up ExplicitFitnessProportionateGeneticParentSelectionMethod.

internal static class GeneticSelectionUtilities // Keep the state and operations for GeneticSelectionUtilities together.
{ // Keep the implementation and owned state for GeneticSelectionUtilities within this type.
    public static void ValidatePopulation<TSolution>( // Check the supplied state or options before letting downstream operations use them.
        IReadOnlyList<GeneticPopulationMember<TSolution>> population, // Use the parent population supplied by the caller.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Check the preconditions handled by ValidatePopulation.
        ArgumentNullException.ThrowIfNull(population); // Require the current candidate set before selecting or updating members.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (population.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Parent selection requires a non-empty population.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(population)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.

    public static int[] RankBestFirst<TSolution>( // Expose the result of rank best first through the int[] contract.
        IReadOnlyList<GeneticPopulationMember<TSolution>> population, // Use the parent population supplied by the caller.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of RankBestFirst.
        int[] indices = // Compute the selected indices once for the operations that follow.
            Enumerable // Compute the selected indices using the operation and inputs below.
                .Range(0, population.Count) // Read or invoke the range member on the value produced above.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        Array.Sort( // Order the supplied entries before the next selection or lookup.
            indices, // Pass the selected indices to Sort.
            (left, right) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                double leftObjective = // Keep the left objective local to the operation that uses it below.
                    population[left].Objective; // Read the current objective into the local left objective.
                double rightObjective = // Keep the right objective local to the operation that uses it below.
                    population[right].Objective; // Read the current objective into the local right objective.

                if (sense.IsBetter(leftObjective, rightObjective)) // Use the predicate's outcome to decide whether to enter the guarded work.
                    return -1; // Return the signed result selected by this branch.

                if (sense.IsBetter(rightObjective, leftObjective)) // Use the predicate's outcome to decide whether to enter the guarded work.
                    return 1; // Report the fixed numeric outcome for this case.

                return left.CompareTo(right); // Return the result produced by CompareTo directly to the caller.
            }); // Finish supplying the callback before returning from the enclosing call.

        return indices; // Return the selected indices to the caller.
    } // End RankBestFirst after resolving its result or failure path.

    public static int SampleWeights( // Expose the result of sample weights through the int contract.
        IReadOnlyList<double> weights, // Use the configured weight data supplied by the caller.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Draw the values required by the sampling operation.
        double total = 0.0; // Initialize the running sum before accumulating contributions.

        for (int index = 0; // Process the indexed range using index to select the current entry.
             index < weights.Count; // Keep this pass within the range ending at weights.Count.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            double weight = weights[index]; // Read the configured weight data from the relevant indexed position.

            if (!double.IsFinite(weight) || weight < 0.0) // Reject the invalid input or state before the remaining operation can use it.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Selection weights must be finite and non-negative."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.

            total += weight; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing index.

        if (!double.IsFinite(total) || total <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "At least one strictly positive selection weight is required."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.

        double threshold = // Keep the threshold local to the operation that uses it below.
            random.NextDouble() * total; // Compute the decision threshold using the operation and inputs below.

        double cumulative = 0.0; // Keep the cumulative local to the operation that uses it below.
        int lastPositive = -1; // Keep the last positive local to the operation that uses it below.

        for (int index = 0; // Process the indexed range using index to select the current entry.
             index < weights.Count; // Keep this pass within the range ending at weights.Count.
             index++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the index index.
            double weight = weights[index]; // Read the configured weight data from the relevant indexed position.

            if (weight > 0.0) // Proceed on this path only with a positive value for the configured weight data.
                lastPositive = index; // Set the last positive for later work on this path.

            cumulative += weight; // Accumulate this contribution in the cumulative.

            if (threshold < cumulative) // Enter this case when the value reaches the lower side of the comparison boundary.
                return index; // Pass the resulting index back to the caller.
        } // Finish the current indexed update before advancing index.

        if (lastPositive >= 0) // Enter this case when the value reaches the upper side of the comparison boundary.
            return lastPositive; // Pass the resulting last positive back to the caller.

        throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
            "Weighted selection failed despite a positive total weight."); // Supply this fixed value at argument 1 of InvalidOperationException.
    } // End the sampling operation with the resulting value or output slots.
} // End the scope of the members that make up GeneticSelectionUtilities.
