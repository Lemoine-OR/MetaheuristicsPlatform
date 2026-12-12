using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.MultiVerseOptimizer; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with the Multi-Verse Optimizer.</summary>
public static class MultiVerseOptimizerReferences // Expose the citation used by the algorithm descriptor.
{ // Retain citation metadata independently of optimizer state.
    /// <summary>Gets the catalog reference for <i>Multi-Verse Optimizer: a nature-inspired algorithm for global optimization</i> (2016).</summary>
    public static ScientificReference MirjaliliMirjaliliHatamlou2016 { get; } = new("Mirjalili, Mirjalili and Hatamlou",2016,"Multi-Verse Optimizer: a nature-inspired algorithm for global optimization","Neural Computing and Applications 27, 495-513","10.1007/s00521-015-1870-7"); // Keep the publication record available for catalog and result metadata.
} // The same reference can be reused across runs.
