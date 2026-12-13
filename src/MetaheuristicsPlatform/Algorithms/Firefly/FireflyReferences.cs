using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Firefly; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Scientific references for the Firefly Algorithm.</summary>
public static class FireflyReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Firefly Algorithms for Multimodal Optimization</i> (2009).</summary>
    public static ScientificReference Yang2009 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Yang", // Preserve the author attribution and order used by this catalog record.
            2009, // Store the year as a bibliographic field independently of the title.
            "Firefly Algorithms for Multimodal Optimization", // Use the publication title for human-readable provenance.
            "Stochastic Algorithms: Foundations and Applications, LNCS 5792, 169-178", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/978-3-642-04944-6_14"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Firefly Algorithm, Stochastic Test Functions and Design Optimisation</i> (2010).</summary>
    public static ScientificReference Yang2010 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Yang", // Preserve the author attribution and order used by this catalog record.
            2010, // Store the year as a bibliographic field independently of the title.
            "Firefly Algorithm, Stochastic Test Functions and Design Optimisation", // Use the publication title for human-readable provenance.
            "International Journal of Bio-Inspired Computation 2(2), 78-84", // Carry the recorded venue or edition details for citation rendering.
            "10.1504/IJBIC.2010.032124"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
