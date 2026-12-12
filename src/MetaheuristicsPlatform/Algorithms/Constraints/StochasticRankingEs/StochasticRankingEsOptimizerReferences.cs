using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Constraints.StochasticRankingEs; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Stochastic Ranking Es.</summary>
public static class StochasticRankingEsOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Stochastic ranking for constrained evolutionary optimization</i> (2000).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Runarsson & Yao", // Preserve the author attribution and order used by this catalog record.
            2000, // Store the year as a bibliographic field independently of the title.
            "Stochastic ranking for constrained evolutionary optimization", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 4(3), 284-294", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/4235.873238"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
