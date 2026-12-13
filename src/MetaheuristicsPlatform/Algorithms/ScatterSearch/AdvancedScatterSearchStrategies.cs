using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Algorithms.ScatterSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.ScatterSearch namespace.

/// <summary>
/// Controls when the subset schedule is refreshed after a RefSet admission.
/// RoundSnapshot preserves the v0.39.0 lifecycle. DynamicImmediate stops the
/// current schedule after an admission so the next combination round is built
/// from the updated RefSet.
/// </summary>
public enum ScatterSearchReferenceSetRefreshMode // Define the supported values carried by ScatterSearchReferenceSetRefreshMode.
{ // Group the supported values of ScatterSearchReferenceSetRefreshMode.
    /// <summary>Uses a snapshot of the reference set for an entire round.</summary>
    RoundSnapshot = 0, // Uses a snapshot of the reference set for an entire round.
    /// <summary>Makes reference-set changes visible to subsequent selections immediately.</summary>
    DynamicImmediate = 1 // Makes reference-set changes visible to subsequent selections immediately.
} // Close the set of named values used by this enumeration.

/// <summary>
/// Optional advanced RefSet rebuilding method invoked after a complete stable
/// combination round.
/// </summary>
public interface IScatterSearchReferenceSetRebuildingMethod<TSolution> // Define the contract that implementations of IScatterSearchReferenceSetRebuildingMethod must supply.
{ // Keep the implementation and owned state for IScatterSearchReferenceSetRebuildingMethod within this type.
    /// <summary>Attempts to rebuild the reference set using a diversified population.</summary>
    /// <param name="referenceSet">Reference set used or updated by the operation.</param>
    /// <param name="diversifiedPopulation">Diversified candidates considered during rebuilding.</param>
    /// <param name="qualityReferenceSetSize">Requested number of quality-tier entries.</param>
    /// <param name="distance">Distance component used to compare solutions.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="solutionCloner">Component used to retain independent solution snapshots.</param>
    /// <returns>True when the reference set was rebuilt.</returns>
    bool TryRebuild( // Attempts to rebuild the reference set using a diversified population.
        IList<ScatterSearchReferencePoint<TSolution>> referenceSet, // Reference set used or updated by the operation.
        IReadOnlyList<ScatterSearchReferencePoint<TSolution>> diversifiedPopulation, // Diversified candidates considered during rebuilding.
        int qualityReferenceSetSize, // Requested number of quality-tier entries.
        IScatterSearchDistance<TSolution> distance, // Distance component used to compare solutions.
        OptimizationSense sense, // Direction in which objective values are compared.
        ISolutionCloner<TSolution> solutionCloner); // Component used to retain independent solution snapshots.
} // End the scope of the members that make up IScatterSearchReferenceSetRebuildingMethod.

