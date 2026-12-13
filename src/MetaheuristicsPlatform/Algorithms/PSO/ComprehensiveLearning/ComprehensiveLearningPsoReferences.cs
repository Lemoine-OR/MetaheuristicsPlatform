using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.PSO.ComprehensiveLearning; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Comprehensive Learning Pso.</summary>
public static class ComprehensiveLearningPsoReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Comprehensive learning particle swarm optimizer for global optimization of multimodal functions</i> (2006).</summary>
    public static ScientificReference LiangQinSuganthanBaskar2006 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Liang, Qin, Suganthan & Baskar", // Preserve the author attribution and order used by this catalog record.
            2006, // Store the year as a bibliographic field independently of the title.
            "Comprehensive learning particle swarm optimizer for global optimization of multimodal functions", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 10(3), 281-295", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/TEVC.2005.857610"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
