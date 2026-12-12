using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Moead; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Moead.</summary>
public static class MoeadReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>MOEA/D: A Multiobjective Evolutionary Algorithm Based on Decomposition</i> (2007).</summary>
    public static ScientificReference ZhangLi2007 { get; } = // Expose the shared bibliographic record under a stable member name.
        new("Zhang & Li", 2007, // Construct a complete citation once for reuse by descriptors.
            "MOEA/D: A Multiobjective Evolutionary Algorithm Based on Decomposition", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 11(6), 712-731", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/TEVC.2007.892759"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
