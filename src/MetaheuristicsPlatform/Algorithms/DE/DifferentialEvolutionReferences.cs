using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.DE; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Differential Evolution.</summary>
public static class DifferentialEvolutionReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Differential Evolution — A Simple and Efficient Heuristic for Global Optimization over Continuous Spaces</i> (1997).</summary>
    public static ScientificReference StornPrice1997 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            Authors: "Rainer Storn; Kenneth Price", // Preserve the author attribution and order used by this catalog record.
            Year: 1997, // Store the year as a bibliographic field independently of the title.
            Title: // Use the publication title for human-readable provenance.
                "Differential Evolution — A Simple and Efficient Heuristic " + // Use the publication title for human-readable provenance.
                "for Global Optimization over Continuous Spaces", // Use the publication title for human-readable provenance.
            Venue: // Carry the recorded venue or edition details for citation rendering.
                "Journal of Global Optimization, 11(4), 341–359", // Carry the recorded venue or edition details for citation rendering.
            Doi: // Carry the DOI field used to identify the publication when supplied.
                "10.1023/A:1008202821328"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
