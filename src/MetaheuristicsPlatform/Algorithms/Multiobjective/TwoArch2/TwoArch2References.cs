using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.TwoArch2; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Two Arch2.</summary>
public static class TwoArch2References // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Two_Arch2: An Improved Two-Archive Algorithm for Many-Objective Optimization</i> (2015).</summary>
    public static ScientificReference WangJiaoYao2015 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Wang, Jiao & Yao", // Preserve the author attribution and order used by this catalog record.
            2015, // Store the year as a bibliographic field independently of the title.
            "Two_Arch2: An Improved Two-Archive Algorithm for Many-Objective Optimization", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 19(4), 524-541", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/TEVC.2014.2350987"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
