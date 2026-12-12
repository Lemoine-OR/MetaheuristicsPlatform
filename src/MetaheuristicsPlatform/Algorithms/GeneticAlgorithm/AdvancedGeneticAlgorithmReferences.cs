using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Keep the citations next to the algorithm or component that uses them.

/// <summary>
/// Scientific references for the advanced GA operator catalog.
/// Null DOI values are intentional where no DOI was verified for the original publication.
/// </summary>
public static class AdvancedGeneticAlgorithmReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>A Comparative Analysis of Selection Schemes Used in Genetic Algorithms</i> (1991).</summary>
    public static ScientificReference GoldbergDeb1991 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "David E. Goldberg; Kalyanmoy Deb", // Preserve the author attribution and order used by this catalog record.
        1991, // Store the year as a bibliographic field independently of the title.
        "A Comparative Analysis of Selection Schemes Used in Genetic Algorithms", // Use the publication title for human-readable provenance.
        "Foundations of Genetic Algorithms 1, 69-93", // Carry the recorded venue or edition details for citation rendering.
        "10.1016/B978-0-08-050684-5.50008-2"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Uniform Crossover in Genetic Algorithms</i> (1989).</summary>
    public static ScientificReference Syswerda1989 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Gilbert Syswerda", // Preserve the author attribution and order used by this catalog record.
        1989, // Store the year as a bibliographic field independently of the title.
        "Uniform Crossover in Genetic Algorithms", // Use the publication title for human-readable provenance.
        "Proceedings of the Third International Conference on Genetic Algorithms, 2-9", // Carry the recorded venue or edition details for citation rendering.
        "10.5555/645512.657265"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>A Study of Reproduction in Generational and Steady-State Genetic Algorithms</i> (1991).</summary>
    public static ScientificReference Syswerda1991 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Gilbert Syswerda", // Preserve the author attribution and order used by this catalog record.
        1991, // Store the year as a bibliographic field independently of the title.
        "A Study of Reproduction in Generational and Steady-State Genetic Algorithms", // Use the publication title for human-readable provenance.
        "Foundations of Genetic Algorithms 1, 94-101", // Carry the recorded venue or edition details for citation rendering.
        "10.1016/B978-0-08-050684-5.50009-4"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Alleles, Loci, and the Traveling Salesman Problem</i> (1985).</summary>
    public static ScientificReference GoldbergLingle1985 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "David E. Goldberg; Robert Lingle", // Preserve the author attribution and order used by this catalog record.
        1985, // Store the year as a bibliographic field independently of the title.
        "Alleles, Loci, and the Traveling Salesman Problem", // Use the publication title for human-readable provenance.
        "Proceedings of the First International Conference on Genetic Algorithms and Their Applications, 154-159", // Carry the recorded venue or edition details for citation rendering.
        "10.5555/645511.657095"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Applying Adaptive Algorithms to Epistatic Domains</i> (1985).</summary>
    public static ScientificReference Davis1985 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Lawrence Davis", // Preserve the author attribution and order used by this catalog record.
        1985, // Store the year as a bibliographic field independently of the title.
        "Applying Adaptive Algorithms to Epistatic Domains", // Use the publication title for human-readable provenance.
        "Proceedings of the Ninth International Joint Conference on Artificial Intelligence, 162-164", // Carry the recorded venue or edition details for citation rendering.
        "10.5555/1625135.1625164"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Simulated Binary Crossover for Continuous Search Space</i> (1995).</summary>
    public static ScientificReference DebAgrawal1995 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Kalyanmoy Deb; Ram Bhushan Agrawal", // Preserve the author attribution and order used by this catalog record.
        1995, // Store the year as a bibliographic field independently of the title.
        "Simulated Binary Crossover for Continuous Search Space", // Use the publication title for human-readable provenance.
        "Complex Systems 9(2), 115-148"); // Carry the recorded venue or edition details for citation rendering.

    /// <summary>Gets the catalog reference for <i>A fast and elitist multiobjective genetic algorithm: NSGA-II</i> (2002).</summary>
    public static ScientificReference DebPratapAgarwalMeyarivan2002 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Kalyanmoy Deb; Amrit Pratap; Sameer Agarwal; T. Meyarivan", // Preserve the author attribution and order used by this catalog record.
        2002, // Store the year as a bibliographic field independently of the title.
        "A fast and elitist multiobjective genetic algorithm: NSGA-II", // Use the publication title for human-readable provenance.
        "IEEE Transactions on Evolutionary Computation 6(2), 182-197", // Carry the recorded venue or edition details for citation rendering.
        "10.1109/4235.996017"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Analysing mutation schemes for real-parameter genetic algorithms</i> (2014).</summary>
    public static ScientificReference DebDeb2014 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Kalyanmoy Deb; Debayan Deb", // Preserve the author attribution and order used by this catalog record.
        2014, // Store the year as a bibliographic field independently of the title.
        "Analysing mutation schemes for real-parameter genetic algorithms", // Use the publication title for human-readable provenance.
        "International Journal of Artificial Intelligence and Soft Computing 4(1), 1-28", // Carry the recorded venue or edition details for citation rendering.
        "10.1504/IJAISC.2014.059280"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
