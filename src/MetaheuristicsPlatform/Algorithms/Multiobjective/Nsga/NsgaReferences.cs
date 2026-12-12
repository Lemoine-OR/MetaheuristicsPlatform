using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Nsga; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Nsga.</summary>
public static class NsgaReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Multiobjective Optimization Using Nondominated Sorting in Genetic Algorithms</i> (1994).</summary>
    public static ScientificReference SrinivasDeb1994 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Srinivas & Deb", // Preserve the author attribution and order used by this catalog record.
            1994, // Store the year as a bibliographic field independently of the title.
            "Multiobjective Optimization Using Nondominated Sorting in Genetic Algorithms", // Use the publication title for human-readable provenance.
            "Evolutionary Computation 2(3), 221-248", // Carry the recorded venue or edition details for citation rendering.
            "10.1162/evco.1994.2.3.221"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
