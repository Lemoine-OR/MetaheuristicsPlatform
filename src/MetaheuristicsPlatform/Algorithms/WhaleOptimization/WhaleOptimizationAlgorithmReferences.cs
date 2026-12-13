using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.WhaleOptimization; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Whale Optimization Algorithm.</summary>
public static class WhaleOptimizationAlgorithmReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>The Whale Optimization Algorithm</i> (2016).</summary>
    public static ScientificReference MirjaliliLewis2016 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Mirjalili & Lewis", // Preserve the author attribution and order used by this catalog record.
            2016, // Store the year as a bibliographic field independently of the title.
            "The Whale Optimization Algorithm", // Use the publication title for human-readable provenance.
            "Advances in Engineering Software 95, 51-67", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/j.advengsoft.2016.01.008"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
