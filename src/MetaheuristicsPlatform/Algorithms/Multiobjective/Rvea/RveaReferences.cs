using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Rvea; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Rvea.</summary>
public static class RveaReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>A Reference Vector Guided Evolutionary Algorithm for Many-Objective Optimization</i> (2016).</summary>
    public static ScientificReference ChengJinOlhoferSendhoff2016 { get; } = // Expose the shared bibliographic record under a stable member name.
        new("Cheng, Jin, Olhofer & Sendhoff", 2016, // Construct a complete citation once for reuse by descriptors.
            "A Reference Vector Guided Evolutionary Algorithm for Many-Objective Optimization", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 20(5), 773-791", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/TEVC.2016.2519378"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
