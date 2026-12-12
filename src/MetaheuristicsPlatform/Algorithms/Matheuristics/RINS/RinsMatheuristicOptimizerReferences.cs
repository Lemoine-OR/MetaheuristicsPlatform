using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.RINS; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Rins Matheuristic.</summary>
public static class RinsMatheuristicOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Exploring relaxation induced neighborhoods to improve MIP solutions</i> (2005).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Danna, Rothberg & Le Pape", // Preserve the author attribution and order used by this catalog record.
            2005, // Store the year as a bibliographic field independently of the title.
            "Exploring relaxation induced neighborhoods to improve MIP solutions", // Use the publication title for human-readable provenance.
            "Mathematical Programming 102(1), 71-90", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/s10107-004-0518-7"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