/// <summary>
/// Two-tier RefSet update preserving a quality tier and a diversity tier.
/// The quality tier is improved by objective value; the diversity tier is
/// improved by max-min distance.
/// </summary>
public sealed class TwoTierScatterSearchReferenceSetUpdateMethod<TSolution> : // Keep the state and operations for TwoTierScatterSearchReferenceSetUpdateMethod together.
    IScatterSearchReferenceSetUpdateMethod<TSolution> // Provide the IScatterSearchReferenceSetUpdateMethod<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for TwoTierScatterSearchReferenceSetUpdateMethod within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="qualityTierSize">Number of reference-set positions reserved for quality-ranked points.</param>
    /// <param name="duplicateDistanceTolerance">Distance tolerance used to identify duplicate solutions.</param>
    /// <param name="minimumQualityDistance">Minimum separation requested between quality-tier points.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public TwoTierScatterSearchReferenceSetUpdateMethod( // Initializes the component with the supplied settings.
        int qualityTierSize, // Number of reference-set positions reserved for quality-ranked points.
        double duplicateDistanceTolerance = 0.0, // Distance tolerance used to identify duplicate solutions.
        double minimumQualityDistance = 0.0) // Minimum separation requested between quality-tier points.
    { // Establish the initial state of TwoTierScatterSearchReferenceSetUpdateMethod.
        if (qualityTierSize <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(qualityTierSize)); // Stop this path and report the exception instead of returning a partial result.

        if (!double.IsFinite(duplicateDistanceTolerance) || // Reject the invalid input or state before the remaining operation can use it.
            duplicateDistanceTolerance < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(duplicateDistanceTolerance)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(minimumQualityDistance) || // Reject the invalid input or state before the remaining operation can use it.
            minimumQualityDistance < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(minimumQualityDistance)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        QualityTierSize = qualityTierSize; // Set the quality tier size for later work on this path.
        DuplicateDistanceTolerance = duplicateDistanceTolerance; // Set the duplicate distance tolerance for later work on this path.
        MinimumQualityDistance = minimumQualityDistance; // Set the minimum quality distance for later work on this path.
    } // Complete TwoTierScatterSearchReferenceSetUpdateMethod construction after its initialization steps.

    /// <summary>Configured number of slots in the reference set&apos;s quality tier.</summary>
    public int QualityTierSize { get; } // Configured number of slots in the reference set's quality tier.
    /// <summary>Distance tolerance used to detect duplicate solutions.</summary>
    public double DuplicateDistanceTolerance { get; } // Distance tolerance used to detect duplicate solutions.
    /// <summary>Minimum separation requested between quality-tier points.</summary>
    public double MinimumQualityDistance { get; } // Minimum separation requested between quality-tier points.

    /// <summary>Builds an initial reference set from the supplied population.</summary>
    /// <param name="referenceSet">Reference set used or updated by the operation.</param>
    /// <param name="population">Population from which candidates may be selected.</param>
    /// <param name="referenceSetSize">Requested total size of the reference set.</param>
    /// <param name="qualityReferenceSetSize">Requested number of quality-tier entries.</param>
    /// <param name="distance">Distance component used to compare solutions.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="solutionCloner">Component used to retain independent solution snapshots.</param>
    public void Initialize( // Builds an initial reference set from the supplied population.
        IList<ScatterSearchReferencePoint<TSolution>> referenceSet, // Reference set used or updated by the operation.
        IReadOnlyList<ScatterSearchReferencePoint<TSolution>> population, // Population from which candidates may be selected.
        int referenceSetSize, // Requested total size of the reference set.
        int qualityReferenceSetSize, // Requested number of quality-tier entries.
        IScatterSearchDistance<TSolution> distance, // Distance component used to compare solutions.
        OptimizationSense sense, // Direction in which objective values are compared.
        ISolutionCloner<TSolution> solutionCloner) // Component used to retain independent solution snapshots.
    { // Prepare the state consumed by the first search update.
        ArgumentNullException.ThrowIfNull(referenceSet); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(population); // Require the current candidate set before selecting or updating members.
        ArgumentNullException.ThrowIfNull(distance); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.

        if (qualityReferenceSetSize != QualityTierSize) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "The configured quality tier must equal ScatterSearchParameters.QualityReferenceSetSize.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(qualityReferenceSetSize)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        if (referenceSetSize <= QualityTierSize) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(referenceSetSize)); // Stop this path and report the exception instead of returning a partial result.

        if (population.Count < referenceSetSize) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "The diversified population is smaller than the requested RefSet.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(population)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        referenceSet.Clear(); // Discard the previous contents before this storage is reused.

        var ordered = // Keep the ordered local to the operation that uses it below.
            population // Use the result of ToList as the ordered for subsequent work.
                .OrderBy( // Apply the stated ordering key to the sequence.
                    point => point, // Provide the callback that supplies this argument's behavior when invoked.
                    Comparer<ScatterSearchReferencePoint<TSolution>>.Create( // Use the value computed by Create as an input to OrderBy.
                        (left, right) => // Supply a callback that the enclosing operation invokes with its current input.
                            CompareObjectives( // Supply the final input to CompareObjectives before using its outcome.
                                left.Objective, // Use left's objective as an input to CompareObjectives.
                                right.Objective, // Use right's objective as an input to CompareObjectives.
                                sense))) // Use the objective direction as an input to the comparison.
                .ToList(); // Materialize the sequence for stable indexed access or local changes.

        var remaining = // Keep the remaining local to the operation that uses it below.
            new List<ScatterSearchReferencePoint<TSolution>>(ordered); // Construct the value used for remaining before invoking its consumers.

        foreach (ScatterSearchReferencePoint<TSolution> candidate in ordered) // Process each candidate from the supplied sequence.
        { // Handle the current candidate from the input sequence.
            if (referenceSet.Count >= QualityTierSize) // Enter this case when the value reaches the upper side of the comparison boundary.
                break; // End the current traversal once this branch establishes its outcome.

            if (IsDuplicate( // Use the predicate's outcome to decide whether to enter the guarded work.
                    referenceSet, // Supply referenceSet as input 1 to IsDuplicate.
                    candidate.Solution, // Use candidate's solution as an input to IsDuplicate.
                    distance)) // Pass the computed distance to IsDuplicate.
            { // Exclude the current entry from the rest of this iteration.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Process only entries that survive this filter.

            if (referenceSet.Count > 0 && // Require all the stated predicates before taking this branch.
                MinimumDistance( // Use this value on the left side of the range comparison.
                    referenceSet, // Supply referenceSet as input 1 to MinimumDistance.
                    candidate.Solution, // Use candidate's solution as an input to MinimumDistance.
                    distance) < MinimumQualityDistance) // Use the computed distance as an input to the comparison.
            { // Apply the case selected by the size of the inputs or current state.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Finish processing the size-dependent case.

            referenceSet.Add( // Retain the supplied entry in the destination collection.
                ClonePoint( // Use the value computed by ClonePoint as an input to Add.
                    candidate, // Pass the candidate solution to ClonePoint.
                    solutionCloner, // Pass the solution snapshot policy to ClonePoint.
                    isNew: true)); // Set the is new input explicitly for ClonePoint.

            remaining.Remove(candidate); // Exclude the selected entry from the collection before later consumers inspect it.
        } // Finish the current candidate before advancing the sequence.

        if (referenceSet.Count < QualityTierSize) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "The diversified population does not contain enough mutually admissible solutions for the quality tier."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        while (referenceSet.Count < referenceSetSize) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            ScatterSearchReferencePoint<TSolution>? selected = null; // Keep the selected local to the operation that uses it below.
            double selectedDistance = double.NegativeInfinity; // Retain the selected distance for the comparison or update below.

            foreach (ScatterSearchReferencePoint<TSolution> candidate in remaining) // Process each candidate from the supplied sequence.
            { // Handle the current candidate from the input sequence.
                if (IsDuplicate( // Use the predicate's outcome to decide whether to enter the guarded work.
                        referenceSet, // Supply referenceSet as input 1 to IsDuplicate.
                        candidate.Solution, // Use candidate's solution as an input to IsDuplicate.
                        distance)) // Pass the computed distance to IsDuplicate.
                { // Exclude the current entry from the rest of this iteration.
                    continue; // Leave this entry out of the remaining work for the current pass.
                } // Process only entries that survive this filter.

                double minimumDistance = // Retain the minimum distance for the comparison or update below.
                    MinimumDistance( // Compute minimum distance from the inputs supplied in the following call.
                        referenceSet, // Supply referenceSet as input 1 to MinimumDistance.
                        candidate.Solution, // Use candidate's solution as an input to MinimumDistance.
                        distance); // Use the computed distance as an input to the comparison.

                if (minimumDistance > selectedDistance) // Enter this case when the value reaches the upper side of the comparison boundary.
                { // Keep the work that requires this condition separate from its alternative.
                    selectedDistance = minimumDistance; // Set the selected distance for later work on this path.
                    selected = candidate; // Set the selected for later work on this path.
                } // Finish the selected case before the common continuation.
                else if (minimumDistance == selectedDistance && // Require this check together with the preceding predicate.
                         selected is not null && // Require this additional condition before taking the guarded path.
                         sense.IsBetter( // Require this additional condition before taking the guarded path.
                             candidate.Objective, // Use candidate's objective as an input to IsBetter.
                             selected.Objective)) // Use selected's objective as an input to IsBetter.
                { // Enter the replacement path only for a better objective under the configured sense.
                    selected = candidate; // Set the selected for later work on this path.
                } // Keep the improvement update within the successful comparison branch.
            } // Finish the current candidate before advancing the sequence.

            if (selected is null) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The diversified population does not contain enough distinct solutions to fill the diversity tier."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Continue into the operation only when the guard permits it.

            referenceSet.Add( // Retain the supplied entry in the destination collection.
                ClonePoint( // Use the value computed by ClonePoint as an input to Add.
                    selected, // Supply selected as input 1 to ClonePoint.
                    solutionCloner, // Pass the solution snapshot policy to ClonePoint.
                    isNew: true)); // Set the is new input explicitly for ClonePoint.

            remaining.Remove(selected); // Exclude the selected entry from the collection before later consumers inspect it.
        } // Return to the condition before attempting another pass.
    } // End initialization after setting up the initial search state.

    /// <summary>Attempts to incorporate the candidate into the reference set.</summary>
    /// <param name="referenceSet">Reference set used or updated by the operation.</param>
    /// <param name="candidate">Candidate considered by the operation.</param>
    /// <param name="distance">Distance component used to compare solutions.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="solutionCloner">Component used to retain independent solution snapshots.</param>
    /// <returns>True when the reference set is updated.</returns>
    public bool TryUpdate( // Attempts to incorporate the candidate into the reference set.
        IList<ScatterSearchReferencePoint<TSolution>> referenceSet, // Reference set used or updated by the operation.
        ScatterSearchReferencePoint<TSolution> candidate, // Candidate considered by the operation.
        IScatterSearchDistance<TSolution> distance, // Distance component used to compare solutions.
        OptimizationSense sense, // Direction in which objective values are compared.
        ISolutionCloner<TSolution> solutionCloner) // Component used to retain independent solution snapshots.
    { // Attempt the operation while keeping an explicit outcome for the caller.
        ArgumentNullException.ThrowIfNull(referenceSet); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(candidate); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(distance); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.

        if (referenceSet.Count <= QualityTierSize) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "A two-tier RefSet must contain at least one diversity member.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(referenceSet)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        if (IsDuplicate( // Use the predicate's outcome to decide whether to enter the guarded work.
                referenceSet, // Supply referenceSet as input 1 to IsDuplicate.
                candidate.Solution, // Use candidate's solution as an input to IsDuplicate.
                distance)) // Pass the computed distance to IsDuplicate.
        { // Resolve this case immediately instead of running the rest of the operation.
            return false; // Report that this attempt could not produce a usable result.
        } // Continue into the remaining work only when this early-return condition does not hold.

        int worstQualityIndex = 0; // Record the worst quality index for later lookup or update.

        for (int i = 1; i < QualityTierSize; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (sense.IsBetter( // Use the optimization direction to decide whether the proposed value improves the reference.
                    referenceSet[worstQualityIndex].Objective, // Read the objective value for IsBetter.
                    referenceSet[i].Objective)) // Read the objective value for IsBetter.
            { // Enter the replacement path only for a better objective under the configured sense.
                worstQualityIndex = i; // Set the worst quality index for later work on this path.
            } // Keep the improvement update within the successful comparison branch.
        } // Finish the current indexed update before advancing i.

        if (sense.IsBetter( // Use the optimization direction to decide whether the proposed value improves the reference.
                candidate.Objective, // Use candidate's objective as an input to IsBetter.
                referenceSet[worstQualityIndex].Objective) && // Read the objective value for IsBetter.
            MeetsQualityDistanceAfterReplacement( // Require this additional condition before taking the guarded path.
                referenceSet, // Supply referenceSet as input 1 to MeetsQualityDistanceAfterReplacement.
                worstQualityIndex, // Use the current worst quality index for MeetsQualityDistanceAfterReplacement.
                candidate.Solution, // Use candidate's solution as an input to MeetsQualityDistanceAfterReplacement.
                distance)) // Use the computed distance as an input to the comparison.
        { // Enter the replacement path only for a better objective under the configured sense.
            referenceSet[worstQualityIndex] = // Store this step's value in the selected entry of referenceSet.
                ClonePoint( // Use the result of ClonePoint to refresh the selected buffer entry.
                    candidate, // Pass the candidate solution to ClonePoint.
                    solutionCloner, // Pass the solution snapshot policy to ClonePoint.
                    isNew: true); // Set the is new input explicitly for ClonePoint.

            return true; // Report that the attempted operation succeeded.
        } // Keep the improvement update within the successful comparison branch.

        int leastDiverseIndex = QualityTierSize; // Record the least diverse index for later lookup or update.
        double leastDiversity = // Keep the least diversity local to the operation that uses it below.
            MinimumDistanceExcluding( // Compute least diversity from the inputs supplied in the following call.
                referenceSet, // Supply referenceSet as input 1 to MinimumDistanceExcluding.
                leastDiverseIndex, // Use the current least diverse index for MinimumDistanceExcluding.
                referenceSet[leastDiverseIndex].Solution, // Read the solution value for MinimumDistanceExcluding.
                distance); // Use the computed distance as an input to the comparison.

        for (int i = QualityTierSize + 1; i < referenceSet.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            double diversity = // Keep the diversity local to the operation that uses it below.
                MinimumDistanceExcluding( // Compute diversity from the inputs supplied in the following call.
                    referenceSet, // Supply referenceSet as input 1 to MinimumDistanceExcluding.
                    i, // Supply i as input 2 to MinimumDistanceExcluding.
                    referenceSet[i].Solution, // Read the solution value for MinimumDistanceExcluding.
                    distance); // Use the computed distance as an input to the comparison.

            if (diversity < leastDiversity) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that depends on this condition within the guarded path.
                leastDiversity = diversity; // Set the least diversity for later work on this path.
                leastDiverseIndex = i; // Set the least diverse index for later work on this path.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the current indexed update before advancing i.

        double candidateDiversity = // Keep the candidate diversity local to the operation that uses it below.
            MinimumDistanceExcluding( // Compute candidate diversity from the inputs supplied in the following call.
                referenceSet, // Supply referenceSet as input 1 to MinimumDistanceExcluding.
                leastDiverseIndex, // Use the current least diverse index for MinimumDistanceExcluding.
                candidate.Solution, // Use candidate's solution as an input to MinimumDistanceExcluding.
                distance); // Use the computed distance as an input to the comparison.

        if (candidateDiversity <= leastDiversity) // Enter this case when the value reaches the lower side of the comparison boundary.
            return false; // Report that this attempt could not produce a usable result.

        referenceSet[leastDiverseIndex] = // Store this step's value in the selected entry of referenceSet.
            ClonePoint( // Use the result of ClonePoint to refresh the selected buffer entry.
                candidate, // Pass the candidate solution to ClonePoint.
                solutionCloner, // Pass the solution snapshot policy to ClonePoint.
                isNew: true); // Set the is new input explicitly for ClonePoint.

        return true; // Report that the attempted operation succeeded.
    } // Return the outcome after resolving the method's success and failure paths.

    private bool MeetsQualityDistanceAfterReplacement( // Expose the result of meets quality distance after replacement through the bool contract.
        IList<ScatterSearchReferencePoint<TSolution>> referenceSet, // Receive the reference set through the IList<ScatterSearchReferencePoint<TSolution>> contract.
        int replacedIndex, // Use the caller's replaced index to scope this operation.
        TSolution candidate, // Use the candidate solution supplied by the caller.
        IScatterSearchDistance<TSolution> distance) // Use the computed distance supplied by the caller.
    { // Prepare the local state needed to produce the result of MeetsQualityDistanceAfterReplacement.
        if (MinimumQualityDistance == 0.0 || // Take this branch when any of the stated alternatives holds.
            QualityTierSize == 1) // Allow this final alternative to satisfy the branch condition.
        { // Resolve this case immediately instead of running the rest of the operation.
            return true; // Report the affirmative outcome for this path.
        } // Continue into the remaining work only when this early-return condition does not hold.

        double minimum = double.PositiveInfinity; // Keep the minimum local to the operation that uses it below.

        for (int i = 0; i < QualityTierSize; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (i == replacedIndex) // Apply the case that requires these values to match.
                continue; // Leave this entry out of the remaining work for the current pass.

            double value = // Keep the value local to the operation that uses it below.
                CheckedDistance( // Compute value from the inputs supplied in the following call.
                    referenceSet[i].Solution, // Read the solution value for CheckedDistance.
                    candidate, // Use the candidate solution as an input to the comparison.
                    distance); // Use the computed distance as an input to the comparison.

            if (value < minimum) // Enter this case when the value reaches the lower side of the comparison boundary.
                minimum = value; // Set the minimum for later work on this path.
        } // Finish the current indexed update before advancing i.

        return minimum >= MinimumQualityDistance; // Use the comparison outcome as the method's result.
    } // End MeetsQualityDistanceAfterReplacement after resolving its result or failure path.

    private bool IsDuplicate( // Expose the result of is duplicate through the bool contract.
        IList<ScatterSearchReferencePoint<TSolution>> referenceSet, // Receive the reference set through the IList<ScatterSearchReferencePoint<TSolution>> contract.
        TSolution candidate, // Use the candidate solution supplied by the caller.
        IScatterSearchDistance<TSolution> distance) // Use the computed distance supplied by the caller.
    { // Prepare the local state needed to produce the result of IsDuplicate.
        foreach (ScatterSearchReferencePoint<TSolution> member in referenceSet) // Process each member from the supplied sequence.
        { // Handle the current member from the input sequence.
            if (CheckedDistance( // Enter this case when the value reaches the lower side of the comparison boundary.
                    member.Solution, // Use member's solution as an input to CheckedDistance.
                    candidate, // Use the candidate solution as an input to the comparison.
                    distance) <= DuplicateDistanceTolerance) // Use the computed distance as an input to the comparison.
            { // Resolve this case immediately instead of running the rest of the operation.
                return true; // Report that the tested condition holds on this path.
            } // Continue into the remaining work only when this early-return condition does not hold.
        } // Finish the current member before advancing the sequence.

        return false; // Report that the tested condition fails on this path.
    } // End IsDuplicate after resolving its result or failure path.

    private static double MinimumDistance( // Expose the result of minimum distance through the double contract.
        IList<ScatterSearchReferencePoint<TSolution>> referenceSet, // Receive the reference set through the IList<ScatterSearchReferencePoint<TSolution>> contract.
        TSolution candidate, // Use the candidate solution supplied by the caller.
        IScatterSearchDistance<TSolution> distance) // Use the computed distance supplied by the caller.
    { // Prepare the local state needed to produce the result of MinimumDistance.
        double minimum = double.PositiveInfinity; // Keep the minimum local to the operation that uses it below.

        foreach (ScatterSearchReferencePoint<TSolution> member in referenceSet) // Process each member from the supplied sequence.
        { // Handle the current member from the input sequence.
            double value = // Keep the value local to the operation that uses it below.
                CheckedDistance( // Compute value from the inputs supplied in the following call.
                    member.Solution, // Use member's solution as an input to CheckedDistance.
                    candidate, // Use the candidate solution as an input to the comparison.
                    distance); // Use the computed distance as an input to the comparison.

            if (value < minimum) // Enter this case when the value reaches the lower side of the comparison boundary.
                minimum = value; // Set the minimum for later work on this path.
        } // Finish the current member before advancing the sequence.

        return minimum; // Pass the resulting minimum back to the caller.
    } // End MinimumDistance after resolving its result or failure path.

    private static double MinimumDistanceExcluding( // Expose the result of minimum distance excluding through the double contract.
        IList<ScatterSearchReferencePoint<TSolution>> referenceSet, // Receive the reference set through the IList<ScatterSearchReferencePoint<TSolution>> contract.
        int excludedIndex, // Use the caller's excluded index to scope this operation.
        TSolution candidate, // Use the candidate solution supplied by the caller.
        IScatterSearchDistance<TSolution> distance) // Use the computed distance supplied by the caller.
    { // Prepare the local state needed to produce the result of MinimumDistanceExcluding.
        double minimum = double.PositiveInfinity; // Keep the minimum local to the operation that uses it below.

        for (int i = 0; i < referenceSet.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (i == excludedIndex) // Apply the case that requires these values to match.
                continue; // Leave this entry out of the remaining work for the current pass.

            double value = // Keep the value local to the operation that uses it below.
                CheckedDistance( // Compute value from the inputs supplied in the following call.
                    referenceSet[i].Solution, // Read the solution value for CheckedDistance.
                    candidate, // Use the candidate solution as an input to the comparison.
                    distance); // Use the computed distance as an input to the comparison.

            if (value < minimum) // Enter this case when the value reaches the lower side of the comparison boundary.
                minimum = value; // Set the minimum for later work on this path.
        } // Finish the current indexed update before advancing i.

        return minimum; // Pass the resulting minimum back to the caller.
    } // End MinimumDistanceExcluding after resolving its result or failure path.

    private static double CheckedDistance( // Expose the result of checked distance through the double contract.
        TSolution left, // Receive the left through the TSolution contract.
        TSolution right, // Receive the right through the TSolution contract.
        IScatterSearchDistance<TSolution> distance) // Use the computed distance supplied by the caller.
    { // Prepare the local state needed to produce the result of CheckedDistance.
        double value = // Keep the value local to the operation that uses it below.
            distance.Distance( // Compute value from the inputs supplied in the following call.
                in left, // Pass left by read-only reference to Distance.
                in right); // Pass right by read-only reference to Distance.

        if (!double.IsFinite(value) || // Reject the invalid input or state before the remaining operation can use it.
            value < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Scatter Search distance functions must return a finite non-negative value."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.

        return value; // Pass the resulting value back to the caller.
    } // End CheckedDistance after resolving its result or failure path.

    private static ScatterSearchReferencePoint<TSolution> ClonePoint( // Expose the result of clone point through the ScatterSearchReferencePoint<TSolution> contract.
        ScatterSearchReferencePoint<TSolution> point, // Receive the point through the ScatterSearchReferencePoint<TSolution> contract.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        bool isNew) => // Receive the is new through the bool contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            solutionCloner.Clone(point.Solution), // Capture a copy for use independently of subsequent updates.
            point.Objective, // Read the objective value for the enclosing constructor.
            isNew); // Supply isNew as input 3 to the enclosing constructor.

    private static int CompareObjectives( // Expose the result of compare objectives through the int contract.
        double left, // Receive the left through the double contract.
        double right, // Receive the right through the double contract.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of CompareObjectives.
        if (sense.IsBetter(left, right)) // Use the predicate's outcome to decide whether to enter the guarded work.
            return -1; // Return the signed result selected by this branch.

        if (sense.IsBetter(right, left)) // Use the predicate's outcome to decide whether to enter the guarded work.
            return 1; // Return the ordering result selected by the comparison above.

        return 0; // Return the ordering result selected by the comparison above.
    } // End CompareObjectives after resolving its result or failure path.
} // End the scope of the members that make up TwoTierScatterSearchReferenceSetUpdateMethod.

/// <summary>
/// Partial RefSet rebuilding that preserves the quality tier and refills the
/// diversity tier from a fresh diversified population by sequential max-min
/// selection.
/// </summary>
public sealed class MaxMinScatterSearchReferenceSetRebuildingMethod<TSolution> : // Keep the state and operations for MaxMinScatterSearchReferenceSetRebuildingMethod together.
    IScatterSearchReferenceSetRebuildingMethod<TSolution> // Provide the IScatterSearchReferenceSetRebuildingMethod<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for MaxMinScatterSearchReferenceSetRebuildingMethod within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="duplicateDistanceTolerance">Distance tolerance used to identify duplicate solutions.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public MaxMinScatterSearchReferenceSetRebuildingMethod( // Initializes the component with the supplied settings.
        double duplicateDistanceTolerance = 0.0) // Distance tolerance used to identify duplicate solutions.
    { // Establish the initial state of MaxMinScatterSearchReferenceSetRebuildingMethod.
        if (!double.IsFinite(duplicateDistanceTolerance) || // Reject the invalid input or state before the remaining operation can use it.
            duplicateDistanceTolerance < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(duplicateDistanceTolerance)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        DuplicateDistanceTolerance = duplicateDistanceTolerance; // Set the duplicate distance tolerance for later work on this path.
    } // Complete MaxMinScatterSearchReferenceSetRebuildingMethod construction after its initialization steps.

    /// <summary>Distance tolerance used to detect duplicate solutions.</summary>
    public double DuplicateDistanceTolerance { get; } // Distance tolerance used to detect duplicate solutions.

    /// <summary>Attempts to rebuild the reference set using a diversified population.</summary>
    /// <param name="referenceSet">Reference set used or updated by the operation.</param>
    /// <param name="diversifiedPopulation">Diversified candidates considered during rebuilding.</param>
    /// <param name="qualityReferenceSetSize">Requested number of quality-tier entries.</param>
    /// <param name="distance">Distance component used to compare solutions.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="solutionCloner">Component used to retain independent solution snapshots.</param>
    /// <returns>True when the reference set was rebuilt.</returns>
    public bool TryRebuild( // Attempts to rebuild the reference set using a diversified population.
        IList<ScatterSearchReferencePoint<TSolution>> referenceSet, // Reference set used or updated by the operation.
        IReadOnlyList<ScatterSearchReferencePoint<TSolution>> diversifiedPopulation, // Diversified candidates considered during rebuilding.
        int qualityReferenceSetSize, // Requested number of quality-tier entries.
        IScatterSearchDistance<TSolution> distance, // Distance component used to compare solutions.
        OptimizationSense sense, // Direction in which objective values are compared.
        ISolutionCloner<TSolution> solutionCloner) // Component used to retain independent solution snapshots.
    { // Attempt the operation while keeping an explicit outcome for the caller.
        ArgumentNullException.ThrowIfNull(referenceSet); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(diversifiedPopulation); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(distance); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.

        if (qualityReferenceSetSize <= 0 || // Reject the invalid input or state before the remaining operation can use it.
            qualityReferenceSetSize >= referenceSet.Count) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(qualityReferenceSetSize)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        int targetSize = referenceSet.Count; // Keep the target size local to the operation that uses it below.

        var rebuilt = // Keep the rebuilt local to the operation that uses it below.
            new List<ScatterSearchReferencePoint<TSolution>>(targetSize); // Construct the value used for rebuilt before invoking its consumers.

        var qualityTier = // Keep the quality tier local to the operation that uses it below.
            referenceSet // Use the result of ToArray as the quality tier for subsequent work.
                .OrderBy( // Apply the stated ordering key to the sequence.
                    point => point, // Provide the callback that supplies this argument's behavior when invoked.
                    Comparer<ScatterSearchReferencePoint<TSolution>>.Create( // Use the value computed by Create as an input to OrderBy.
                        (left, right) => // Supply a callback that the enclosing operation invokes with its current input.
                        { // Keep the callback's work scoped to the current invocation.
                            if (sense.IsBetter( // Use the optimization direction to decide whether the proposed value improves the reference.
                                    left.Objective, // Use left's objective as an input to IsBetter.
                                    right.Objective)) // Use right's objective as an input to IsBetter.
                            { // Enter the replacement path only for a better objective under the configured sense.
                                return -1; // Return the signed result selected by this branch.
                            } // Keep the improvement update within the successful comparison branch.

                            if (sense.IsBetter( // Use the optimization direction to decide whether the proposed value improves the reference.
                                    right.Objective, // Use right's objective as an input to IsBetter.
                                    left.Objective)) // Use left's objective as an input to IsBetter.
                            { // Enter the replacement path only for a better objective under the configured sense.
                                return 1; // Report the fixed numeric outcome for this case.
                            } // Keep the improvement update within the successful comparison branch.

                            return 0; // Report the fixed numeric outcome for this case.
                        })) // Finish passing the inputs required by this operation.
                .Take(qualityReferenceSetSize) // Restrict the sequence to the requested number of leading entries.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        foreach (ScatterSearchReferencePoint<TSolution> member in qualityTier) // Process each member from the supplied sequence.
        { // Handle the current member from the input sequence.
            rebuilt.Add( // Retain the supplied entry in the destination collection.
                new ScatterSearchReferencePoint<TSolution>( // Construct the value consumed as input 1 to Add.
                    solutionCloner.Clone(member.Solution), // Capture a copy for use independently of subsequent updates.
                    member.Objective, // Read the objective value for ScatterSearchReferencePoint<TSolution>.
                    isNew: false)); // Set the is new input explicitly for ScatterSearchReferencePoint<TSolution>.
        } // Finish the current member before advancing the sequence.

        var remaining = // Keep the remaining local to the operation that uses it below.
            new List<ScatterSearchReferencePoint<TSolution>>( // Construct the value used for remaining before invoking its consumers.
                diversifiedPopulation); // Supply diversifiedPopulation as input 1 to List<ScatterSearchReferencePoint<TSolution>>.

        while (rebuilt.Count < targetSize) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            ScatterSearchReferencePoint<TSolution>? selected = null; // Keep the selected local to the operation that uses it below.
            double selectedDistance = double.NegativeInfinity; // Retain the selected distance for the comparison or update below.

            foreach (ScatterSearchReferencePoint<TSolution> candidate in remaining) // Process each candidate from the supplied sequence.
            { // Handle the current candidate from the input sequence.
                if (IsDuplicate( // Use the predicate's outcome to decide whether to enter the guarded work.
                        rebuilt, // Supply rebuilt as input 1 to IsDuplicate.
                        candidate.Solution, // Use candidate's solution as an input to IsDuplicate.
                        distance)) // Pass the computed distance to IsDuplicate.
                { // Exclude the current entry from the rest of this iteration.
                    continue; // Leave this entry out of the remaining work for the current pass.
                } // Process only entries that survive this filter.

                double minimumDistance = // Retain the minimum distance for the comparison or update below.
                    MinimumDistance( // Compute minimum distance from the inputs supplied in the following call.
                        rebuilt, // Supply rebuilt as input 1 to MinimumDistance.
                        candidate.Solution, // Use candidate's solution as an input to MinimumDistance.
                        distance); // Use the computed distance as an input to the comparison.

                if (minimumDistance > selectedDistance) // Enter this case when the value reaches the upper side of the comparison boundary.
                { // Keep the work that requires this condition separate from its alternative.
                    selectedDistance = minimumDistance; // Set the selected distance for later work on this path.
                    selected = candidate; // Set the selected for later work on this path.
                } // Finish the selected case before the common continuation.
                else if (minimumDistance == selectedDistance && // Require this check together with the preceding predicate.
                         selected is not null && // Require this additional condition before taking the guarded path.
                         sense.IsBetter( // Require this additional condition before taking the guarded path.
                             candidate.Objective, // Use candidate's objective as an input to IsBetter.
                             selected.Objective)) // Use selected's objective as an input to IsBetter.
                { // Enter the replacement path only for a better objective under the configured sense.
                    selected = candidate; // Set the selected for later work on this path.
                } // Keep the improvement update within the successful comparison branch.
            } // Finish the current candidate before advancing the sequence.

            if (selected is null) // Use the completed condition to select whether this branch may proceed.
                return false; // Report that this attempt could not produce a usable result.

            rebuilt.Add( // Retain the supplied entry in the destination collection.
                new ScatterSearchReferencePoint<TSolution>( // Construct the value consumed as input 1 to Add.
                    solutionCloner.Clone(selected.Solution), // Capture a copy for use independently of subsequent updates.
                    selected.Objective, // Read the objective value for ScatterSearchReferencePoint<TSolution>.
                    isNew: true)); // Set the is new input explicitly for ScatterSearchReferencePoint<TSolution>.

            remaining.Remove(selected); // Exclude the selected entry from the collection before later consumers inspect it.
        } // Return to the condition before attempting another pass.

        referenceSet.Clear(); // Discard the previous contents before this storage is reused.

        foreach (ScatterSearchReferencePoint<TSolution> point in rebuilt) // Process each point from the supplied sequence.
            referenceSet.Add(point); // Retain the supplied entry in the destination collection.

        return true; // Report that the attempted operation succeeded.
    } // Return the outcome after resolving the method's success and failure paths.

    private bool IsDuplicate( // Expose the result of is duplicate through the bool contract.
        IReadOnlyList<ScatterSearchReferencePoint<TSolution>> referenceSet, // Receive the reference set through the IReadOnlyList<ScatterSearchReferencePoint<TSolution>> contract.
        TSolution candidate, // Use the candidate solution supplied by the caller.
        IScatterSearchDistance<TSolution> distance) // Use the computed distance supplied by the caller.
    { // Prepare the local state needed to produce the result of IsDuplicate.
        foreach (ScatterSearchReferencePoint<TSolution> member in referenceSet) // Process each member from the supplied sequence.
        { // Handle the current member from the input sequence.
            if (CheckedDistance( // Enter this case when the value reaches the lower side of the comparison boundary.
                    member.Solution, // Use member's solution as an input to CheckedDistance.
                    candidate, // Use the candidate solution as an input to the comparison.
                    distance) <= DuplicateDistanceTolerance) // Use the computed distance as an input to the comparison.
            { // Resolve this case immediately instead of running the rest of the operation.
                return true; // Report that the tested condition holds on this path.
            } // Continue into the remaining work only when this early-return condition does not hold.
        } // Finish the current member before advancing the sequence.

        return false; // Report that the tested condition fails on this path.
    } // End IsDuplicate after resolving its result or failure path.

    private static double MinimumDistance( // Expose the result of minimum distance through the double contract.
        IReadOnlyList<ScatterSearchReferencePoint<TSolution>> referenceSet, // Receive the reference set through the IReadOnlyList<ScatterSearchReferencePoint<TSolution>> contract.
        TSolution candidate, // Use the candidate solution supplied by the caller.
        IScatterSearchDistance<TSolution> distance) // Use the computed distance supplied by the caller.
    { // Prepare the local state needed to produce the result of MinimumDistance.
        double minimum = double.PositiveInfinity; // Keep the minimum local to the operation that uses it below.

        foreach (ScatterSearchReferencePoint<TSolution> member in referenceSet) // Process each member from the supplied sequence.
        { // Handle the current member from the input sequence.
            double value = // Keep the value local to the operation that uses it below.
                CheckedDistance( // Compute value from the inputs supplied in the following call.
                    member.Solution, // Use member's solution as an input to CheckedDistance.
                    candidate, // Use the candidate solution as an input to the comparison.
                    distance); // Use the computed distance as an input to the comparison.

            if (value < minimum) // Enter this case when the value reaches the lower side of the comparison boundary.
                minimum = value; // Set the minimum for later work on this path.
        } // Finish the current member before advancing the sequence.

        return minimum; // Pass the resulting minimum back to the caller.
    } // End MinimumDistance after resolving its result or failure path.

    private static double CheckedDistance( // Expose the result of checked distance through the double contract.
        TSolution left, // Receive the left through the TSolution contract.
        TSolution right, // Receive the right through the TSolution contract.
        IScatterSearchDistance<TSolution> distance) // Use the computed distance supplied by the caller.
    { // Prepare the local state needed to produce the result of CheckedDistance.
        double value = // Keep the value local to the operation that uses it below.
            distance.Distance( // Compute value from the inputs supplied in the following call.
                in left, // Pass left by read-only reference to Distance.
                in right); // Pass right by read-only reference to Distance.

        if (!double.IsFinite(value) || // Reject the invalid input or state before the remaining operation can use it.
            value < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Scatter Search distance functions must return a finite non-negative value."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.

        return value; // Pass the resulting value back to the caller.
    } // End CheckedDistance after resolving its result or failure path.
} // End the scope of the members that make up MaxMinScatterSearchReferenceSetRebuildingMethod.

