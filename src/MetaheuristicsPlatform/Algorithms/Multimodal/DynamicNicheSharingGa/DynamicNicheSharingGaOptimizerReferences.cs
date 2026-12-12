using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.DynamicNicheSharingGa; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Dynamic Niche Sharing Ga.</summary>
public static class DynamicNicheSharingGaOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Genetic algorithms with dynamic niche sharing for multimodal function optimization</i> (1996).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Miller & Shaw", // Preserve the author attribution and order used by this catalog record.
            1996, // Store the year as a bibliographic field independently of the title.
            "Genetic algorithms with dynamic niche sharing for multimodal function optimization", // Use the publication title for human-readable provenance.
            "Proceedings of the IEEE International Conference on Evolutionary Computation, 786-791", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/ICEC.1996.542701"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
