using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.LocallyInformedPso; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Locally Informed Pso.</summary>
public static class LocallyInformedPsoOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>A Distance-Based Locally Informed Particle Swarm Model for Multimodal Optimization</i> (2013).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Qu, Suganthan & Das", // Preserve the author attribution and order used by this catalog record.
            2013, // Store the year as a bibliographic field independently of the title.
            "A Distance-Based Locally Informed Particle Swarm Model for Multimodal Optimization", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 17(3), 387-402", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/TEVC.2012.2203138"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
