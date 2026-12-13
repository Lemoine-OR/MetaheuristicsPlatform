using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.AdaptiveNichingPso; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Adaptive Niching Pso.</summary>
public static class AdaptiveNichingPsoOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Adaptively choosing niching parameters in a PSO</i> (2006).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Bird & Li", // Preserve the author attribution and order used by this catalog record.
            2006, // Store the year as a bibliographic field independently of the title.
            "Adaptively choosing niching parameters in a PSO", // Use the publication title for human-readable provenance.
            "GECCO 2006, 3-10", // Carry the recorded venue or edition details for citation rendering.
            "10.1145/1143997.1143999"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
