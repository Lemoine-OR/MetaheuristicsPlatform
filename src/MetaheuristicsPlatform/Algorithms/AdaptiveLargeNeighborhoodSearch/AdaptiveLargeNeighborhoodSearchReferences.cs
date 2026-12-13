using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Adaptive Large Neighborhood Search.</summary>
public static class AdaptiveLargeNeighborhoodSearchReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>An Adaptive Large Neighborhood Search Heuristic for the Pickup and Delivery Problem with Time Windows</i> (2006).</summary>
    public static ScientificReference RopkePisinger2006 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Ropke & Pisinger", // Preserve the author attribution and order used by this catalog record.
            2006, // Store the year as a bibliographic field independently of the title.
            "An Adaptive Large Neighborhood Search Heuristic for the Pickup and Delivery Problem with Time Windows", // Use the publication title for human-readable provenance.
            "Transportation Science 40(4), 455-472", // Carry the recorded venue or edition details for citation rendering.
            "10.1287/trsc.1050.0135"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>A General Heuristic for Vehicle Routing Problems</i> (2007).</summary>
    public static ScientificReference PisingerRopke2007 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Pisinger & Ropke", // Preserve the author attribution and order used by this catalog record.
            2007, // Store the year as a bibliographic field independently of the title.
            "A General Heuristic for Vehicle Routing Problems", // Use the publication title for human-readable provenance.
            "Computers & Operations Research 34(8), 2403-2435", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/j.cor.2005.09.012"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
