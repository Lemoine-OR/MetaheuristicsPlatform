using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.ArtificialBeeColony; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Canonical scientific references for Artificial Bee Colony.</summary>
public static class ArtificialBeeColonyReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>A Powerful and Efficient Algorithm for Numerical Function Optimization: Artificial Bee Colony (ABC) Algorithm</i> (2007).</summary>
    public static ScientificReference KarabogaBasturk2007 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Karaboga & Basturk", // Preserve the author attribution and order used by this catalog record.
            2007, // Store the year as a bibliographic field independently of the title.
            "A Powerful and Efficient Algorithm for Numerical Function Optimization: Artificial Bee Colony (ABC) Algorithm", // Use the publication title for human-readable provenance.
            "Journal of Global Optimization 39(3), 459-471", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/s10898-007-9149-x"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>On the Performance of Artificial Bee Colony (ABC) Algorithm</i> (2008).</summary>
    public static ScientificReference KarabogaBasturk2008 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Karaboga & Basturk", // Preserve the author attribution and order used by this catalog record.
            2008, // Store the year as a bibliographic field independently of the title.
            "On the Performance of Artificial Bee Colony (ABC) Algorithm", // Use the publication title for human-readable provenance.
            "Applied Soft Computing 8(1), 687-697", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/j.asoc.2007.05.007"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
