using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Knea; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Knea.</summary>
public static class KneaReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>A Knee Point Driven Evolutionary Algorithm for Many-Objective Optimization</i> (2015).</summary>
    public static ScientificReference ZhangTianJin2015 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Zhang, Tian & Jin", // Preserve the author attribution and order used by this catalog record.
            2015, // Store the year as a bibliographic field independently of the title.
            "A Knee Point Driven Evolutionary Algorithm for Many-Objective Optimization", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 19(6), 761-776", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/TEVC.2014.2378512"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
