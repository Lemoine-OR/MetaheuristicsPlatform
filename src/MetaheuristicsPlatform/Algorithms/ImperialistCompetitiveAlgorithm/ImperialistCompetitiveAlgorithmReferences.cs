using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.ImperialistCompetitiveAlgorithm; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Imperialist Competitive Algorithm.</summary>
public static class ImperialistCompetitiveAlgorithmReferences // Expose the citation used by the algorithm descriptor.
{ // Retain citation metadata independently of optimizer state.
    /// <summary>Gets the catalog reference for <i>Imperialist competitive algorithm: An algorithm for optimization inspired by imperialistic competition</i> (2007).</summary>
    public static ScientificReference AtashpazGargariLucas2007 { get; } = new("Atashpaz-Gargari and Lucas",2007,"Imperialist competitive algorithm: An algorithm for optimization inspired by imperialistic competition","IEEE Congress on Evolutionary Computation, 4661-4667","10.1109/CEC.2007.4425083"); // Keep the publication record available for catalog and result metadata.
} // The same reference can be reused across runs.
