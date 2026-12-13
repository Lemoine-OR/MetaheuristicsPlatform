using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.CuckooSearch; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Cuckoo Search.</summary>
public static class CuckooSearchReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Cuckoo Search via Levy Flights</i> (2009).</summary>
    public static ScientificReference YangDeb2009 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Yang & Deb", // Preserve the author attribution and order used by this catalog record.
            2009, // Store the year as a bibliographic field independently of the title.
            "Cuckoo Search via Levy Flights", // Use the publication title for human-readable provenance.
            "2009 World Congress on Nature & Biologically Inspired Computing (NaBIC), 210-214", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/NABIC.2009.5393690"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
