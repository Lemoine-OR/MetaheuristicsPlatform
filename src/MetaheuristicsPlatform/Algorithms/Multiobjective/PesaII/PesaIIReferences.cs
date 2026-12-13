using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.PesaII; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Pesa II.</summary>
public static class PesaIIReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>PESA-II: Region-Based Selection in Evolutionary Multiobjective Optimization</i> (2001).</summary>
    public static ScientificReference CorneJerramKnowlesOates2001 { get; } = // Expose the shared bibliographic record under a stable member name.
        new("Corne, Jerram, Knowles & Oates", 2001, // Construct a complete citation once for reuse by descriptors.
            "PESA-II: Region-Based Selection in Evolutionary Multiobjective Optimization", // Use the publication title for human-readable provenance.
            "GECCO 2001, 283-290", // Carry the recorded venue or edition details for citation rendering.
            "10.5555/2955239.2955289"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
