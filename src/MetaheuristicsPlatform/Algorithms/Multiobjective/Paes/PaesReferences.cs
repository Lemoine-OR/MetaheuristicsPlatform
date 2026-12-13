using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Paes; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Paes.</summary>
public static class PaesReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Approximating the Nondominated Front Using the Pareto Archived Evolution Strategy</i> (2000).</summary>
    public static ScientificReference KnowlesCorne2000 { get; } = // Expose the shared bibliographic record under a stable member name.
        new("Knowles & Corne", 2000, // Construct a complete citation once for reuse by descriptors.
            "Approximating the Nondominated Front Using the Pareto Archived Evolution Strategy", // Use the publication title for human-readable provenance.
            "Evolutionary Computation 8(2), 149-172", // Carry the recorded venue or edition details for citation rendering.
            "10.1162/106365600568167"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
