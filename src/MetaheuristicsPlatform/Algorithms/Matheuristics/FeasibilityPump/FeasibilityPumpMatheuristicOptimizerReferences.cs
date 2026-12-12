using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.FeasibilityPump; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Feasibility Pump Matheuristic.</summary>
public static class FeasibilityPumpMatheuristicOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>The feasibility pump</i> (2005).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Fischetti, Glover & Lodi", // Preserve the author attribution and order used by this catalog record.
            2005, // Store the year as a bibliographic field independently of the title.
            "The feasibility pump", // Use the publication title for human-readable provenance.
            "Mathematical Programming 104(1), 91-104", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/s10107-004-0570-3"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
