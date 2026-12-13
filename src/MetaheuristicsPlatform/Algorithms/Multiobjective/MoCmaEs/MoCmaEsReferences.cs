using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.MoCmaEs; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Mo Cma Es.</summary>
public static class MoCmaEsReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Covariance Matrix Adaptation for Multi-objective Optimization</i> (2007).</summary>
    public static ScientificReference IgelHansenRoth2007 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Igel, Hansen & Roth", // Preserve the author attribution and order used by this catalog record.
            2007, // Store the year as a bibliographic field independently of the title.
            "Covariance Matrix Adaptation for Multi-objective Optimization", // Use the publication title for human-readable provenance.
            "Evolutionary Computation 15(1), 1-28", // Carry the recorded venue or edition details for citation rendering.
            "10.1162/evco.2007.15.1.1"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
