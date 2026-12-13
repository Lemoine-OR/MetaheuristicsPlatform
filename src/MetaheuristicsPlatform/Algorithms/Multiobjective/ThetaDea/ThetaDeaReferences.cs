using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.ThetaDea; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Theta Dea.</summary>
public static class ThetaDeaReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>A New Dominance Relation-Based Evolutionary Algorithm for Many-Objective Optimization</i> (2016).</summary>
    public static ScientificReference YuanXuWangYao2016 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Yuan, Xu, Wang & Yao", // Preserve the author attribution and order used by this catalog record.
            2016, // Store the year as a bibliographic field independently of the title.
            "A New Dominance Relation-Based Evolutionary Algorithm for Many-Objective Optimization", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 20(1), 16-37", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/TEVC.2015.2420112"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
