using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.Neighborhood; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Neighborhood namespace.

/// <summary>Creates a starting solution for neighborhood-based metaheuristics.</summary>
public interface INeighborhoodSearchInitialSolutionGenerator<TSolution> // Define the contract that implementations of INeighborhoodSearchInitialSolutionGenerator must supply.
{ // Keep the implementation and owned state for INeighborhoodSearchInitialSolutionGenerator within this type.
    /// <summary>Creates one starting solution.</summary>
    TSolution Create(IOptimizationProblem<TSolution> problem, IRandomSource random); // Creates one starting solution.
} // End the scope of the members that make up INeighborhoodSearchInitialSolutionGenerator.

/// <summary>Delegate-backed initial solution generator.</summary>
public sealed class DelegateNeighborhoodSearchInitialSolutionGenerator<TSolution> : // Keep the state and operations for DelegateNeighborhoodSearchInitialSolutionGenerator together.
    INeighborhoodSearchInitialSolutionGenerator<TSolution> // Provide the INeighborhoodSearchInitialSolutionGenerator<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for DelegateNeighborhoodSearchInitialSolutionGenerator within this type.
    private readonly Func<IOptimizationProblem<TSolution>, IRandomSource, TSolution> _factory; // Keep the factory as state owned by this type.

    /// <summary>Creates a delegate-backed generator.</summary>
    public DelegateNeighborhoodSearchInitialSolutionGenerator( // Creates a delegate-backed generator.
        Func<IOptimizationProblem<TSolution>, IRandomSource, TSolution> factory) // Receive the factory through the Func<IOptimizationProblem<TSolution>, IRandomSource, TSolution> contract.
    { // Establish the initial state of DelegateNeighborhoodSearchInitialSolutionGenerator.
        _factory = factory ?? throw new ArgumentNullException(nameof(factory)); // Set the factory for later work on this path.
    } // Complete DelegateNeighborhoodSearchInitialSolutionGenerator construction after its initialization steps.

    /// <inheritdoc />
    public TSolution Create(IOptimizationProblem<TSolution> problem, IRandomSource random) => // Construct the  consumed by the caller.
        _factory(problem, random); // Produce the result of Create from this expression.
} // End the scope of the members that make up DelegateNeighborhoodSearchInitialSolutionGenerator.

/// <summary>Search policy used inside move-based local search.</summary>
public enum LocalSearchSelectionPolicy // Search policy used inside move-based local search.
{ // Group the supported values of LocalSearchSelectionPolicy.
    /// <summary>Accept the first strict improving move in enumeration order.</summary>
    FirstImprovement = 0, // Accept the first strict improving move in enumeration order.

    /// <summary>Scan the complete neighborhood and accept its best strict improvement.</summary>
    BestImprovement = 1 // Scan the complete neighborhood and accept its best strict improvement.
} // Close the set of named values used by this enumeration.

/// <summary>
/// Built-in acceptance rules for iterated local search. The best-so-far solution remains
/// managed independently by <see cref="OptimizationContext{TSolution}"/>.
/// </summary>
public enum NeighborhoodAcceptanceKind // Define the supported values carried by NeighborhoodAcceptanceKind.
{ // Group the supported values of NeighborhoodAcceptanceKind.
    /// <summary>Accept a locally improved candidate only when it strictly improves the incumbent.</summary>
    ImprovingOnly = 0, // Accept a locally improved candidate only when it strictly improves the incumbent.

    /// <summary>Accept when the candidate improves or exactly ties the incumbent objective.</summary>
    ImprovingOrEqual = 1, // Accept when the candidate improves or exactly ties the incumbent objective.

    /// <summary>Accept every non-NaN candidate, allowing deliberate diversification.</summary>
    Always = 2 // Accept every non-NaN candidate, allowing deliberate diversification.
} // Close the set of named values used by this enumeration.

/// <summary>
/// Domain-owned perturbation used by iterated local search to leave the current local optimum basin.
/// The supplied solution is an owned clone and may therefore be mutated in place.
/// </summary>
public interface ISolutionPerturbation<TSolution> // Define the contract that implementations of ISolutionPerturbation must supply.
{ // Keep the implementation and owned state for ISolutionPerturbation within this type.
    /// <summary>Perturbs an owned candidate solution in place.</summary>
    void Perturb( // Perturbs an owned candidate solution in place.
        ref TSolution solution, // Allow this operation to update the caller's incumbent solution reference or value.
        IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
        IRandomSource random); // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
} // End the scope of the members that make up ISolutionPerturbation.

