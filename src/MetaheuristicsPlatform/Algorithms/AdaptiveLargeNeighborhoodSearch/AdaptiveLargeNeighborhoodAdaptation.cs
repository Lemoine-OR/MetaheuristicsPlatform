using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch;

/// <summary>Tracks scores and weights for adaptive destroy and repair selection.</summary>
public static class AdaptiveLargeNeighborhoodAdaptation // Tracks scores and weights for adaptive destroy and repair selection.
{ // Keep the implementation and owned state for AdaptiveLargeNeighborhoodAdaptation within this type.
    /// <summary>Samples an index using the supplied weights.</summary>
    /// <param name="weights">Weights used or written by the operation.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The index selected by weighted sampling.</returns>
    public static int SelectIndex(IReadOnlyList<double> weights, IRandomSource random) // Samples an index using the supplied weights.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        ArgumentNullException.ThrowIfNull(weights);
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (weights.Count == 0)
            throw new ArgumentException("Adaptive LNS operator pool must be non-empty.", nameof(weights));

        double total = 0.0; // Initialize the running sum before accumulating contributions.
        for (int i = 0; i < weights.Count; i++)
        { // Process the current item selected by the i index.
            double weight = weights[i]; // Read the configured weight data from the relevant indexed position.
            if (!double.IsFinite(weight) || weight < 0.0)
                throw new ArgumentOutOfRangeException(nameof(weights));
            total += weight; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing i.

        if (!double.IsFinite(total))
            throw new InvalidOperationException("Adaptive LNS operator-weight sum is non-finite.");

        if (total <= 0.0) // Handle the case where the running sum has no positive value.
            return random.NextInt32(weights.Count);

        double target = random.NextDouble() * total;
        double cumulative = 0.0;

        for (int i = 0; i < weights.Count; i++)
        { // Process the current item selected by the i index.
            cumulative += weights[i];
            if (target < cumulative)
                return i;
        } // Finish the current indexed update before advancing i.

        return weights.Count - 1;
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
        if (!double.IsFinite(currentWeight) || currentWeight < 0.0)
            throw new ArgumentOutOfRangeException(nameof(currentWeight));
        if (!double.IsFinite(accumulatedScore) || accumulatedScore < 0.0)
            throw new ArgumentOutOfRangeException(nameof(accumulatedScore));
        if (usageCount < 0)
            throw new ArgumentOutOfRangeException(nameof(usageCount));
        if (!double.IsFinite(reactionFactor) || reactionFactor < 0.0 || reactionFactor > 1.0)
            throw new ArgumentOutOfRangeException(nameof(reactionFactor));

        if (usageCount == 0)
            return currentWeight; // Pass the resulting current weight back to the caller.

        double averageScore = accumulatedScore / usageCount;

        return ((1.0 - reactionFactor) * currentWeight) +
               (reactionFactor * averageScore);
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

        if (!isNovel) return 0.0;
        if (isNewGlobalBest) return parameters.GlobalBestReward;
        if (accepted && improvesCurrent) return parameters.ImprovingReward;
        if (accepted) return parameters.AcceptedReward;
        return 0.0;
    } // End DetermineReward after resolving its result or failure path.
} // End the scope of the members that make up AdaptiveLargeNeighborhoodAdaptation.
