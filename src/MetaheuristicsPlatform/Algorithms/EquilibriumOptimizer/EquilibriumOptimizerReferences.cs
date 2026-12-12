using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.EquilibriumOptimizer; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with the Equilibrium Optimizer.</summary>
public static class EquilibriumOptimizerReferences // Expose the citation used by the algorithm descriptor.
{ // Retain citation metadata independently of optimizer state.
    /// <summary>Gets the catalog reference for <i>Equilibrium optimizer: A novel optimization algorithm</i> (2020).</summary>
    public static ScientificReference FaramarziHeidarinejadStephensMirjalili2020 { get; } = new("Faramarzi, Heidarinejad, Stephens and Mirjalili",2020,"Equilibrium optimizer: A novel optimization algorithm","Knowledge-Based Systems 191, 105190","10.1016/j.knosys.2019.105190"); // Keep the publication record available for catalog and result metadata.
} // The same reference can be reused across runs.