/// <summary>
/// Representative Glover/Marti/Laguna subset families:
/// Type 1 pairs, Type 2 augmented triples, Type 3 augmented quadruples and
/// Type 4 nested best-i subsets for i = 5..b.
/// Only subsets containing at least one new RefSet member are returned.
/// </summary>
public sealed class GloverScatterSearchSubsetGenerationMethod<TSolution> : // Keep the state and operations for GloverScatterSearchSubsetGenerationMethod together.
    IScatterSearchSubsetGenerationMethod<TSolution> // Provide the IScatterSearchSubsetGenerationMethod<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for GloverScatterSearchSubsetGenerationMethod within this type.
    private readonly OptimizationSense _sense; // Keep the sense as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="sense">Direction in which objective values are compared.</param>
    public GloverScatterSearchSubsetGenerationMethod( // Initializes the component with the supplied settings.
        OptimizationSense sense) => // Direction in which objective values are compared.
        _sense = sense; // Update the objective direction for the current search step.

    /// <summary>Generates subsets from the current reference set.</summary>
    /// <param name="referenceSet">Reference set used or updated by the operation.</param>
    /// <returns>The subsets selected for combination.</returns>
    public IReadOnlyList<ScatterSearchSubset<TSolution>> Generate( // Generates subsets from the current reference set.
        IReadOnlyList<ScatterSearchReferencePoint<TSolution>> referenceSet) // Reference set used or updated by the operation.
    { // Prepare the local state needed to produce the result of Generate.
        ArgumentNullException.ThrowIfNull(referenceSet); // Apply the ThrowIfNull guard before using the current inputs.

        if (referenceSet.Count < 2) // Enter this case when the value reaches the lower side of the comparison boundary.
            return Array.Empty<ScatterSearchSubset<TSolution>>(); // Return the result produced by Empty directly to the caller.

        var ranked = // Keep the ranked local to the operation that uses it below.
            referenceSet // Use the result of ToArray as the ranked for subsequent work.
                .Select( // Project each input entry to the form consumed by the next stage.
                    (point, originalIndex) => // Supply a callback that the enclosing operation invokes with its current input.
                        new RankedPoint(point, originalIndex)) // Finish passing the inputs required by this operation.
                .OrderBy( // Apply the stated ordering key to the sequence.
                    item => item, // Provide the callback that supplies this argument's behavior when invoked.
                    Comparer<RankedPoint>.Create( // Use the value computed by Create as an input to OrderBy.
                        (left, right) => // Supply a callback that the enclosing operation invokes with its current input.
                            CompareObjectives( // Supply the final input to CompareObjectives before using its outcome.
                                left.Point.Objective, // Read the objective value for CompareObjectives.
                                right.Point.Objective, // Read the objective value for CompareObjectives.
                                _sense))) // Use the objective direction as an input to the comparison.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        var result = // Keep the result local to the operation that uses it below.
            new List<ScatterSearchSubset<TSolution>>(); // Construct the value used for result before invoking its consumers.

        var emitted = // Keep the emitted local to the operation that uses it below.
            new HashSet<string>(StringComparer.Ordinal); // Construct the value used for emitted before invoking its consumers.

        var type1 = // Keep the type1 local to the operation that uses it below.
            new List<int[]>(); // Construct the value used for type1 before invoking its consumers.

        for (int i = 0; i < ranked.Length; i++) // Visit each element of ranked in index order.
        { // Process the current item selected by the i index.
            for (int j = i + 1; j < ranked.Length; j++) // Process the indexed range using j to select the current entry.
            { // Process the current item selected by the j index.
                int[] subset = new[] { i, j }; // Keep the subset local to the operation that uses it below.
                type1.Add(subset); // Retain the supplied entry in the destination collection.
                AddIfAdmissible( // Perform the add if admissible operation before continuing with this path.
                    subset, // Supply subset as input 1 to AddIfAdmissible.
                    ranked, // Supply ranked as input 2 to AddIfAdmissible.
                    emitted, // Supply emitted as input 3 to AddIfAdmissible.
                    result); // Supply result as input 4 to AddIfAdmissible.
            } // Finish the current indexed update before advancing j.
        } // Finish the current indexed update before advancing i.

        var type2 = // Keep the type2 local to the operation that uses it below.
            new List<int[]>(); // Construct the value used for type2 before invoking its consumers.

        foreach (int[] pair in type1) // Process each pair from the supplied sequence.
        { // Handle the current pair from the input sequence.
            int bestOutside = // Keep the best outside available while comparing subsequent candidates.
                FindBestOutside( // Compute best outside from the inputs supplied in the following call.
                    ranked.Length, // Use ranked's length as an input to FindBestOutside.
                    pair); // Supply pair as input 2 to FindBestOutside.

            if (bestOutside < 0) // Enter this case when the value reaches the lower side of the comparison boundary.
                continue; // Leave this entry out of the remaining work for the current pass.

            int[] triple = // Keep the triple local to the operation that uses it below.
                pair // Use the result of ToArray as the triple for subsequent work.
                    .Append(bestOutside) // Read or invoke the append member on the value produced above.
                    .OrderBy(static value => value) // Apply the stated ordering key to the sequence.
                    .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

            if (AddUniqueRaw(type2, triple)) // Use the predicate's outcome to decide whether to enter the guarded work.
            { // Keep the work that depends on this condition within the guarded path.
                AddIfAdmissible( // Perform the add if admissible operation before continuing with this path.
                    triple, // Supply triple as input 1 to AddIfAdmissible.
                    ranked, // Supply ranked as input 2 to AddIfAdmissible.
                    emitted, // Supply emitted as input 3 to AddIfAdmissible.
                    result); // Supply result as input 4 to AddIfAdmissible.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the current pair before advancing the sequence.

        var type3 = // Keep the type3 local to the operation that uses it below.
            new List<int[]>(); // Construct the value used for type3 before invoking its consumers.

        foreach (int[] triple in type2) // Process each triple from the supplied sequence.
        { // Handle the current triple from the input sequence.
            int bestOutside = // Keep the best outside available while comparing subsequent candidates.
                FindBestOutside( // Compute best outside from the inputs supplied in the following call.
                    ranked.Length, // Use ranked's length as an input to FindBestOutside.
                    triple); // Supply triple as input 2 to FindBestOutside.

            if (bestOutside < 0) // Enter this case when the value reaches the lower side of the comparison boundary.
                continue; // Leave this entry out of the remaining work for the current pass.

            int[] quadruple = // Keep the quadruple local to the operation that uses it below.
                triple // Use the result of ToArray as the quadruple for subsequent work.
                    .Append(bestOutside) // Read or invoke the append member on the value produced above.
                    .OrderBy(static value => value) // Apply the stated ordering key to the sequence.
                    .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

            if (AddUniqueRaw(type3, quadruple)) // Use the predicate's outcome to decide whether to enter the guarded work.
            { // Keep the work that depends on this condition within the guarded path.
                AddIfAdmissible( // Perform the add if admissible operation before continuing with this path.
                    quadruple, // Supply quadruple as input 1 to AddIfAdmissible.
                    ranked, // Supply ranked as input 2 to AddIfAdmissible.
                    emitted, // Supply emitted as input 3 to AddIfAdmissible.
                    result); // Supply result as input 4 to AddIfAdmissible.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the current triple before advancing the sequence.

        for (int size = 5; size <= ranked.Length; size++) // Process the indexed range using size to select the current entry.
        { // Process the current item selected by the size index.
            int[] bestSubset = // Keep the best subset available while comparing subsequent candidates.
                Enumerable // Use the result of ToArray as the best subset for subsequent work.
                    .Range(0, size) // Read or invoke the range member on the value produced above.
                    .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

            AddIfAdmissible( // Perform the add if admissible operation before continuing with this path.
                bestSubset, // Supply bestSubset as input 1 to AddIfAdmissible.
                ranked, // Supply ranked as input 2 to AddIfAdmissible.
                emitted, // Supply emitted as input 3 to AddIfAdmissible.
                result); // Supply result as input 4 to AddIfAdmissible.
        } // Finish the current indexed update before advancing size.

        return result; // Pass the resulting result back to the caller.
    } // End Generate after resolving its result or failure path.

    private static bool AddUniqueRaw( // Expose the result of add unique raw through the bool contract.
        IList<int[]> target, // Use the target candidate index supplied by the caller.
        int[] subset) // Receive the subset through the int[] contract.
    { // Prepare the local state needed to produce the result of AddUniqueRaw.
        string key = // Keep the key local to the operation that uses it below.
            string.Join( // Compute key from the inputs supplied in the following call.
                ",", // Supply the literal text used by Join on this path.
                subset); // Supply subset as input 2 to Join.

        foreach (int[] existing in target) // Process each existing from the supplied sequence.
        { // Handle the current existing from the input sequence.
            if (string.Equals( // Use the predicate's outcome to decide whether to enter the guarded work.
                    string.Join(",", existing), // Use the value computed by Join as an input to Equals.
                    key, // Supply key as input 2 to Equals.
                    StringComparison.Ordinal)) // Use StringComparison's ordinal as an input to Equals.
            { // Resolve this case immediately instead of running the rest of the operation.
                return false; // Report the negative outcome for this path.
            } // Continue into the remaining work only when this early-return condition does not hold.
        } // Finish the current existing before advancing the sequence.

        target.Add(subset); // Retain the supplied entry in the destination collection.
        return true; // Report the affirmative outcome for this path.
    } // End AddUniqueRaw after resolving its result or failure path.

    private static void AddIfAdmissible( // Perform add if admissible using the supplied inputs.
        int[] rankedIndices, // Receive the ranked indices through the int[] contract.
        IReadOnlyList<RankedPoint> ranked, // Receive the ranked through the IReadOnlyList<RankedPoint> contract.
        ISet<string> emitted, // Receive the emitted through the ISet<string> contract.
        ICollection<ScatterSearchSubset<TSolution>> result) // Receive the result through the ICollection<ScatterSearchSubset<TSolution>> contract.
    { // Limit intermediate state for AddIfAdmissible to the current operation.
        var members = // Keep the members local to the operation that uses it below.
            rankedIndices // Use the result of ToArray as the members for subsequent work.
                .Select(index => ranked[index].Point) // Project each input entry to the form consumed by the next stage.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        if (!members.Any(static point => point.IsNew)) // Handle the case rejected by the predicate.
            return; // Leave the operation without executing the remaining statements.

        string key = // Keep the key local to the operation that uses it below.
            string.Join( // Compute key from the inputs supplied in the following call.
                ",", // Supply the literal text used by Join on this path.
                rankedIndices.OrderBy(static value => value)); // Use the value computed by OrderBy as an input to Join.

        if (!emitted.Add(key)) // Handle the case rejected by the predicate.
            return; // Leave the operation without executing the remaining statements.

        result.Add( // Retain the supplied entry in the destination collection.
            new ScatterSearchSubset<TSolution>( // Construct the value consumed as input 1 to Add.
                members)); // Supply members as input 1 to ScatterSearchSubset<TSolution>.
    } // Return control to the caller after AddIfAdmissible completes.

    private static int FindBestOutside( // Expose the result of find best outside through the int contract.
        int count, // Receive the count through the int contract.
        IReadOnlyCollection<int> current) // Use the incumbent solution supplied by the caller.
    { // Prepare the local state needed to produce the result of FindBestOutside.
        for (int i = 0; i < count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (!current.Contains(i)) // Handle the case rejected by the predicate.
                return i; // Return the i established by this path.
        } // Finish the current indexed update before advancing i.

        return -1; // Return the signed result selected by this branch.
    } // End FindBestOutside after resolving its result or failure path.

    private static int CompareObjectives( // Expose the result of compare objectives through the int contract.
        double left, // Receive the left through the double contract.
        double right, // Receive the right through the double contract.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of CompareObjectives.
        if (sense.IsBetter(left, right)) // Use the predicate's outcome to decide whether to enter the guarded work.
            return -1; // Return the signed result selected by this branch.

        if (sense.IsBetter(right, left)) // Use the predicate's outcome to decide whether to enter the guarded work.
            return 1; // Return the ordering result selected by the comparison above.

        return 0; // Return the ordering result selected by the comparison above.
    } // End CompareObjectives after resolving its result or failure path.

    private sealed record RankedPoint( // Keep the supplied values together in the RankedPoint record.
        ScatterSearchReferencePoint<TSolution> Point, // Receive the point through the ScatterSearchReferencePoint<TSolution> contract.
        int OriginalIndex); // Use the caller's original index to scope this operation.
} // End the scope of the members that make up GloverScatterSearchSubsetGenerationMethod.
