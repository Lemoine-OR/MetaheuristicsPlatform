using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with De Adaptive.</summary>
public static class DeAdaptiveReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Self-Adapting Control Parameters in Differential Evolution: A Comparative Study on Numerical Benchmark Problems</i> (2006).</summary>
    public static ScientificReference BrestEtAl2006 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            Authors: // Preserve the author attribution and order used by this catalog record.
                "Janez Brest; Saso Greiner; Borko Boskovic; Marjan Mernik; Viljem Zumer", // Preserve the author attribution and order used by this catalog record.
            Year: 2006, // Store the year as a bibliographic field independently of the title.
            Title: // Use the publication title for human-readable provenance.
                "Self-Adapting Control Parameters in Differential Evolution: " + // Use the publication title for human-readable provenance.
                "A Comparative Study on Numerical Benchmark Problems", // Use the publication title for human-readable provenance.
            Venue: // Carry the recorded venue or edition details for citation rendering.
                "IEEE Transactions on Evolutionary Computation, 10(6), 646-657", // Carry the recorded venue or edition details for citation rendering.
            Doi: // Carry the DOI field used to identify the publication when supplied.
                "10.1109/TEVC.2006.872133"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>JADE: Adaptive Differential Evolution With Optional External Archive</i> (2009).</summary>
    public static ScientificReference ZhangSanderson2009 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            Authors: // Preserve the author attribution and order used by this catalog record.
                "Jingqiao Zhang; Arthur C. Sanderson", // Preserve the author attribution and order used by this catalog record.
            Year: 2009, // Store the year as a bibliographic field independently of the title.
            Title: // Use the publication title for human-readable provenance.
                "JADE: Adaptive Differential Evolution With Optional External Archive", // Use the publication title for human-readable provenance.
            Venue: // Carry the recorded venue or edition details for citation rendering.
                "IEEE Transactions on Evolutionary Computation, 13(5), 945-958", // Carry the recorded venue or edition details for citation rendering.
            Doi: // Carry the DOI field used to identify the publication when supplied.
                "10.1109/TEVC.2009.2014613"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Success-History Based Parameter Adaptation for Differential Evolution</i> (2013).</summary>
    public static ScientificReference TanabeFukunaga2013 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            Authors: // Preserve the author attribution and order used by this catalog record.
                "Ryoji Tanabe; Alex Fukunaga", // Preserve the author attribution and order used by this catalog record.
            Year: 2013, // Store the year as a bibliographic field independently of the title.
            Title: // Use the publication title for human-readable provenance.
                "Success-History Based Parameter Adaptation for Differential Evolution", // Use the publication title for human-readable provenance.
            Venue: // Carry the recorded venue or edition details for citation rendering.
                "2013 IEEE Congress on Evolutionary Computation, 71-78", // Carry the recorded venue or edition details for citation rendering.
            Doi: // Carry the DOI field used to identify the publication when supplied.
                "10.1109/CEC.2013.6557555"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Improving the Search Performance of SHADE Using Linear Population Size Reduction</i> (2014).</summary>
    public static ScientificReference TanabeFukunaga2014 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            Authors: // Preserve the author attribution and order used by this catalog record.
                "Ryoji Tanabe; Alex S. Fukunaga", // Preserve the author attribution and order used by this catalog record.
            Year: 2014, // Store the year as a bibliographic field independently of the title.
            Title: // Use the publication title for human-readable provenance.
                "Improving the Search Performance of SHADE Using Linear Population Size Reduction", // Use the publication title for human-readable provenance.
            Venue: // Carry the recorded venue or edition details for citation rendering.
                "2014 IEEE Congress on Evolutionary Computation, 1658-1665", // Carry the recorded venue or edition details for citation rendering.
            Doi: // Carry the DOI field used to identify the publication when supplied.
                "10.1109/CEC.2014.6900380"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
