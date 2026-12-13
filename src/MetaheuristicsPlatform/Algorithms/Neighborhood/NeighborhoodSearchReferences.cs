using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Neighborhood; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Scientific references for Local Search, restart methods and iterated local search.</summary>
public static class NeighborhoodSearchReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Talbi's unified metaheuristics design and implementation reference.</summary>
    public static ScientificReference Talbi2009 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "El-Ghazali Talbi", // Preserve the author attribution and order used by this catalog record.
        2009, // Store the year as a bibliographic field independently of the title.
        "Metaheuristics: From Design to Implementation", // Use the publication title for human-readable provenance.
        "Wiley", // Carry the recorded venue or edition details for citation rendering.
        "10.1002/9780470496916"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Canonical Handbook of Metaheuristics chapter on multi-start methods.</summary>
    public static ScientificReference Marti2003 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Rafael Martí", // Preserve the author attribution and order used by this catalog record.
        2003, // Store the year as a bibliographic field independently of the title.
        "Multi-Start Methods", // Use the publication title for human-readable provenance.
        "Handbook of Metaheuristics, pp. 355-368", // Carry the recorded venue or edition details for citation rendering.
        "10.1007/0-306-48056-5_12"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Canonical Handbook of Metaheuristics chapter defining Iterated Local Search.</summary>
    public static ScientificReference LourencoMartinStutzle2003 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Helena R. Lourenço; Olivier C. Martin; Thomas Stützle", // Preserve the author attribution and order used by this catalog record.
        2003, // Store the year as a bibliographic field independently of the title.
        "Iterated Local Search", // Use the publication title for human-readable provenance.
        "Handbook of Metaheuristics, pp. 320-353", // Carry the recorded venue or edition details for citation rendering.
        "10.1007/0-306-48056-5_11"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
