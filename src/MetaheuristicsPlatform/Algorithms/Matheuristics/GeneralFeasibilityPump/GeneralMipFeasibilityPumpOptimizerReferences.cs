using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.GeneralFeasibilityPump; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with General Mip Feasibility Pump.</summary>
public static class GeneralMipFeasibilityPumpOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>A feasibility pump heuristic for general mixed-integer problems</i> (2007).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Bertacco, Fischetti & Lodi", // Preserve the author attribution and order used by this catalog record.
            2007, // Store the year as a bibliographic field independently of the title.
            "A feasibility pump heuristic for general mixed-integer problems", // Use the publication title for human-readable provenance.
            "Discrete Optimization 4(1), 63-76", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/j.disopt.2006.10.001"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
