using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.HyperHeuristics.LateAcceptanceHyperHeuristic; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Late Acceptance Hyper Heuristic.</summary>
public static class LateAcceptanceHyperHeuristicOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Examination Timetabling Using Late Acceptance Hyper-heuristics</i> (2009).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Ozcan, Bykov, Birben & Burke", // Preserve the author attribution and order used by this catalog record.
            2009, // Store the year as a bibliographic field independently of the title.
            "Examination Timetabling Using Late Acceptance Hyper-heuristics", // Use the publication title for human-readable provenance.
            "IEEE Congress on Evolutionary Computation 2009, 997-1004", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/CEC.2009.4983054"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
