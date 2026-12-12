using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.HyperHeuristics.DynamicMabHyperHeuristic; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Dynamic Mab Hyper Heuristic.</summary>
public static class DynamicMabHyperHeuristicOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Adaptive Operator Selection with Dynamic Multi-Armed Bandits</i> (2008).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Da Costa, Fialho, Schoenauer & Sebag", // Preserve the author attribution and order used by this catalog record.
            2008, // Store the year as a bibliographic field independently of the title.
            "Adaptive Operator Selection with Dynamic Multi-Armed Bandits", // Use the publication title for human-readable provenance.
            "GECCO 2008", // Carry the recorded venue or edition details for citation rendering.
            "10.1145/1389095.1389272"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
