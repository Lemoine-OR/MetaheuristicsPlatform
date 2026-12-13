using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Memetic; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Scientific references for the v0.43 memetic-algorithm foundation.</summary>
public static class MemeticAlgorithmReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>On Evolution, Search, Optimization, Genetic Algorithms and Martial Arts: Towards Memetic Algorithms</i> (1989).</summary>
    public static ScientificReference Moscato1989 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Pablo Moscato", // Preserve the author attribution and order used by this catalog record.
        1989, // Store the year as a bibliographic field independently of the title.
        "On Evolution, Search, Optimization, Genetic Algorithms and Martial Arts: Towards Memetic Algorithms", // Use the publication title for human-readable provenance.
        "Caltech Concurrent Computation Program, Report 826"); // Carry the recorded venue or edition details for citation rendering.

    /// <summary>Gets the catalog reference for <i>A Tutorial for Competent Memetic Algorithms: Model, Taxonomy, and Design Issues</i> (2005).</summary>
    public static ScientificReference KrasnogorSmith2005 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Natalio Krasnogor; James Smith", // Preserve the author attribution and order used by this catalog record.
        2005, // Store the year as a bibliographic field independently of the title.
        "A Tutorial for Competent Memetic Algorithms: Model, Taxonomy, and Design Issues", // Use the publication title for human-readable provenance.
        "IEEE Transactions on Evolutionary Computation 9(5), 474-488", // Carry the recorded venue or edition details for citation rendering.
        "10.1109/TEVC.2005.850260"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
