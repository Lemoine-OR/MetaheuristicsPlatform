using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.ImprovedFeasibilityPump; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Improved Feasibility Pump.</summary>
public static class ImprovedFeasibilityPumpOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Improving the feasibility pump</i> (2007).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Achterberg & Berthold", // Preserve the author attribution and order used by this catalog record.
            2007, // Store the year as a bibliographic field independently of the title.
            "Improving the feasibility pump", // Use the publication title for human-readable provenance.
            "Discrete Optimization 4(1), 77-86", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/j.disopt.2006.10.004"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
