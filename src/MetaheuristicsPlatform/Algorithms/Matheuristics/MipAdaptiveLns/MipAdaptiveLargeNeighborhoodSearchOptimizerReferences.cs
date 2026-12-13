using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.MipAdaptiveLns; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Mip Adaptive Large Neighborhood Search.</summary>
public static class MipAdaptiveLargeNeighborhoodSearchOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>A hybrid adaptive large neighborhood search heuristic for lot-sizing with setup times</i> (2012).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Muller, Spoorendonk & Pisinger", // Preserve the author attribution and order used by this catalog record.
            2012, // Store the year as a bibliographic field independently of the title.
            "A hybrid adaptive large neighborhood search heuristic for lot-sizing with setup times", // Use the publication title for human-readable provenance.
            "European Journal of Operational Research 218(3), 614-623", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/j.ejor.2011.11.036"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
