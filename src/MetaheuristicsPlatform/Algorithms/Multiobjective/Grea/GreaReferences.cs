using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Grea; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Grea.</summary>
public static class GreaReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>A Grid-Based Evolutionary Algorithm for Many-Objective Optimization</i> (2013).</summary>
    public static ScientificReference YangLiLiuZheng2013 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Yang, Li, Liu & Zheng", // Preserve the author attribution and order used by this catalog record.
            2013, // Store the year as a bibliographic field independently of the title.
            "A Grid-Based Evolutionary Algorithm for Many-Objective Optimization", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 17(5), 721-736", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/TEVC.2012.2227145"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
