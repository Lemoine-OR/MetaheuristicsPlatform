using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Constraints.HomaifarPenaltyGa; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Homaifar Penalty Ga.</summary>
public static class HomaifarPenaltyGaOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Constrained optimization via genetic algorithms</i> (1994).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Homaifar, Qi & Lai", // Preserve the author attribution and order used by this catalog record.
            1994, // Store the year as a bibliographic field independently of the title.
            "Constrained optimization via genetic algorithms", // Use the publication title for human-readable provenance.
            "SIMULATION 62(4), 242-253", // Carry the recorded venue or edition details for citation rendering.
            "10.1177/003754979406200405"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
