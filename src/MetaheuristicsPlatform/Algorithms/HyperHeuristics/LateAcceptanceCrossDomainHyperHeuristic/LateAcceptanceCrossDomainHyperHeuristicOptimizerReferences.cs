using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.HyperHeuristics.LateAcceptanceCrossDomainHyperHeuristic; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Late Acceptance Cross Domain Hyper Heuristic.</summary>
public static class LateAcceptanceCrossDomainHyperHeuristicOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Late acceptance-based selection hyper-heuristics for cross-domain heuristic search</i> (2013).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Jackson, Ozcan & Drake", // Preserve the author attribution and order used by this catalog record.
            2013, // Store the year as a bibliographic field independently of the title.
            "Late acceptance-based selection hyper-heuristics for cross-domain heuristic search", // Use the publication title for human-readable provenance.
            "13th UK Workshop on Computational Intelligence", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/UKCI.2013.6651310"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
