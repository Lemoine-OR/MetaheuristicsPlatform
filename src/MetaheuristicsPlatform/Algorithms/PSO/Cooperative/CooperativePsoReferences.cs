using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.PSO.Cooperative; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Cooperative Pso.</summary>
public static class CooperativePsoReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>A Cooperative Approach to Particle Swarm Optimization</i> (2004).</summary>
    public static ScientificReference VanDenBerghEngelbrecht2004 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "van den Bergh & Engelbrecht", // Preserve the author attribution and order used by this catalog record.
            2004, // Store the year as a bibliographic field independently of the title.
            "A Cooperative Approach to Particle Swarm Optimization", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 8(3), 225-239", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/TEVC.2004.826069"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
