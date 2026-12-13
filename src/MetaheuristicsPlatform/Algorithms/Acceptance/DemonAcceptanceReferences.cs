using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Acceptance; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Scientific references for Demon-based acceptance methods.</summary>
public static class DemonAcceptanceReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Microcanonical Monte Carlo Simulation</i> (1983).</summary>
    public static ScientificReference Creutz1983 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Michael Creutz", // Preserve the author attribution and order used by this catalog record.
        1983, // Store the year as a bibliographic field independently of the title.
        "Microcanonical Monte Carlo Simulation", // Use the publication title for human-readable provenance.
        "Physical Review Letters 50(19), 1411-1414", // Carry the recorded venue or edition details for citation rendering.
        "10.1103/PhysRevLett.50.1411"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Single-Solution Based Metaheuristics</i> (2009).</summary>
    public static ScientificReference Talbi2009 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "El-Ghazali Talbi", // Preserve the author attribution and order used by this catalog record.
        2009, // Store the year as a bibliographic field independently of the title.
        "Single-Solution Based Metaheuristics", // Use the publication title for human-readable provenance.
        "Metaheuristics: From Design to Implementation, Chapter 2", // Carry the recorded venue or edition details for citation rendering.
        "10.1002/9780470496916.ch2"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Demon algorithms and their application to optimization problems</i> (1998).</summary>
    public static ScientificReference WoodDowns1998 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Ian A. Wood; Tom Downs", // Preserve the author attribution and order used by this catalog record.
        1998, // Store the year as a bibliographic field independently of the title.
        "Demon algorithms and their application to optimization problems", // Use the publication title for human-readable provenance.
        "IEEE World Congress on Computational Intelligence / IJCNN, 1661-1666"); // Carry the recorded venue or edition details for citation rendering.

    /// <summary>Gets the catalog reference for <i>The demon algorithm</i> (1992).</summary>
    public static ScientificReference ZimmermannSalamon1992 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Theo Zimmermann; Peter Salamon", // Preserve the author attribution and order used by this catalog record.
        1992, // Store the year as a bibliographic field independently of the title.
        "The demon algorithm", // Use the publication title for human-readable provenance.
        "International Journal of Computer Mathematics 42(1-2), 21-31", // Carry the recorded venue or edition details for citation rendering.
        "10.1080/00207169208804047"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
