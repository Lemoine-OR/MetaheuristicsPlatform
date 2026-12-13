namespace MetaheuristicsPlatform.Algorithms.ScatterSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.ScatterSearch namespace.

/// <summary>
/// Canonical simple subset generation: all unordered pairs containing at least
/// one reference point that is new since the preceding subset-generation round.
/// </summary>
public sealed class PairwiseNewScatterSearchSubsetGenerationMethod<TSolution> : // Keep the state and operations for PairwiseNewScatterSearchSubsetGenerationMethod together.
    IScatterSearchSubsetGenerationMethod<TSolution> // Provide the IScatterSearchSubsetGenerationMethod<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for PairwiseNewScatterSearchSubsetGenerationMethod within this type.
    /// <summary>Generates subsets from the current reference set.</summary>
    /// <param name="referenceSet">Reference set used or updated by the operation.</param>
    /// <returns>The subsets selected for combination.</returns>
    public IReadOnlyList<ScatterSearchSubset<TSolution>> Generate( // Generates subsets from the current reference set.
        IReadOnlyList<ScatterSearchReferencePoint<TSolution>> referenceSet) // Reference set used or updated by the operation.
    { // Prepare the local state needed to produce the result of Generate.
        ArgumentNullException.ThrowIfNull(referenceSet); // Apply the ThrowIfNull guard before using the current inputs.

        var subsets = // Keep the subsets local to the operation that uses it below.
            new List<ScatterSearchSubset<TSolution>>(); // Construct the value used for subsets before invoking its consumers.

        for (int i = 0; i < referenceSet.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            for (int j = i + 1; j < referenceSet.Count; j++) // Process the indexed range using j to select the current entry.
            { // Process the current item selected by the j index.
                if (!referenceSet[i].IsNew && // Require all the stated predicates before taking this branch.
                    !referenceSet[j].IsNew) // Require this additional condition before taking the guarded path.
                { // Exclude the current entry from the rest of this iteration.
                    continue; // Leave this entry out of the remaining work for the current pass.
                } // Process only entries that survive this filter.

                subsets.Add( // Retain the supplied entry in the destination collection.
                    new ScatterSearchSubset<TSolution>( // Construct the value consumed as input 1 to Add.
                        new[] // Build the sequence from the typed elements supplied below.
                        { // List the values in the order expected by the receiving operation.
                            referenceSet[i], // Set entry 0 in the ordered data supplied by this initializer.
                            referenceSet[j] // Set entry 1 in the ordered data supplied by this initializer.
                        })); // Apply Add at this point before continuing.
            } // Finish the current indexed update before advancing j.
        } // Finish the current indexed update before advancing i.

        return subsets; // Pass the resulting subsets back to the caller.
    } // End Generate after resolving its result or failure path.
} // End the scope of the members that make up PairwiseNewScatterSearchSubsetGenerationMethod.