/// <summary>Delegate signature for a domain-owned ILS perturbation.</summary>
public delegate void SolutionPerturbationDelegate<TSolution>( // Declare the input and result contract for SolutionPerturbationDelegate callbacks.
    ref TSolution solution, // Allow this operation to update the caller's incumbent solution reference or value.
    IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
    IRandomSource random); // Use the supplied random stream so this operation participates in the caller's stochastic sequence.

/// <summary>Delegate-backed solution perturbation.</summary>
public sealed class DelegateSolutionPerturbation<TSolution> : ISolutionPerturbation<TSolution> // Provide the ISolutionPerturbation<TSolution> contract through DelegateSolutionPerturbation.
{ // Keep the implementation and owned state for DelegateSolutionPerturbation within this type.
    private readonly SolutionPerturbationDelegate<TSolution> _perturbation; // Keep the perturbation as state owned by this type.

    /// <summary>Creates a delegate-backed perturbation.</summary>
    public DelegateSolutionPerturbation(SolutionPerturbationDelegate<TSolution> perturbation) // Creates a delegate-backed perturbation.
    { // Establish the initial state of DelegateSolutionPerturbation.
        _perturbation = perturbation ?? throw new ArgumentNullException(nameof(perturbation)); // Set the perturbation for later work on this path.
    } // Complete DelegateSolutionPerturbation construction after its initialization steps.

    /// <inheritdoc />
    public void Perturb( // Perform perturb using the supplied inputs.
        ref TSolution solution, // Allow this operation to update the caller's incumbent solution reference or value.
        IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
        IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        _perturbation(ref solution, problem, random); // Produce the result of Perturb from this expression.
} // End the scope of the members that make up DelegateSolutionPerturbation.

/// <summary>Result returned by a reusable local-search procedure.</summary>
public readonly struct LocalSearchProcedureResult // Result returned by a reusable local-search procedure.
{ // Keep the implementation and owned state for LocalSearchProcedureResult within this type.
    /// <summary>Creates a local-search procedure result.</summary>
    public LocalSearchProcedureResult( // Creates a local-search procedure result.
        double fitness, // Use the fitness data supplied by the caller.
        long acceptedMoves, // Use the accepted-move count supplied by the caller.
        bool localOptimum, // Receive the local optimum through the bool contract.
        StoppingDecision stoppingDecision) // Receive the stopping decision through the StoppingDecision contract.
    { // Establish the initial state of LocalSearchProcedureResult.
        Fitness = fitness; // Set the fitness for later work on this path.
        AcceptedMoves = acceptedMoves; // Set the accepted moves for later work on this path.
        IsLocalOptimum = localOptimum; // Set the is local optimum for later work on this path.
        StoppingDecision = stoppingDecision; // Set the stopping decision for later work on this path.
    } // Complete LocalSearchProcedureResult construction after its initialization steps.

    /// <summary>Objective value of the returned solution.</summary>
    public double Fitness { get; } // Objective value of the returned solution.

    /// <summary>Number of improving moves accepted during this invocation.</summary>
    public long AcceptedMoves { get; } // Number of improving moves accepted during this invocation.

    /// <summary>Whether the procedure proved that no strict improving move remains.</summary>
    public bool IsLocalOptimum { get; } // Whether the procedure proved that no strict improving move remains.

    /// <summary>Common stopping decision observed while improving the solution.</summary>
    public StoppingDecision StoppingDecision { get; } // Common stopping decision observed while improving the solution.
} // End the scope of the members that make up LocalSearchProcedureResult.

/// <summary>
/// Reusable local-improvement procedure. Implementations use the common OptimizationContext
/// so objective probes, callbacks, cancellation, best-so-far state and stopping stay exact.
/// </summary>
public interface ILocalSearchProcedure<TSolution> // Define the contract that implementations of ILocalSearchProcedure must supply.
{ // Keep the implementation and owned state for ILocalSearchProcedure within this type.
    /// <summary>Improves <paramref name="solution"/> in place from its known objective value.</summary>
    LocalSearchProcedureResult Improve( // Expose the result of improve through the LocalSearchProcedureResult contract.
        ref TSolution solution, // Allow this operation to update the caller's incumbent solution reference or value.
        double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
        OptimizationContext<TSolution> context, // Use the context carrying run state and services supplied by the caller.
        ISolutionCloner<TSolution> solutionCloner, // Use the solution snapshot policy supplied by the caller.
        CancellationToken cancellationToken); // Receive the cancellation signal owned by the caller.
} // End the scope of the members that make up ILocalSearchProcedure.
