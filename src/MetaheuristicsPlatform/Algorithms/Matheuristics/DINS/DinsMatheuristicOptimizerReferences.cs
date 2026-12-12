using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.DINS; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Dins Matheuristic.</summary>
public static class DinsMatheuristicOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>DINS, a MIP Improvement Heuristic</i> (2007).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Ghosh", // Preserve the author attribution and order used by this catalog record.
            2007, // Store the year as a bibliographic field independently of the title.
            "DINS, a MIP Improvement Heuristic", // Use the publication title for human-readable provenance.
            "IPCO 2007, LNCS", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/978-3-540-72792-7_24"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
