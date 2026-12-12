using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Constraints.DominanceTournamentGa; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Dominance Tournament Ga.</summary>
public static class DominanceTournamentGaOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Constraint-handling in genetic algorithms through the use of dominance-based tournament selection</i> (2002).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Coello Coello & Mezura-Montes", // Preserve the author attribution and order used by this catalog record.
            2002, // Store the year as a bibliographic field independently of the title.
            "Constraint-handling in genetic algorithms through the use of dominance-based tournament selection", // Use the publication title for human-readable provenance.
            "Advanced Engineering Informatics 16(3), 193-203", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/S1474-0346(02)00011-3"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
