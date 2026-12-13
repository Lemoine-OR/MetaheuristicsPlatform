using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.HyperHeuristics.CaseBasedHyperHeuristic; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Case Based Hyper Heuristic.</summary>
public static class CaseBasedHyperHeuristicOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Case Based Heuristic Selection for Timetabling Problems</i> (2006).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Burke, Petrovic & Qu", // Preserve the author attribution and order used by this catalog record.
            2006, // Store the year as a bibliographic field independently of the title.
            "Case Based Heuristic Selection for Timetabling Problems", // Use the publication title for human-readable provenance.
            "Journal of Scheduling 9(2), 115-132", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/s10951-006-6775-y"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
