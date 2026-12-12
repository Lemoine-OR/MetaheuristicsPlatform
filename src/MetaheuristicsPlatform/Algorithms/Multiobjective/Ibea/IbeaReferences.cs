using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Ibea; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Ibea.</summary>
public static class IbeaReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Indicator-Based Selection in Multiobjective Search</i> (2004).</summary>
    public static ScientificReference ZitzlerKunzli2004 { get; } = // Expose the shared bibliographic record under a stable member name.
        new("Zitzler & Kunzli", 2004, // Construct a complete citation once for reuse by descriptors.
            "Indicator-Based Selection in Multiobjective Search", // Use the publication title for human-readable provenance.
            "PPSN VIII, LNCS 3242, 832-842", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/978-3-540-30217-9_84"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
