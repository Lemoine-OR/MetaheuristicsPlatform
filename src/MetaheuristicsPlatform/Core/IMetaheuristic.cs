using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Core; // Keep the following types in the MetaheuristicsPlatform.Core namespace.

/// <summary>
/// Common metadata contract for every metaheuristic.
/// </summary>
/// <typeparam name="TSolution">Solution representation.</typeparam>
public interface IMetaheuristic<TSolution> // Define the contract that implementations of IMetaheuristic must supply.
{ // Keep the implementation and owned state for IMetaheuristic within this type.
    /// <summary>Gets metadata and scientific classification for this algorithm implementation.</summary>
    MetaheuristicDescriptor Descriptor { get; } // Gets metadata and scientific classification for this algorithm implementation.
} // End the scope of the members that make up IMetaheuristic.

/// <summary>
/// Strongly typed execution contract for a metaheuristic.
/// </summary>
/// <typeparam name="TSolution">Solution representation.</typeparam>
/// <typeparam name="TParameters">Algorithm-specific parameter type.</typeparam>
public interface IMetaheuristic<TSolution, TParameters> : IMetaheuristic<TSolution> // Provide the IMetaheuristic<TSolution> contract through IMetaheuristic.
    where TParameters : IMetaheuristicParameters // Require TParameters to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for IMetaheuristic within this type.
    /// <summary>Creates the recommended default algorithm-specific parameters.</summary>
    TParameters CreateDefaultParameters(); // Creates the recommended default algorithm-specific parameters.

    /// <summary>Runs the metaheuristic using the common platform lifecycle.</summary>
    OptimizationResult<TSolution> Optimize( // Runs the metaheuristic using the common platform lifecycle.
        IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
        TParameters parameters, // Use the method-specific settings supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        IOptimizationCallback<TSolution>? callback = null, // Use the progress observer supplied by the caller.
        CancellationToken cancellationToken = default); // Receive the cancellation signal owned by the caller.
} // End the scope of the members that make up IMetaheuristic.