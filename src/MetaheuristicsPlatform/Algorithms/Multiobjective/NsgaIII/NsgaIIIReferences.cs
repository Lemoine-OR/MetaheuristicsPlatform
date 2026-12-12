using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaIII; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Nsga III.</summary>
public static class NsgaIIIReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>An Evolutionary Many-Objective Optimization Algorithm Using Reference-Point-Based Nondominated Sorting Approach, Part I</i> (2014).</summary>
    public static ScientificReference DebJain2014 { get; } = // Expose the shared bibliographic record under a stable member name.
        new("Deb & Jain", 2014, // Construct a complete citation once for reuse by descriptors.
            "An Evolutionary Many-Objective Optimization Algorithm Using Reference-Point-Based Nondominated Sorting Approach, Part I", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 18(4), 577-601", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/TEVC.2013.2281535"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
