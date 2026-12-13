using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Algorithms.ScatterSearch;

/// <summary>
/// Controls when the subset schedule is refreshed after a RefSet admission.
/// RoundSnapshot preserves the v0.39.0 lifecycle. DynamicImmediate stops the
/// current schedule after an admission so the next combination round is built
/// from the updated RefSet.
/// </summary>
public enum ScatterSearchReferenceSetRefreshMode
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
public interface IScatterSearchReferenceSetRebuildingMethod<TSolution>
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
public sealed class TwoTierScatterSearchReferenceSetUpdateMethod<TSolution> :
    IScatterSearchReferenceSetUpdateMethod<TSolution>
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
        if (qualityTierSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(qualityTierSize));

        if (!double.IsFinite(duplicateDistanceTolerance) ||
            duplicateDistanceTolerance < 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(duplicateDistanceTolerance));
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(minimumQualityDistance) ||
            minimumQualityDistance < 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(minimumQualityDistance));
        } // Keep the validation failure inside the guard condition.

        QualityTierSize = qualityTierSize;
        DuplicateDistanceTolerance = duplicateDistanceTolerance;
        MinimumQualityDistance = minimumQualityDistance;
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
        ArgumentNullException.ThrowIfNull(referenceSet);
        ArgumentNullException.ThrowIfNull(population); // Require the current candidate set before selecting or updating members.
        ArgumentNullException.ThrowIfNull(distance);
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.

        if (qualityReferenceSetSize != QualityTierSize)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "The configured quality tier must equal ScatterSearchParameters.QualityReferenceSetSize.",
                nameof(qualityReferenceSetSize));
        } // Continue into the operation only when the guard permits it.

        if (referenceSetSize <= QualityTierSize)
            throw new ArgumentOutOfRangeException(nameof(referenceSetSize));

        if (population.Count < referenceSetSize)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "The diversified population is smaller than the requested RefSet.",
                nameof(population));
        } // Continue into the operation only when the guard permits it.

        referenceSet.Clear();

        var ordered =
            population
                .OrderBy(
                    point => point,
                    Comparer<ScatterSearchReferencePoint<TSolution>>.Create(
                        (left, right) =>
                            CompareObjectives(
                                left.Objective,
                                right.Objective,
                                sense))) // Use the objective direction as an input to the comparison.
                .ToList(); // Materialize the sequence for stable indexed access or local changes.

        var remaining =
            new List<ScatterSearchReferencePoint<TSolution>>(ordered); // Construct the value used for remaining before invoking its consumers.

        foreach (ScatterSearchReferencePoint<TSolution> candidate in ordered)
        { // Handle the current candidate from the input sequence.
            if (referenceSet.Count >= QualityTierSize)
                break; // End the current traversal once this branch establishes its outcome.

            if (IsDuplicate(
                    referenceSet,
                    candidate.Solution,
                    distance)) // Pass the computed distance to IsDuplicate.
            {
                continue; // Leave this entry out of the remaining work for the current pass.
            }

            if (referenceSet.Count > 0 &&
                MinimumDistance(
                    referenceSet,
                    candidate.Solution,
                    distance) < MinimumQualityDistance) // Use the computed distance as an input to the comparison.
            { // Apply the case selected by the size of the inputs or current state.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Finish processing the size-dependent case.

            referenceSet.Add(
                ClonePoint(
                    candidate, // Pass the candidate solution to ClonePoint.
                    solutionCloner, // Pass the solution snapshot policy to ClonePoint.
                    isNew: true)); // Set the is new input explicitly for ClonePoint.

            remaining.Remove(candidate);
        } // Finish the current candidate before advancing the sequence.

        if (referenceSet.Count < QualityTierSize)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "The diversified population does not contain enough mutually admissible solutions for the quality tier.");
        } // Continue into the operation only when the guard permits it.

        while (referenceSet.Count < referenceSetSize)
        { // Perform one pass while the loop condition still permits progress.
            ScatterSearchReferencePoint<TSolution>? selected = null;
            double selectedDistance = double.NegativeInfinity; // Retain the selected distance for the comparison or update below.

            foreach (ScatterSearchReferencePoint<TSolution> candidate in remaining)
            { // Handle the current candidate from the input sequence.
                if (IsDuplicate(
                        referenceSet,
                        candidate.Solution,
                        distance)) // Pass the computed distance to IsDuplicate.
                {
                    continue; // Leave this entry out of the remaining work for the current pass.
                }

                double minimumDistance = // Retain the minimum distance for the comparison or update below.
                    MinimumDistance( // Compute minimum distance from the inputs supplied in the following call.
                        referenceSet,
                        candidate.Solution,
                        distance); // Use the computed distance as an input to the comparison.

                if (minimumDistance > selectedDistance)
                { // Keep the work that requires this condition separate from its alternative.
                    selectedDistance = minimumDistance;
                    selected = candidate;
                } // Finish the selected case before the common continuation.
                else if (minimumDistance == selectedDistance &&
                         selected is not null &&
                         sense.IsBetter(
                             candidate.Objective,
                             selected.Objective))
                { // Enter the replacement path only for a better objective under the configured sense.
                    selected = candidate;
                } // Keep the improvement update within the successful comparison branch.
            } // Finish the current candidate before advancing the sequence.

            if (selected is null)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The diversified population does not contain enough distinct solutions to fill the diversity tier.");
            } // Continue into the operation only when the guard permits it.

            referenceSet.Add(
                ClonePoint(
                    selected,
                    solutionCloner, // Pass the solution snapshot policy to ClonePoint.
                    isNew: true)); // Set the is new input explicitly for ClonePoint.

            remaining.Remove(selected);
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
        ArgumentNullException.ThrowIfNull(referenceSet);
        ArgumentNullException.ThrowIfNull(candidate);
        ArgumentNullException.ThrowIfNull(distance);
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.

        if (referenceSet.Count <= QualityTierSize)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "A two-tier RefSet must contain at least one diversity member.",
                nameof(referenceSet));
        } // Continue into the operation only when the guard permits it.

        if (IsDuplicate(
                referenceSet,
                candidate.Solution,
                distance)) // Pass the computed distance to IsDuplicate.
        {
            return false; // Report that this attempt could not produce a usable result.
        }

        int worstQualityIndex = 0; // Record the worst quality index for later lookup or update.

        for (int i = 1; i < QualityTierSize; i++)
        { // Process the current item selected by the i index.
            if (sense.IsBetter( // Use the optimization direction to decide whether the proposed value improves the reference.
                    referenceSet[worstQualityIndex].Objective,
                    referenceSet[i].Objective))
            { // Enter the replacement path only for a better objective under the configured sense.
                worstQualityIndex = i;
            } // Keep the improvement update within the successful comparison branch.
        } // Finish the current indexed update before advancing i.

        if (sense.IsBetter( // Use the optimization direction to decide whether the proposed value improves the reference.
                candidate.Objective,
                referenceSet[worstQualityIndex].Objective) &&
            MeetsQualityDistanceAfterReplacement(
                referenceSet,
                worstQualityIndex, // Use the current worst quality index for MeetsQualityDistanceAfterReplacement.
                candidate.Solution,
                distance)) // Use the computed distance as an input to the comparison.
        { // Enter the replacement path only for a better objective under the configured sense.
            referenceSet[worstQualityIndex] = // Store this step's value in the selected entry of referenceSet.
                ClonePoint(
                    candidate, // Pass the candidate solution to ClonePoint.
                    solutionCloner, // Pass the solution snapshot policy to ClonePoint.
                    isNew: true); // Set the is new input explicitly for ClonePoint.

            return true; // Report that the attempted operation succeeded.
        } // Keep the improvement update within the successful comparison branch.

        int leastDiverseIndex = QualityTierSize; // Record the least diverse index for later lookup or update.
        double leastDiversity =
            MinimumDistanceExcluding( // Compute least diversity from the inputs supplied in the following call.
                referenceSet,
                leastDiverseIndex, // Use the current least diverse index for MinimumDistanceExcluding.
                referenceSet[leastDiverseIndex].Solution,
                distance); // Use the computed distance as an input to the comparison.

        for (int i = QualityTierSize + 1; i < referenceSet.Count; i++)
        { // Process the current item selected by the i index.
            double diversity =
                MinimumDistanceExcluding( // Compute diversity from the inputs supplied in the following call.
                    referenceSet,
                    i,
                    referenceSet[i].Solution,
                    distance); // Use the computed distance as an input to the comparison.

            if (diversity < leastDiversity)
            {
                leastDiversity = diversity;
                leastDiverseIndex = i;
            }
        } // Finish the current indexed update before advancing i.

        double candidateDiversity =
            MinimumDistanceExcluding( // Compute candidate diversity from the inputs supplied in the following call.
                referenceSet,
                leastDiverseIndex, // Use the current least diverse index for MinimumDistanceExcluding.
                candidate.Solution,
                distance); // Use the computed distance as an input to the comparison.

        if (candidateDiversity <= leastDiversity)
            return false; // Report that this attempt could not produce a usable result.

        referenceSet[leastDiverseIndex] = // Store this step's value in the selected entry of referenceSet.
            ClonePoint(
                candidate, // Pass the candidate solution to ClonePoint.
                solutionCloner, // Pass the solution snapshot policy to ClonePoint.
                isNew: true); // Set the is new input explicitly for ClonePoint.

        return true; // Report that the attempted operation succeeded.
    } // Return the outcome after resolving the method's success and failure paths.

    private bool MeetsQualityDistanceAfterReplacement(
        IList<ScatterSearchReferencePoint<TSolution>> referenceSet,
        int replacedIndex, // Use the caller's replaced index to scope this operation.
        TSolution candidate, // Use the candidate solution supplied by the caller.
        IScatterSearchDistance<TSolution> distance) // Use the computed distance supplied by the caller.
    { // Prepare the local state needed to produce the result of MeetsQualityDistanceAfterReplacement.
        if (MinimumQualityDistance == 0.0 ||
            QualityTierSize == 1)
        {
            return true;
        }

        double minimum = double.PositiveInfinity;

        for (int i = 0; i < QualityTierSize; i++)
        { // Process the current item selected by the i index.
            if (i == replacedIndex)
                continue; // Leave this entry out of the remaining work for the current pass.

            double value =
                CheckedDistance( // Compute value from the inputs supplied in the following call.
                    referenceSet[i].Solution,
                    candidate, // Use the candidate solution as an input to the comparison.
                    distance); // Use the computed distance as an input to the comparison.

            if (value < minimum)
                minimum = value;
        } // Finish the current indexed update before advancing i.

        return minimum >= MinimumQualityDistance;
    } // End MeetsQualityDistanceAfterReplacement after resolving its result or failure path.

    private bool IsDuplicate(
        IList<ScatterSearchReferencePoint<TSolution>> referenceSet,
        TSolution candidate, // Use the candidate solution supplied by the caller.
        IScatterSearchDistance<TSolution> distance) // Use the computed distance supplied by the caller.
    { // Prepare the local state needed to produce the result of IsDuplicate.
        foreach (ScatterSearchReferencePoint<TSolution> member in referenceSet)
        { // Handle the current member from the input sequence.
            if (CheckedDistance(
                    member.Solution,
                    candidate, // Use the candidate solution as an input to the comparison.
                    distance) <= DuplicateDistanceTolerance) // Use the computed distance as an input to the comparison.
            {
                return true; // Report that the tested condition holds on this path.
            }
        } // Finish the current member before advancing the sequence.

        return false; // Report that the tested condition fails on this path.
    } // End IsDuplicate after resolving its result or failure path.

    private static double MinimumDistance(
        IList<ScatterSearchReferencePoint<TSolution>> referenceSet,
        TSolution candidate, // Use the candidate solution supplied by the caller.
        IScatterSearchDistance<TSolution> distance) // Use the computed distance supplied by the caller.
    { // Prepare the local state needed to produce the result of MinimumDistance.
        double minimum = double.PositiveInfinity;

        foreach (ScatterSearchReferencePoint<TSolution> member in referenceSet)
        { // Handle the current member from the input sequence.
            double value =
                CheckedDistance( // Compute value from the inputs supplied in the following call.
                    member.Solution,
                    candidate, // Use the candidate solution as an input to the comparison.
                    distance); // Use the computed distance as an input to the comparison.

            if (value < minimum)
                minimum = value;
        } // Finish the current member before advancing the sequence.

        return minimum; // Pass the resulting minimum back to the caller.
    } // End MinimumDistance after resolving its result or failure path.

    private static double MinimumDistanceExcluding(
        IList<ScatterSearchReferencePoint<TSolution>> referenceSet,
        int excludedIndex, // Use the caller's excluded index to scope this operation.
        TSolution candidate, // Use the candidate solution supplied by the caller.
        IScatterSearchDistance<TSolution> distance) // Use the computed distance supplied by the caller.
    { // Prepare the local state needed to produce the result of MinimumDistanceExcluding.
        double minimum = double.PositiveInfinity;

        for (int i = 0; i < referenceSet.Count; i++)
        { // Process the current item selected by the i index.
            if (i == excludedIndex)
                continue; // Leave this entry out of the remaining work for the current pass.

            double value =
                CheckedDistance( // Compute value from the inputs supplied in the following call.
                    referenceSet[i].Solution,
                    candidate, // Use the candidate solution as an input to the comparison.
                    distance); // Use the computed distance as an input to the comparison.

            if (value < minimum)
                minimum = value;
        } // Finish the current indexed update before advancing i.

        return minimum; // Pass the resulting minimum back to the caller.
    } // End MinimumDistanceExcluding after resolving its result or failure path.

    private static double CheckedDistance(
        TSolution left,
        TSolution right,
        IScatterSearchDistance<TSolution> distance) // Use the computed distance supplied by the caller.
    { // Prepare the local state needed to produce the result of CheckedDistance.
        double value =
            distance.Distance( // Compute value from the inputs supplied in the following call.
                in left, // Pass left by read-only reference to Distance.
                in right); // Pass right by read-only reference to Distance.

        if (!double.IsFinite(value) ||
            value < 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Scatter Search distance functions must return a finite non-negative value.");
        } // Keep the validation failure inside the guard condition.

        return value; // Pass the resulting value back to the caller.
    } // End CheckedDistance after resolving its result or failure path.

    private static ScatterSearchReferencePoint<TSolution> ClonePoint(
        ScatterSearchReferencePoint<TSolution> point,
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        bool isNew) =>
        new( // Assemble the target-typed result using the ordered inputs below.
            solutionCloner.Clone(point.Solution),
            point.Objective,
            isNew);

    private static int CompareObjectives(
        double left,
        double right,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of CompareObjectives.
        if (sense.IsBetter(left, right))
            return -1;

        if (sense.IsBetter(right, left))
            return 1;

        return 0;
    } // End CompareObjectives after resolving its result or failure path.
} // End the scope of the members that make up TwoTierScatterSearchReferenceSetUpdateMethod.

