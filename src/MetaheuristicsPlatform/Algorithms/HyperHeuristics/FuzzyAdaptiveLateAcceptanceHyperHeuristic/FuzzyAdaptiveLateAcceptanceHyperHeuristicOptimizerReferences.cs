using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.HyperHeuristics.FuzzyAdaptiveLateAcceptanceHyperHeuristic; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Fuzzy Adaptive Late Acceptance Hyper Heuristic.</summary>
public static class FuzzyAdaptiveLateAcceptanceHyperHeuristicOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Fuzzy adaptive parameter control of a late acceptance hyper-heuristic</i> (2014).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Jackson, Ozcan & John", // Preserve the author attribution and order used by this catalog record.
            2014, // Store the year as a bibliographic field independently of the title.
            "Fuzzy adaptive parameter control of a late acceptance hyper-heuristic", // Use the publication title for human-readable provenance.
            "14th UK Workshop on Computational Intelligence", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/UKCI.2014.6930167"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
