using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Algorithms.ScatterSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.ScatterSearch namespace.

/// <summary>
/// Classical simple RefSet rule:
/// initial best-quality tier + max-min diversity tier,
/// followed by strict quality replacement of the current worst distinct member.
/// </summary>
public sealed class ClassicalScatterSearchReferenceSetUpdateMethod<TSolution> : // Keep the state and operations for ClassicalScatterSearchReferenceSetUpdateMethod together.
    IScatterSearchReferenceSetUpdateMethod<TSolution> // Provide the IScatterSearchReferenceSetUpdateMethod<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for ClassicalScatterSearchReferenceSetUpdateMethod within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="duplicateDistanceTolerance">Distance tolerance used to identify duplicate solutions.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public ClassicalScatterSearchReferenceSetUpdateMethod( // Initializes the component with the supplied settings.
        double duplicateDistanceTolerance = 0.0) // Distance tolerance used to identify duplicate solutions.
    { // Establish the initial state of ClassicalScatterSearchReferenceSetUpdateMethod.
        if (!double.IsFinite(duplicateDistanceTolerance) || // Reject the invalid input or state before the remaining operation can use it.
            duplicateDistanceTolerance < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(duplicateDistanceTolerance)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        DuplicateDistanceTolerance = // Set the duplicate distance tolerance for later work on this path.
            duplicateDistanceTolerance; // Use this value for the duplicate distance tolerance update.
    } // Complete ClassicalScatterSearchReferenceSetUpdateMethod construction after its initialization steps.

    /// <summary>Distance tolerance used to detect duplicate solutions.</summary>
    public double DuplicateDistanceTolerance { get; } // Distance tolerance used to detect duplicate solutions.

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

        if (referenceSetSize < 2) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(referenceSetSize)); // Stop this path and report the exception instead of returning a partial result.

        if (qualityReferenceSetSize <= 0 || // Reject the invalid input or state before the remaining operation can use it.
            qualityReferenceSetSize >= referenceSetSize) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(qualityReferenceSetSize)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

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
            if (referenceSet.Count >= qualityReferenceSetSize) // Enter this case when the value reaches the upper side of the comparison boundary.
                break; // End the current traversal once this branch establishes its outcome.

            if (IsDuplicate( // Use the predicate's outcome to decide whether to enter the guarded work.
                    referenceSet, // Supply referenceSet as input 1 to IsDuplicate.
                    candidate.Solution, // Use candidate's solution as an input to IsDuplicate.
                    distance)) // Pass the computed distance to IsDuplicate.
            { // Exclude the current entry from the rest of this iteration.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Process only entries that survive this filter.

            referenceSet.Add( // Retain the supplied entry in the destination collection.
                ClonePoint( // Use the value computed by ClonePoint as an input to Add.
                    candidate, // Pass the candidate solution to ClonePoint.
                    solutionCloner)); // Pass the solution snapshot policy to ClonePoint.

            remaining.Remove(candidate); // Exclude the selected entry from the collection before later consumers inspect it.
        } // Finish the current candidate before advancing the sequence.

        if (referenceSet.Count < qualityReferenceSetSize) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "The diversified population does not contain enough distinct solutions for the quality tier."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        while (referenceSet.Count < referenceSetSize) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            ScatterSearchReferencePoint<TSolution>? selected = // Keep the selected local to the operation that uses it below.
                null; // Provide the initial value for the selected.

            double selectedDistance = // Retain the selected distance for the comparison or update below.
                double.NegativeInfinity; // Read the current negative infinity into the local selected distance.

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
                    selectedDistance = // Set the selected distance for later work on this path.
                        minimumDistance; // Use this value for the selected distance update.

                    selected = // Set the selected for later work on this path.
                        candidate; // Use this value for the selected update.
                } // Finish the selected case before the common continuation.
                else if (minimumDistance == selectedDistance && // Require this check together with the preceding predicate.
                         selected is not null && // Require this additional condition before taking the guarded path.
                         sense.IsBetter( // Require this additional condition before taking the guarded path.
                             candidate.Objective, // Use candidate's objective as an input to IsBetter.
                             selected.Objective)) // Use selected's objective as an input to IsBetter.
                { // Enter the replacement path only for a better objective under the configured sense.
                    selected = // Set the selected for later work on this path.
                        candidate; // Use this value for the selected update.
                } // Keep the improvement update within the successful comparison branch.
            } // Finish the current candidate before advancing the sequence.

            if (selected is null) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The diversified population does not contain enough distinct solutions to fill the RefSet diversity tier."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Continue into the operation only when the guard permits it.

            referenceSet.Add( // Retain the supplied entry in the destination collection.
                ClonePoint( // Use the value computed by ClonePoint as an input to Add.
                    selected, // Supply selected as input 1 to ClonePoint.
                    solutionCloner)); // Pass the solution snapshot policy to ClonePoint.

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

        if (referenceSet.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException("The RefSet cannot be empty.", nameof(referenceSet)); // Stop this path and report the exception instead of returning a partial result.

        if (IsDuplicate( // Use the predicate's outcome to decide whether to enter the guarded work.
                referenceSet, // Supply referenceSet as input 1 to IsDuplicate.
                candidate.Solution, // Use candidate's solution as an input to IsDuplicate.
                distance)) // Pass the computed distance to IsDuplicate.
        { // Resolve this case immediately instead of running the rest of the operation.
            return false; // Report that this attempt could not produce a usable result.
        } // Continue into the remaining work only when this early-return condition does not hold.

        int worstIndex = 0; // Record the worst index for later lookup or update.

        for (int i = 1; i < referenceSet.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (sense.IsBetter( // Use the optimization direction to decide whether the proposed value improves the reference.
                    referenceSet[worstIndex].Objective, // Read the objective value for IsBetter.
                    referenceSet[i].Objective)) // Read the objective value for IsBetter.
            { // Enter the replacement path only for a better objective under the configured sense.
                worstIndex = i; // Set the worst index for later work on this path.
            } // Keep the improvement update within the successful comparison branch.
        } // Finish the current indexed update before advancing i.

        if (!sense.IsBetter( // Handle the case rejected by the predicate.
                candidate.Objective, // Use candidate's objective as an input to IsBetter.
                referenceSet[worstIndex].Objective)) // Read the objective value for IsBetter.
        { // Enter the replacement path only for a better objective under the configured sense.
            return false; // Report that this attempt could not produce a usable result.
        } // Keep the improvement update within the successful comparison branch.

        referenceSet[worstIndex] = // Store this step's value in the selected entry of referenceSet.
            ClonePoint( // Use the result of ClonePoint to refresh the selected buffer entry.
                candidate, // Pass the candidate solution to ClonePoint.
                solutionCloner); // Pass the solution snapshot policy to ClonePoint.

        return true; // Report that the attempted operation succeeded.
    } // Return the outcome after resolving the method's success and failure paths.

    private ScatterSearchReferencePoint<TSolution> ClonePoint( // Expose the result of clone point through the ScatterSearchReferencePoint<TSolution> contract.
        ScatterSearchReferencePoint<TSolution> point, // Receive the point through the ScatterSearchReferencePoint<TSolution> contract.
        ISolutionCloner<TSolution> solutionCloner) => // Use the solution snapshot policy supplied by the caller.
        new( // Assemble the target-typed result using the ordered inputs below.
            solutionCloner.Clone(point.Solution), // Capture a copy for use independently of subsequent updates.
            point.Objective, // Read the objective value for the enclosing constructor.
            isNew: true); // Set the is new input explicitly for the target-typed constructor.

    private bool IsDuplicate( // Expose the result of is duplicate through the bool contract.
        IList<ScatterSearchReferencePoint<TSolution>> referenceSet, // Receive the reference set through the IList<ScatterSearchReferencePoint<TSolution>> contract.
        TSolution candidate, // Use the candidate solution supplied by the caller.
        IScatterSearchDistance<TSolution> distance) // Use the computed distance supplied by the caller.
    { // Prepare the local state needed to produce the result of IsDuplicate.
        foreach (ScatterSearchReferencePoint<TSolution> member in referenceSet) // Process each member from the supplied sequence.
        { // Handle the current member from the input sequence.
            double value = // Keep the value local to the operation that uses it below.
                CheckedDistance( // Compute value from the inputs supplied in the following call.
                    member.Solution, // Use member's solution as an input to CheckedDistance.
                    candidate, // Use the candidate solution as an input to the comparison.
                    distance); // Use the computed distance as an input to the comparison.

            if (value <= DuplicateDistanceTolerance) // Enter this case when the value reaches the lower side of the comparison boundary.
                return true; // Report that the tested condition holds on this path.
        } // Finish the current member before advancing the sequence.

        return false; // Report that the tested condition fails on this path.
    } // End IsDuplicate after resolving its result or failure path.

    private static double MinimumDistance( // Expose the result of minimum distance through the double contract.
        IList<ScatterSearchReferencePoint<TSolution>> referenceSet, // Receive the reference set through the IList<ScatterSearchReferencePoint<TSolution>> contract.
        TSolution candidate, // Use the candidate solution supplied by the caller.
        IScatterSearchDistance<TSolution> distance) // Use the computed distance supplied by the caller.
    { // Prepare the local state needed to produce the result of MinimumDistance.
        double minimum = // Keep the minimum local to the operation that uses it below.
            double.PositiveInfinity; // Read the current positive infinity into the local minimum.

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
} // End the scope of the members that make up ClassicalScatterSearchReferenceSetUpdateMethod.
