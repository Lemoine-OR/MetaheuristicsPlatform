using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.HyperHeuristics.GraphBasedHyperHeuristic; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Graph Based Hyper Heuristic.</summary>
public static class GraphBasedHyperHeuristicOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>A graph-based hyper-heuristic for educational timetabling problems</i> (2007).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Burke, McCollum, Meisels, Petrovic & Qu", // Preserve the author attribution and order used by this catalog record.
            2007, // Store the year as a bibliographic field independently of the title.
            "A graph-based hyper-heuristic for educational timetabling problems", // Use the publication title for human-readable provenance.
            "European Journal of Operational Research 176(1), 177-192", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/j.ejor.2005.08.012"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
