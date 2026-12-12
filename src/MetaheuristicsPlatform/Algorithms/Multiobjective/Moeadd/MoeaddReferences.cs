using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Moeadd; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Moeadd.</summary>
public static class MoeaddReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>An Evolutionary Many-Objective Optimization Algorithm Based on Dominance and Decomposition</i> (2015).</summary>
    public static ScientificReference LiDebZhangKwong2015 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Li, Deb, Zhang & Kwong", // Preserve the author attribution and order used by this catalog record.
            2015, // Store the year as a bibliographic field independently of the title.
            "An Evolutionary Many-Objective Optimization Algorithm Based on Dominance and Decomposition", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 19(5), 694-716", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/TEVC.2014.2373386"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
