using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.VectorNichePso; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Vector Niche Pso.</summary>
public static class VectorNichePsoOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Using vector operations to identify niches for particle swarm optimization</i> (2004).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Schoeman & Engelbrecht", // Preserve the author attribution and order used by this catalog record.
            2004, // Store the year as a bibliographic field independently of the title.
            "Using vector operations to identify niches for particle swarm optimization", // Use the publication title for human-readable provenance.
            "IEEE Conference on Cybernetics and Intelligent Systems, 361-366", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/ICCIS.2004.1460441"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
