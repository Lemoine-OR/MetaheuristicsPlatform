using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.SpeciesBasedPso; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Species Based Pso.</summary>
public static class SpeciesBasedPsoOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Adaptively choosing neighbourhood bests using species in a particle swarm optimizer for multimodal function optimization</i> (2004).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Li", // Preserve the author attribution and order used by this catalog record.
            2004, // Store the year as a bibliographic field independently of the title.
            "Adaptively choosing neighbourhood bests using species in a particle swarm optimizer for multimodal function optimization", // Use the publication title for human-readable provenance.
            "GECCO 2004, LNCS 3102, 105-116", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/978-3-540-24854-5_10"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
