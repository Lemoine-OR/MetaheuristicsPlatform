using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Vaea; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Vaea.</summary>
public static class VaeaReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>A Vector Angle-Based Evolutionary Algorithm for Unconstrained Many-Objective Optimization</i> (2017).</summary>
    public static ScientificReference XiangZhouLiChen2017 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Xiang, Zhou, Li & Chen", // Preserve the author attribution and order used by this catalog record.
            2017, // Store the year as a bibliographic field independently of the title.
            "A Vector Angle-Based Evolutionary Algorithm for Unconstrained Many-Objective Optimization", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 21(1), 131-152", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/TEVC.2016.2587808"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
