using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.RENS; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Rens Matheuristic.</summary>
public static class RensMatheuristicOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>RENS: The optimal rounding</i> (2014).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Berthold", // Preserve the author attribution and order used by this catalog record.
            2014, // Store the year as a bibliographic field independently of the title.
            "RENS: The optimal rounding", // Use the publication title for human-readable provenance.
            "Mathematical Programming Computation 6(1), 33-54", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/s12532-013-0060-9"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
