using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Scientific references for the generic generational GA foundation.</summary>
public static class GeneticAlgorithmReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Genetic Algorithms</i> (2003).</summary>
    public static ScientificReference EibenSmith2003 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "A. E. Eiben; J. E. Smith", // Preserve the author attribution and order used by this catalog record.
        2003, // Store the year as a bibliographic field independently of the title.
        "Genetic Algorithms", // Use the publication title for human-readable provenance.
        "Introduction to Evolutionary Computing, Natural Computing Series, 37-69", // Carry the recorded venue or edition details for citation rendering.
        "10.1007/978-3-662-05094-1_3"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>A genetic algorithm tutorial</i> (1994).</summary>
    public static ScientificReference Whitley1994 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Darrell Whitley", // Preserve the author attribution and order used by this catalog record.
        1994, // Store the year as a bibliographic field independently of the title.
        "A genetic algorithm tutorial", // Use the publication title for human-readable provenance.
        "Statistics and Computing 4(2), 65-85", // Carry the recorded venue or edition details for citation rendering.
        "10.1007/BF00175354"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>A Comparison of Selection Schemes used in Evolutionary Algorithms</i> (1996).</summary>
    public static ScientificReference BlickleThiele1996 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Tobias Blickle; Lothar Thiele", // Preserve the author attribution and order used by this catalog record.
        1996, // Store the year as a bibliographic field independently of the title.
        "A Comparison of Selection Schemes used in Evolutionary Algorithms", // Use the publication title for human-readable provenance.
        "Evolutionary Computation 4(4), 361-394", // Carry the recorded venue or edition details for citation rendering.
        "10.1162/EVCO.1996.4.4.361"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
