using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.ProximitySearch; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Proximity Search Matheuristic.</summary>
public static class ProximitySearchMatheuristicOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Proximity search for 0-1 mixed-integer convex programming</i> (2014).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Fischetti & Monaci", // Preserve the author attribution and order used by this catalog record.
            2014, // Store the year as a bibliographic field independently of the title.
            "Proximity search for 0-1 mixed-integer convex programming", // Use the publication title for human-readable provenance.
            "Journal of Heuristics 20(6), 709-731", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/s10732-014-9266-x"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
