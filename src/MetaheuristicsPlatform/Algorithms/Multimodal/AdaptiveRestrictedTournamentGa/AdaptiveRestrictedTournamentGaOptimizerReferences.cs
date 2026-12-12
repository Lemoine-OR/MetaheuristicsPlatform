using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.AdaptiveRestrictedTournamentGa; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Adaptive Restricted Tournament Ga.</summary>
public static class AdaptiveRestrictedTournamentGaOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Adaptive Restricted Tournament Selection for the identification of multiple sub-optima in a multi-modal function</i> (2006).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Roy & Parmee", // Preserve the author attribution and order used by this catalog record.
            2006, // Store the year as a bibliographic field independently of the title.
            "Adaptive Restricted Tournament Selection for the identification of multiple sub-optima in a multi-modal function", // Use the publication title for human-readable provenance.
            "Evolutionary Computing, 236-256", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/BFb0032787"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
