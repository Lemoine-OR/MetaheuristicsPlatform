namespace MetaheuristicsPlatform.Algorithms.ScatterSearch;

/// <summary>
/// Canonical simple subset generation: all unordered pairs containing at least
/// one reference point that is new since the preceding subset-generation round.
/// </summary>
public sealed class PairwiseNewScatterSearchSubsetGenerationMethod<TSolution> :
    IScatterSearchSubsetGenerationMethod<TSolution>
{
    /// <summary>Generates subsets from the current reference set.</summary>
    /// <param name="referenceSet">Reference set used or updated by the operation.</param>
    /// <returns>The subsets selected for combination.</returns>
    public IReadOnlyList<ScatterSearchSubset<TSolution>> Generate( // Generates subsets from the current reference set.
        IReadOnlyList<ScatterSearchReferencePoint<TSolution>> referenceSet) // Reference set used or updated by the operation.
    {
        ArgumentNullException.ThrowIfNull(referenceSet);

        var subsets =
            new List<ScatterSearchSubset<TSolution>>();

        for (int i = 0; i < referenceSet.Count; i++)
        {
            for (int j = i + 1; j < referenceSet.Count; j++)
            {
                if (!referenceSet[i].IsNew &&
                    !referenceSet[j].IsNew)
                {
                    continue;
                }

                subsets.Add(
                    new ScatterSearchSubset<TSolution>(
                        new[]
                        {
                            referenceSet[i],
                            referenceSet[j]
                        }));
            }
        }

        return subsets;
    }
}
