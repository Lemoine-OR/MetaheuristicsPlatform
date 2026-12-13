using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Matheuristics.KernelPump; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Kernel Pump Matheuristic.</summary>
public static class KernelPumpMatheuristicOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Kernel pump</i> (2026).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Assunção, Urrutia & Santos", // Preserve the author attribution and order used by this catalog record.
            2026, // Store the year as a bibliographic field independently of the title.
            "Kernel pump", // Use the publication title for human-readable provenance.
            "Mathematical Programming Computation (online first, 2026)", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/s12532-026-00333-2"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
