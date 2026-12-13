using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.MoeadDe; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Moead De.</summary>
public static class MoeadDeReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Multiobjective Optimization Problems With Complicated Pareto Sets, MOEA/D and NSGA-II</i> (2009).</summary>
    public static ScientificReference LiZhang2009 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Li & Zhang", // Preserve the author attribution and order used by this catalog record.
            2009, // Store the year as a bibliographic field independently of the title.
            "Multiobjective Optimization Problems With Complicated Pareto Sets, MOEA/D and NSGA-II", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 13(2), 284-302", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/TEVC.2008.925798"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
