using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Algorithms.ScatterSearch;

/// <summary>
/// Classical simple RefSet rule:
/// initial best-quality tier + max-min diversity tier,
/// followed by strict quality replacement of the current worst distinct member.
/// </summary>
public sealed class ClassicalScatterSearchReferenceSetUpdateMethod<TSolution> :
    IScatterSearchReferenceSetUpdateMethod<TSolution>
{ // Keep the implementation and owned state for ClassicalScatterSearchReferenceSetUpdateMethod within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="duplicateDistanceTolerance">Distance tolerance used to identify duplicate solutions.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public ClassicalScatterSearchReferenceSetUpdateMethod( // Initializes the component with the supplied settings.
        double duplicateDistanceTolerance = 0.0) // Distance tolerance used to identify duplicate solutions.
    { // Establish the initial state of ClassicalScatterSearchReferenceSetUpdateMethod.
        if (!double.IsFinite(duplicateDistanceTolerance) ||
            duplicateDistanceTolerance < 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(duplicateDistanceTolerance));
        } // Keep the validation failure inside the guard condition.

        DuplicateDistanceTolerance =
            duplicateDistanceTolerance;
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
        ArgumentNullException.ThrowIfNull(referenceSet);
        ArgumentNullException.ThrowIfNull(population); // Require the current candidate set before selecting or updating members.
        ArgumentNullException.ThrowIfNull(distance);
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.

        if (referenceSetSize < 2)
            throw new ArgumentOutOfRangeException(nameof(referenceSetSize));

        if (qualityReferenceSetSize <= 0 ||
            qualityReferenceSetSize >= referenceSetSize)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(qualityReferenceSetSize));
        } // Continue into the operation only when the guard permits it.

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
            if (referenceSet.Count >= qualityReferenceSetSize)
                break; // End the current traversal once this branch establishes its outcome.

            if (IsDuplicate(
                    referenceSet,
                    candidate.Solution,
                    distance)) // Pass the computed distance to IsDuplicate.
            {
                continue; // Leave this entry out of the remaining work for the current pass.
            }

            referenceSet.Add(
                ClonePoint(
                    candidate, // Pass the candidate solution to ClonePoint.
                    solutionCloner)); // Pass the solution snapshot policy to ClonePoint.

            remaining.Remove(candidate);
        } // Finish the current candidate before advancing the sequence.

        if (referenceSet.Count < qualityReferenceSetSize)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "The diversified population does not contain enough distinct solutions for the quality tier.");
        } // Continue into the operation only when the guard permits it.

        while (referenceSet.Count < referenceSetSize)
        { // Perform one pass while the loop condition still permits progress.
            ScatterSearchReferencePoint<TSolution>? selected =
                null;

            double selectedDistance = // Retain the selected distance for the comparison or update below.
                double.NegativeInfinity;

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
                    selectedDistance =
                        minimumDistance;

                    selected =
                        candidate;
                } // Finish the selected case before the common continuation.
                else if (minimumDistance == selectedDistance &&
                         selected is not null &&
                         sense.IsBetter(
                             candidate.Objective,
                             selected.Objective))
                { // Enter the replacement path only for a better objective under the configured sense.
                    selected =
                        candidate;
                } // Keep the improvement update within the successful comparison branch.
            } // Finish the current candidate before advancing the sequence.

            if (selected is null)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The diversified population does not contain enough distinct solutions to fill the RefSet diversity tier.");
            } // Continue into the operation only when the guard permits it.

            referenceSet.Add(
                ClonePoint(
                    selected,
                    solutionCloner)); // Pass the solution snapshot policy to ClonePoint.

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

        if (referenceSet.Count == 0)
            throw new ArgumentException("The RefSet cannot be empty.", nameof(referenceSet));

        if (IsDuplicate(
                referenceSet,
                candidate.Solution,
                distance)) // Pass the computed distance to IsDuplicate.
        {
            return false; // Report that this attempt could not produce a usable result.
        }

        int worstIndex = 0; // Record the worst index for later lookup or update.

        for (int i = 1; i < referenceSet.Count; i++)
        { // Process the current item selected by the i index.
            if (sense.IsBetter( // Use the optimization direction to decide whether the proposed value improves the reference.
                    referenceSet[worstIndex].Objective,
                    referenceSet[i].Objective))
            { // Enter the replacement path only for a better objective under the configured sense.
                worstIndex = i;
            } // Keep the improvement update within the successful comparison branch.
        } // Finish the current indexed update before advancing i.

        if (!sense.IsBetter(
                candidate.Objective,
                referenceSet[worstIndex].Objective))
        { // Enter the replacement path only for a better objective under the configured sense.
            return false; // Report that this attempt could not produce a usable result.
        } // Keep the improvement update within the successful comparison branch.

        referenceSet[worstIndex] = // Store this step's value in the selected entry of referenceSet.
            ClonePoint(
                candidate, // Pass the candidate solution to ClonePoint.
                solutionCloner); // Pass the solution snapshot policy to ClonePoint.

        return true; // Report that the attempted operation succeeded.
    } // Return the outcome after resolving the method's success and failure paths.

    private ScatterSearchReferencePoint<TSolution> ClonePoint(
        ScatterSearchReferencePoint<TSolution> point,
        ISolutionCloner<TSolution> solutionCloner) => // Use the solution snapshot policy supplied by the caller.
        new( // Assemble the target-typed result using the ordered inputs below.
            solutionCloner.Clone(point.Solution),
            point.Objective,
            isNew: true); // Set the is new input explicitly for the target-typed constructor.

    private bool IsDuplicate(
        IList<ScatterSearchReferencePoint<TSolution>> referenceSet,
        TSolution candidate, // Use the candidate solution supplied by the caller.
        IScatterSearchDistance<TSolution> distance) // Use the computed distance supplied by the caller.
    { // Prepare the local state needed to produce the result of IsDuplicate.
        foreach (ScatterSearchReferencePoint<TSolution> member in referenceSet)
        { // Handle the current member from the input sequence.
            double value =
                CheckedDistance( // Compute value from the inputs supplied in the following call.
                    member.Solution,
                    candidate, // Use the candidate solution as an input to the comparison.
                    distance); // Use the computed distance as an input to the comparison.

            if (value <= DuplicateDistanceTolerance)
                return true; // Report that the tested condition holds on this path.
        } // Finish the current member before advancing the sequence.

        return false; // Report that the tested condition fails on this path.
    } // End IsDuplicate after resolving its result or failure path.

    private static double MinimumDistance(
        IList<ScatterSearchReferencePoint<TSolution>> referenceSet,
        TSolution candidate, // Use the candidate solution supplied by the caller.
        IScatterSearchDistance<TSolution> distance) // Use the computed distance supplied by the caller.
    { // Prepare the local state needed to produce the result of MinimumDistance.
        double minimum =
            double.PositiveInfinity;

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
} // End the scope of the members that make up ClassicalScatterSearchReferenceSetUpdateMethod.
