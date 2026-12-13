using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.HyperHeuristics.TabuSearchHyperHeuristic; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Tabu Search Hyper Heuristic.</summary>
public static class TabuSearchHyperHeuristicOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>A Tabu-Search Hyperheuristic for Timetabling and Rostering</i> (2003).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Burke, Kendall & Soubeiga", // Preserve the author attribution and order used by this catalog record.
            2003, // Store the year as a bibliographic field independently of the title.
            "A Tabu-Search Hyperheuristic for Timetabling and Rostering", // Use the publication title for human-readable provenance.
            "Journal of Heuristics 9(6), 451-470", // Carry the recorded venue or edition details for citation rendering.
            "10.1023/B:HEUR.0000012446.94732.B6"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
