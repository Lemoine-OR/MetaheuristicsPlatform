using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.PSO.Standard2007; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Standard Pso2007.</summary>
public static class StandardPso2007References // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Defining a Standard for Particle Swarm Optimization</i> (2007).</summary>
    public static ScientificReference BrattonKennedy2007 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Bratton & Kennedy", // Preserve the author attribution and order used by this catalog record.
            2007, // Store the year as a bibliographic field independently of the title.
            "Defining a Standard for Particle Swarm Optimization", // Use the publication title for human-readable provenance.
            "Proceedings of the 2007 IEEE Swarm Intelligence Symposium, 120-127", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/SIS.2007.368035"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
