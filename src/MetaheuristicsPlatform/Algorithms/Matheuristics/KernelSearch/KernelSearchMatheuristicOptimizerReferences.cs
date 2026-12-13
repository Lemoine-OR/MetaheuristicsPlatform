using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.KernelSearch; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Kernel Search Matheuristic.</summary>
public static class KernelSearchMatheuristicOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Kernel search: A general heuristic for the multi-dimensional knapsack problem</i> (2010).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Angelelli, Mansini & Speranza", // Preserve the author attribution and order used by this catalog record.
            2010, // Store the year as a bibliographic field independently of the title.
            "Kernel search: A general heuristic for the multi-dimensional knapsack problem", // Use the publication title for human-readable provenance.
            "Computers & Operations Research 37(11), 2017-2026", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/j.cor.2010.02.002"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
