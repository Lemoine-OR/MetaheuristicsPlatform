using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.CrossEntropy; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Scientific references for the Cross-Entropy Method.</summary>
public static class CrossEntropyReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>The Cross-Entropy Method for Combinatorial and Continuous Optimization</i> (1999).</summary>
    public static ScientificReference Rubinstein1999 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Rubinstein", // Preserve the author attribution and order used by this catalog record.
            1999, // Store the year as a bibliographic field independently of the title.
            "The Cross-Entropy Method for Combinatorial and Continuous Optimization", // Use the publication title for human-readable provenance.
            "Methodology and Computing in Applied Probability 1(2), 127-190", // Carry the recorded venue or edition details for citation rendering.
            "10.1023/A:1010091220143"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>A Tutorial on the Cross-Entropy Method</i> (2005).</summary>
    public static ScientificReference DeBoerKroeseMannorRubinstein2005 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "de Boer, Kroese, Mannor & Rubinstein", // Preserve the author attribution and order used by this catalog record.
            2005, // Store the year as a bibliographic field independently of the title.
            "A Tutorial on the Cross-Entropy Method", // Use the publication title for human-readable provenance.
            "Annals of Operations Research 134(1), 19-67", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/s10479-005-5724-z"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>The Cross-Entropy Method for Continuous Multi-Extremal Optimization</i> (2006).</summary>
    public static ScientificReference KroesePorotskyRubinstein2006 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Kroese, Porotsky & Rubinstein", // Preserve the author attribution and order used by this catalog record.
            2006, // Store the year as a bibliographic field independently of the title.
            "The Cross-Entropy Method for Continuous Multi-Extremal Optimization", // Use the publication title for human-readable provenance.
            "Methodology and Computing in Applied Probability 8(3), 383-407", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/s11009-006-9753-0"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
