using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.FlowerPollination; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Flower Pollination.</summary>
public static class FlowerPollinationReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Flower Pollination Algorithm for Global Optimization</i> (2012).</summary>
    public static ScientificReference Yang2012 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Yang", // Preserve the author attribution and order used by this catalog record.
            2012, // Store the year as a bibliographic field independently of the title.
            "Flower Pollination Algorithm for Global Optimization", // Use the publication title for human-readable provenance.
            "Unconventional Computation and Natural Computation, LNCS 7445, 240-249", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/978-3-642-32894-7_27"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
