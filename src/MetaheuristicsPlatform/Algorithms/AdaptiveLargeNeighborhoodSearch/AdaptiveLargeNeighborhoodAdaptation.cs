using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch namespace.

/// <summary>Tracks scores and weights for adaptive destroy and repair selection.</summary>
public static class AdaptiveLargeNeighborhoodAdaptation // Tracks scores and weights for adaptive destroy and repair selection.
{ // Keep the implementation and owned state for AdaptiveLargeNeighborhoodAdaptation within this type.
    /// <summary>Samples an index using the supplied weights.</summary>
    /// <param name="weights">Weights used or written by the operation.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The index selected by weighted sampling.</returns>
    public static int SelectIndex(IReadOnlyList<double> weights, IRandomSource random) // Samples an index using the supplied weights.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        ArgumentNullException.ThrowIfNull(weights); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (weights.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException("Adaptive LNS operator pool must be non-empty.", nameof(weights)); // Stop this path and report the exception instead of returning a partial result.

        double total = 0.0; // Initialize the running sum before accumulating contributions.
        for (int i = 0; i < weights.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            double weight = weights[i]; // Read the configured weight data from the relevant indexed position.
            if (!double.IsFinite(weight) || weight < 0.0) // Reject the invalid input or state before the remaining operation can use it.
                throw new ArgumentOutOfRangeException(nameof(weights)); // Stop this path and report the exception instead of returning a partial result.
            total += weight; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing i.

        if (!double.IsFinite(total)) // Reject the invalid input or state before the remaining operation can use it.
            throw new InvalidOperationException("Adaptive LNS operator-weight sum is non-finite."); // Stop this path and report the exception instead of returning a partial result.

        if (total <= 0.0) // Handle the case where the running sum has no positive value.
            return random.NextInt32(weights.Count); // Return the result produced by NextInt32 directly to the caller.

        double target = random.NextDouble() * total; // Keep the target local to the operation that uses it below.
        double cumulative = 0.0; // Keep the cumulative local to the operation that uses it below.

        for (int i = 0; i < weights.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            cumulative += weights[i]; // Accumulate this contribution in the cumulative.
            if (target < cumulative) // Enter this case when the value reaches the lower side of the comparison boundary.
                return i; // Return the i established by this path.
        } // Finish the current indexed update before advancing i.

        return weights.Count - 1; // Return the computed value without retaining local intermediate state.
    } // Return the selected item or outcome before the caller applies the next update.

    /// <summary>Combines the old operator weight with the mean reward over its uses.</summary>
    /// <param name="currentWeight">The operator weight at the beginning of adaptation.</param>
    /// <param name="accumulatedScore">The accumulated rewards for the operator during the adaptation window.</param>
    /// <param name="usageCount">The number of operator uses during the adaptation window.</param>
    /// <param name="reactionFactor">The weight assigned to the observed average reward.</param>
    /// <returns>The weight for the next adaptation period.</returns>
    public static double UpdateWeight( // Combines the old operator weight with the mean reward over its uses.
        double currentWeight, // The operator weight at the beginning of adaptation.
        double accumulatedScore, // The accumulated rewards for the operator during the adaptation window.
        int usageCount, // The number of operator uses during the adaptation window.
        double reactionFactor) // The weight assigned to the observed average reward.
    { // Keep the intermediate state for UpdateWeight local to this update.
        if (!double.IsFinite(currentWeight) || currentWeight < 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(currentWeight)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(accumulatedScore) || accumulatedScore < 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(accumulatedScore)); // Stop this path and report the exception instead of returning a partial result.
        if (usageCount < 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(usageCount)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(reactionFactor) || reactionFactor < 0.0 || reactionFactor > 1.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(reactionFactor)); // Stop this path and report the exception instead of returning a partial result.

        if (usageCount == 0) // Apply the case that requires these values to match.
            return currentWeight; // Pass the resulting current weight back to the caller.

        double averageScore = accumulatedScore / usageCount; // Keep the average score local to the operation that uses it below.

        return ((1.0 - reactionFactor) * currentWeight) + // Return the computed value without retaining local intermediate state.
               (reactionFactor * averageScore); // Include this value in the accumulated sum.
    } // Finish the update before the next search step observes the resulting state.

    /// <summary>Chooses a reward from the candidate outcome and novelty flags.</summary>
    /// <param name="isNovel">Whether the candidate qualifies as a new solution.</param>
    /// <param name="isNewGlobalBest">Whether the candidate improves the best known objective.</param>
    /// <param name="improvesCurrent">Whether the candidate improves the incumbent objective.</param>
    /// <param name="accepted">Whether the candidate was accepted.</param>
    /// <param name="parameters">Settings supplied to the session.</param>
    /// <returns>The reward credited to the selected operator pair.</returns>
    public static double DetermineReward( // Chooses a reward from the candidate outcome and novelty flags.
        bool isNovel, // Whether the candidate qualifies as a new solution.
        bool isNewGlobalBest, // Whether the candidate improves the best known objective.
        bool improvesCurrent, // Whether the candidate improves the incumbent objective.
        bool accepted, // Whether the candidate was accepted.
        AdaptiveLargeNeighborhoodSearchParameters parameters) // Settings supplied to the session.
    { // Prepare the local state needed to produce the result of DetermineReward.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.

        if (!isNovel) return 0.0; // Handle the case rejected by the predicate.
        if (isNewGlobalBest) return parameters.GlobalBestReward; // Use the is new global best flag to select this path.
        if (accepted && improvesCurrent) return parameters.ImprovingReward; // Require all the stated predicates before taking this branch.
        if (accepted) return parameters.AcceptedReward; // Use the accepted flag to select this path.
        return 0.0; // Report the fixed numeric outcome for this case.
    } // End DetermineReward after resolving its result or failure path.
} // End the scope of the members that make up AdaptiveLargeNeighborhoodAdaptation.
