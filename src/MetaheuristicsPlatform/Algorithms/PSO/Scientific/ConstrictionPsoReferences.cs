using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.PSO.Scientific; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Constriction Pso.</summary>
public static class ConstrictionPsoReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>The particle swarm - explosion, stability, and convergence in a multidimensional complex space</i> (2002).</summary>
    public static ScientificReference ClercKennedy2002 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Clerc & Kennedy", // Preserve the author attribution and order used by this catalog record.
            2002, // Store the year as a bibliographic field independently of the title.
            "The particle swarm - explosion, stability, and convergence in a multidimensional complex space", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 6(1), 58-73", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/4235.985692"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
