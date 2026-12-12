using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaII; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Nsga II.</summary>
public static class NsgaIIReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>A Fast and Elitist Multiobjective Genetic Algorithm: NSGA-II</i> (2002).</summary>
    public static ScientificReference DebPratapAgarwalMeyarivan2002 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Deb, Pratap, Agarwal & Meyarivan", // Preserve the author attribution and order used by this catalog record.
            2002, // Store the year as a bibliographic field independently of the title.
            "A Fast and Elitist Multiobjective Genetic Algorithm: NSGA-II", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 6(2), 182-197", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/4235.996017"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
