using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.PSO.Scientific; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Fully Informed Pso.</summary>
public static class FullyInformedPsoReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>The Fully Informed Particle Swarm: Simpler, Maybe Better</i> (2004).</summary>
    public static ScientificReference MendesKennedyNeves2004 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Mendes, Kennedy & Neves", // Preserve the author attribution and order used by this catalog record.
            2004, // Store the year as a bibliographic field independently of the title.
            "The Fully Informed Particle Swarm: Simpler, Maybe Better", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 8(3), 204-210", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/TEVC.2004.826074"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