/// <summary>
/// Partial RefSet rebuilding that preserves the quality tier and refills the
/// diversity tier from a fresh diversified population by sequential max-min
/// selection.
/// </summary>
public sealed class MaxMinScatterSearchReferenceSetRebuildingMethod<TSolution> :
    IScatterSearchReferenceSetRebuildingMethod<TSolution>
{ // Keep the implementation and owned state for MaxMinScatterSearchReferenceSetRebuildingMethod within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="duplicateDistanceTolerance">Distance tolerance used to identify duplicate solutions.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public MaxMinScatterSearchReferenceSetRebuildingMethod( // Initializes the component with the supplied settings.
        double duplicateDistanceTolerance = 0.0) // Distance tolerance used to identify duplicate solutions.
    { // Establish the initial state of MaxMinScatterSearchReferenceSetRebuildingMethod.
        if (!double.IsFinite(duplicateDistanceTolerance) ||
            duplicateDistanceTolerance < 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(duplicateDistanceTolerance));
        } // Keep the validation failure inside the guard condition.

        DuplicateDistanceTolerance = duplicateDistanceTolerance;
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
        ArgumentNullException.ThrowIfNull(referenceSet);
        ArgumentNullException.ThrowIfNull(diversifiedPopulation);
        ArgumentNullException.ThrowIfNull(distance);
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.

        if (qualityReferenceSetSize <= 0 ||
            qualityReferenceSetSize >= referenceSet.Count)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(qualityReferenceSetSize));
        } // Continue into the operation only when the guard permits it.

        int targetSize = referenceSet.Count;

        var rebuilt =
            new List<ScatterSearchReferencePoint<TSolution>>(targetSize); // Construct the value used for rebuilt before invoking its consumers.

        var qualityTier =
            referenceSet
                .OrderBy(
                    point => point,
                    Comparer<ScatterSearchReferencePoint<TSolution>>.Create(
                        (left, right) =>
                        { // Keep the callback's work scoped to the current invocation.
                            if (sense.IsBetter( // Use the optimization direction to decide whether the proposed value improves the reference.
                                    left.Objective,
                                    right.Objective))
                            { // Enter the replacement path only for a better objective under the configured sense.
                                return -1;
                            } // Keep the improvement update within the successful comparison branch.

                            if (sense.IsBetter( // Use the optimization direction to decide whether the proposed value improves the reference.
                                    right.Objective,
                                    left.Objective))
                            { // Enter the replacement path only for a better objective under the configured sense.
                                return 1;
                            } // Keep the improvement update within the successful comparison branch.

                            return 0;
                        }))
                .Take(qualityReferenceSetSize)
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        foreach (ScatterSearchReferencePoint<TSolution> member in qualityTier)
        { // Handle the current member from the input sequence.
            rebuilt.Add(
                new ScatterSearchReferencePoint<TSolution>(
                    solutionCloner.Clone(member.Solution),
                    member.Objective,
                    isNew: false)); // Set the is new input explicitly for ScatterSearchReferencePoint<TSolution>.
        } // Finish the current member before advancing the sequence.

        var remaining =
            new List<ScatterSearchReferencePoint<TSolution>>( // Construct the value used for remaining before invoking its consumers.
                diversifiedPopulation);

        while (rebuilt.Count < targetSize)
        { // Perform one pass while the loop condition still permits progress.
            ScatterSearchReferencePoint<TSolution>? selected = null;
            double selectedDistance = double.NegativeInfinity; // Retain the selected distance for the comparison or update below.

            foreach (ScatterSearchReferencePoint<TSolution> candidate in remaining)
            { // Handle the current candidate from the input sequence.
                if (IsDuplicate(
                        rebuilt,
                        candidate.Solution,
                        distance)) // Pass the computed distance to IsDuplicate.
                {
                    continue; // Leave this entry out of the remaining work for the current pass.
                }

                double minimumDistance = // Retain the minimum distance for the comparison or update below.
                    MinimumDistance( // Compute minimum distance from the inputs supplied in the following call.
                        rebuilt,
                        candidate.Solution,
                        distance); // Use the computed distance as an input to the comparison.

                if (minimumDistance > selectedDistance)
                { // Keep the work that requires this condition separate from its alternative.
                    selectedDistance = minimumDistance;
                    selected = candidate;
                } // Finish the selected case before the common continuation.
                else if (minimumDistance == selectedDistance &&
                         selected is not null &&
                         sense.IsBetter(
                             candidate.Objective,
                             selected.Objective))
                { // Enter the replacement path only for a better objective under the configured sense.
                    selected = candidate;
                } // Keep the improvement update within the successful comparison branch.
            } // Finish the current candidate before advancing the sequence.

            if (selected is null)
                return false; // Report that this attempt could not produce a usable result.

            rebuilt.Add(
                new ScatterSearchReferencePoint<TSolution>(
                    solutionCloner.Clone(selected.Solution),
                    selected.Objective,
                    isNew: true)); // Set the is new input explicitly for ScatterSearchReferencePoint<TSolution>.

            remaining.Remove(selected);
        } // Return to the condition before attempting another pass.

        referenceSet.Clear();

        foreach (ScatterSearchReferencePoint<TSolution> point in rebuilt)
            referenceSet.Add(point);

        return true; // Report that the attempted operation succeeded.
    } // Return the outcome after resolving the method's success and failure paths.

    private bool IsDuplicate(
        IReadOnlyList<ScatterSearchReferencePoint<TSolution>> referenceSet,
        TSolution candidate, // Use the candidate solution supplied by the caller.
        IScatterSearchDistance<TSolution> distance) // Use the computed distance supplied by the caller.
    { // Prepare the local state needed to produce the result of IsDuplicate.
        foreach (ScatterSearchReferencePoint<TSolution> member in referenceSet)
        { // Handle the current member from the input sequence.
            if (CheckedDistance(
                    member.Solution,
                    candidate, // Use the candidate solution as an input to the comparison.
                    distance) <= DuplicateDistanceTolerance) // Use the computed distance as an input to the comparison.
            {
                return true; // Report that the tested condition holds on this path.
            }
        } // Finish the current member before advancing the sequence.

        return false; // Report that the tested condition fails on this path.
    } // End IsDuplicate after resolving its result or failure path.

    private static double MinimumDistance(
        IReadOnlyList<ScatterSearchReferencePoint<TSolution>> referenceSet,
        TSolution candidate, // Use the candidate solution supplied by the caller.
        IScatterSearchDistance<TSolution> distance) // Use the computed distance supplied by the caller.
    { // Prepare the local state needed to produce the result of MinimumDistance.
        double minimum = double.PositiveInfinity;

        foreach (ScatterSearchReferencePoint<TSolution> member in referenceSet)
        { // Handle the current member from the input sequence.
            double value =
                CheckedDistance( // Compute value from the inputs supplied in the following call.
                    member.Solution,
                    candidate, // Use the candidate solution as an input to the comparison.
                    distance); // Use the computed distance as an input to the comparison.

            if (value < minimum)
                minimum = value;
        } // Finish the current member before advancing the sequence.

        return minimum; // Pass the resulting minimum back to the caller.
    } // End MinimumDistance after resolving its result or failure path.

    private static double CheckedDistance(
        TSolution left,
        TSolution right,
        IScatterSearchDistance<TSolution> distance) // Use the computed distance supplied by the caller.
    { // Prepare the local state needed to produce the result of CheckedDistance.
        double value =
            distance.Distance( // Compute value from the inputs supplied in the following call.
                in left, // Pass left by read-only reference to Distance.
                in right); // Pass right by read-only reference to Distance.

        if (!double.IsFinite(value) ||
            value < 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Scatter Search distance functions must return a finite non-negative value.");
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
public sealed class GloverScatterSearchSubsetGenerationMethod<TSolution> :
    IScatterSearchSubsetGenerationMethod<TSolution>
{ // Keep the implementation and owned state for GloverScatterSearchSubsetGenerationMethod within this type.
    private readonly OptimizationSense _sense;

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
        ArgumentNullException.ThrowIfNull(referenceSet);

        if (referenceSet.Count < 2)
            return Array.Empty<ScatterSearchSubset<TSolution>>();

        var ranked =
            referenceSet
                .Select(
                    (point, originalIndex) =>
                        new RankedPoint(point, originalIndex))
                .OrderBy(
                    item => item,
                    Comparer<RankedPoint>.Create(
                        (left, right) =>
                            CompareObjectives(
                                left.Point.Objective,
                                right.Point.Objective,
                                _sense))) // Use the objective direction as an input to the comparison.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        var result =
            new List<ScatterSearchSubset<TSolution>>(); // Construct the value used for result before invoking its consumers.

        var emitted =
            new HashSet<string>(StringComparer.Ordinal); // Construct the value used for emitted before invoking its consumers.

        var type1 =
            new List<int[]>(); // Construct the value used for type1 before invoking its consumers.

        for (int i = 0; i < ranked.Length; i++) // Visit each element of ranked in index order.
        { // Process the current item selected by the i index.
            for (int j = i + 1; j < ranked.Length; j++)
            { // Process the current item selected by the j index.
                int[] subset = new[] { i, j };
                type1.Add(subset);
                AddIfAdmissible(
                    subset,
                    ranked,
                    emitted,
                    result);
            } // Finish the current indexed update before advancing j.
        } // Finish the current indexed update before advancing i.

        var type2 =
            new List<int[]>(); // Construct the value used for type2 before invoking its consumers.

        foreach (int[] pair in type1)
        { // Handle the current pair from the input sequence.
            int bestOutside = // Keep the best outside available while comparing subsequent candidates.
                FindBestOutside( // Compute best outside from the inputs supplied in the following call.
                    ranked.Length,
                    pair);

            if (bestOutside < 0)
                continue; // Leave this entry out of the remaining work for the current pass.

            int[] triple =
                pair
                    .Append(bestOutside)
                    .OrderBy(static value => value)
                    .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

            if (AddUniqueRaw(type2, triple))
            {
                AddIfAdmissible(
                    triple,
                    ranked,
                    emitted,
                    result);
            }
        } // Finish the current pair before advancing the sequence.

        var type3 =
            new List<int[]>(); // Construct the value used for type3 before invoking its consumers.

        foreach (int[] triple in type2)
        { // Handle the current triple from the input sequence.
            int bestOutside = // Keep the best outside available while comparing subsequent candidates.
                FindBestOutside( // Compute best outside from the inputs supplied in the following call.
                    ranked.Length,
                    triple);

            if (bestOutside < 0)
                continue; // Leave this entry out of the remaining work for the current pass.

            int[] quadruple =
                triple
                    .Append(bestOutside)
                    .OrderBy(static value => value)
                    .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

            if (AddUniqueRaw(type3, quadruple))
            {
                AddIfAdmissible(
                    quadruple,
                    ranked,
                    emitted,
                    result);
            }
        } // Finish the current triple before advancing the sequence.

        for (int size = 5; size <= ranked.Length; size++)
        { // Process the current item selected by the size index.
            int[] bestSubset = // Keep the best subset available while comparing subsequent candidates.
                Enumerable
                    .Range(0, size)
                    .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

            AddIfAdmissible(
                bestSubset,
                ranked,
                emitted,
                result);
        } // Finish the current indexed update before advancing size.

        return result; // Pass the resulting result back to the caller.
    } // End Generate after resolving its result or failure path.

    private static bool AddUniqueRaw(
        IList<int[]> target, // Use the target candidate index supplied by the caller.
        int[] subset)
    { // Prepare the local state needed to produce the result of AddUniqueRaw.
        string key =
            string.Join( // Compute key from the inputs supplied in the following call.
                ",",
                subset);

        foreach (int[] existing in target)
        { // Handle the current existing from the input sequence.
            if (string.Equals(
                    string.Join(",", existing),
                    key,
                    StringComparison.Ordinal))
            {
                return false;
            }
        } // Finish the current existing before advancing the sequence.

        target.Add(subset);
        return true;
    } // End AddUniqueRaw after resolving its result or failure path.

    private static void AddIfAdmissible(
        int[] rankedIndices,
        IReadOnlyList<RankedPoint> ranked,
        ISet<string> emitted,
        ICollection<ScatterSearchSubset<TSolution>> result)
    { // Limit intermediate state for AddIfAdmissible to the current operation.
        var members =
            rankedIndices
                .Select(index => ranked[index].Point)
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        if (!members.Any(static point => point.IsNew))
            return;

        string key =
            string.Join( // Compute key from the inputs supplied in the following call.
                ",",
                rankedIndices.OrderBy(static value => value));

        if (!emitted.Add(key))
            return;

        result.Add(
            new ScatterSearchSubset<TSolution>(
                members));
    } // Return control to the caller after AddIfAdmissible completes.

    private static int FindBestOutside(
        int count,
        IReadOnlyCollection<int> current) // Use the incumbent solution supplied by the caller.
    { // Prepare the local state needed to produce the result of FindBestOutside.
        for (int i = 0; i < count; i++)
        { // Process the current item selected by the i index.
            if (!current.Contains(i))
                return i;
        } // Finish the current indexed update before advancing i.

        return -1;
    } // End FindBestOutside after resolving its result or failure path.

    private static int CompareObjectives(
        double left,
        double right,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of CompareObjectives.
        if (sense.IsBetter(left, right))
            return -1;

        if (sense.IsBetter(right, left))
            return 1;

        return 0;
    } // End CompareObjectives after resolving its result or failure path.

    private sealed record RankedPoint(
        ScatterSearchReferencePoint<TSolution> Point,
        int OriginalIndex); // Use the caller's original index to scope this operation.
} // End the scope of the members that make up GloverScatterSearchSubsetGenerationMethod.
