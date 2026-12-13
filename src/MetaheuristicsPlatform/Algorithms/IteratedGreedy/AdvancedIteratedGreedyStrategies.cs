using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.IteratedGreedy; // Keep the following types in the MetaheuristicsPlatform.Algorithms.IteratedGreedy namespace.

/// <summary>
/// State exposed to an Iterated Greedy destruction-size controller.
/// ConsecutiveNonImprovingIterations counts complete IG cycles that did not improve
/// the run-wide best-so-far solution.
/// </summary>
public readonly record struct IteratedGreedyDestructionSizeContext( // Keep the supplied values together in the IteratedGreedyDestructionSizeContext record.
    OptimizationSense Sense, // Interpret objective comparisons using the caller's direction.
    long Iteration, // Receive the iteration through the long contract.
    int BaseDestructionSize, // Use the caller's base destruction size to scope this operation.
    int ConsecutiveNonImprovingIterations, // Receive the consecutive non improving iterations through the int contract.
    double CurrentObjective, // Receive the current objective through the double contract.
    double BestObjective); // Receive the best objective through the double contract.

/// <summary>
/// Selects the destruction size used by one Iterated Greedy cycle.
/// </summary>
public interface IIteratedGreedyDestructionSizePolicy // Define the contract that implementations of IIteratedGreedyDestructionSizePolicy must supply.
{ // Keep the implementation and owned state for IIteratedGreedyDestructionSizePolicy within this type.
    /// <summary>Selects the number of components to remove at the current search step.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <returns>The number of components selected for destruction.</returns>
    int SelectDestructionSize( // Selects the number of components to remove at the current search step.
        in IteratedGreedyDestructionSizeContext context); // Search state used by this operation.
} // End the scope of the members that make up IIteratedGreedyDestructionSizePolicy.

/// <summary>
/// Preserves the canonical fixed destruction size supplied by IteratedGreedyParameters.
/// </summary>
public sealed class FixedIteratedGreedyDestructionSizePolicy : // Keep the state and operations for FixedIteratedGreedyDestructionSizePolicy together.
    IIteratedGreedyDestructionSizePolicy // Provide the IIteratedGreedyDestructionSizePolicy contract through this implementation.
{ // Keep the implementation and owned state for FixedIteratedGreedyDestructionSizePolicy within this type.
    /// <summary>Shared instance exposed by the component.</summary>
    public static FixedIteratedGreedyDestructionSizePolicy Instance { get; } = new(); // Shared instance exposed by the component.

    private FixedIteratedGreedyDestructionSizePolicy() // Initialize a FixedIteratedGreedyDestructionSizePolicy with the state supplied by its caller.
    { // Establish the initial state of FixedIteratedGreedyDestructionSizePolicy.
    } // Complete FixedIteratedGreedyDestructionSizePolicy construction after its initialization steps.

    /// <summary>Selects the number of components to remove at the current search step.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <returns>The number of components selected for destruction.</returns>
    public int SelectDestructionSize( // Selects the number of components to remove at the current search step.
        in IteratedGreedyDestructionSizeContext context) // Search state used by this operation.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        if (context.BaseDestructionSize <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new InvalidOperationException("The base destruction size must be positive."); // Stop this path and report the exception instead of returning a partial result.

        return context.BaseDestructionSize; // Expose the resulting base destruction size to the caller.
    } // Return the selected item or outcome before the caller applies the next update.
} // End the scope of the members that make up FixedIteratedGreedyDestructionSizePolicy.

/// <summary>
/// Generic stagnation-responsive destruction-size controller.
/// This is reusable platform infrastructure inspired by adaptive-destruction IG research;
/// it is not claimed to reproduce any one problem-specific published AIG formula.
/// </summary>
public sealed class StagnationEscalatingIteratedGreedyDestructionSizePolicy : // Keep the state and operations for StagnationEscalatingIteratedGreedyDestructionSizePolicy together.
    IIteratedGreedyDestructionSizePolicy // Provide the IIteratedGreedyDestructionSizePolicy contract through this implementation.
{ // Keep the implementation and owned state for StagnationEscalatingIteratedGreedyDestructionSizePolicy within this type.
    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="minimumDestructionSize">Lower bound on the number of components selected for destruction.</param>
    /// <param name="maximumDestructionSize">Upper bound on the number of components selected for destruction.</param>
    /// <param name="stagnationWindow">Number of non-improving steps considered by the stagnation policy.</param>
    /// <param name="increment">Configured amount by which the destruction size increases.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public StagnationEscalatingIteratedGreedyDestructionSizePolicy( // Creates the policy with the supplied configuration.
        int minimumDestructionSize, // Lower bound on the number of components selected for destruction.
        int maximumDestructionSize, // Upper bound on the number of components selected for destruction.
        int stagnationWindow, // Number of non-improving steps considered by the stagnation policy.
        int increment = 1) // Configured amount by which the destruction size increases.
    { // Establish the initial state of StagnationEscalatingIteratedGreedyDestructionSizePolicy.
        if (minimumDestructionSize <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(minimumDestructionSize)); // Stop this path and report the exception instead of returning a partial result.

        if (maximumDestructionSize < minimumDestructionSize) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(maximumDestructionSize)); // Stop this path and report the exception instead of returning a partial result.

        if (stagnationWindow <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(stagnationWindow)); // Stop this path and report the exception instead of returning a partial result.

        if (increment <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(increment)); // Stop this path and report the exception instead of returning a partial result.

        MinimumDestructionSize = minimumDestructionSize; // Set the minimum destruction size for later work on this path.
        MaximumDestructionSize = maximumDestructionSize; // Set the maximum destruction size for later work on this path.
        StagnationWindow = stagnationWindow; // Set the stagnation window for later work on this path.
        Increment = increment; // Set the increment for later work on this path.
    } // Complete StagnationEscalatingIteratedGreedyDestructionSizePolicy construction after its initialization steps.

    /// <summary>Lower bound on the number of components selected for destruction.</summary>
    public int MinimumDestructionSize { get; } // Lower bound on the number of components selected for destruction.
    /// <summary>Upper bound on the number of components selected for destruction.</summary>
    public int MaximumDestructionSize { get; } // Upper bound on the number of components selected for destruction.
    /// <summary>Number of non-improving steps considered by the stagnation rule.</summary>
    public int StagnationWindow { get; } // Number of non-improving steps considered by the stagnation rule.
    /// <summary>The amount added to the destruction size during escalation.</summary>
    public int Increment { get; } // The amount added to the destruction size during escalation.

    /// <summary>Selects the number of components to remove at the current search step.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <returns>The number of components selected for destruction.</returns>
    public int SelectDestructionSize( // Selects the number of components to remove at the current search step.
        in IteratedGreedyDestructionSizeContext context) // Search state used by this operation.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        if (context.ConsecutiveNonImprovingIterations < 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(context), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "The stagnation counter cannot be negative."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.

        long levels = // Keep the levels local to the operation that uses it below.
            context.ConsecutiveNonImprovingIterations / // Use this value as the numerator.
            (long)StagnationWindow; // Use this denominator to scale the numerator.

        long requested = // Keep the requested local to the operation that uses it below.
            MinimumDestructionSize + // Include the minimum destruction size in the accumulated sum.
            levels * Increment; // Add this contribution to the preceding terms.

        return (int)Math.Min( // Supply the final input to Min before using its outcome.
            MaximumDestructionSize, // Use this as the first value in the min comparison.
            requested); // Compare against this second value before choosing the min.
    } // Return the selected item or outcome before the caller applies the next update.
} // End the scope of the members that make up StagnationEscalatingIteratedGreedyDestructionSizePolicy.

/// <summary>Improves the partial candidate after destruction and before reconstruction.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <typeparam name="TRemoved">Information removed during destruction and retained for repair.</typeparam>
/// <param name="partialSolution">The candidate modified during destruction, improvement, or reconstruction.</param>
/// <param name="removedComponents">The removed information available to the reconstruction phase.</param>
/// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
/// <param name="random">Run-owned random source available to the operation.</param>
/// <param name="cancellationToken">Token the operation may observe for cancellation.</param>
public delegate void IteratedGreedyPartialSolutionImprovementDelegate<TSolution,TRemoved>( // Declare the input and result contract for IteratedGreedyPartialSolutionImprovementDelegate callbacks.
    ref TSolution partialSolution, // The candidate modified during destruction, improvement, or reconstruction.
    in TRemoved removedComponents, // The removed information available to the reconstruction phase.
    IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
    IRandomSource random, // Run-owned random source available to the operation.
    CancellationToken cancellationToken); // Token the operation may observe for cancellation.

/// <summary>
/// Optional advanced hook executed after destruction and before reconstruction.
/// The common objective evaluator is intentionally not exposed because a generic platform
/// cannot assume that a partial solution has the same objective semantics as a complete one.
/// Domain implementations may evaluate/optimize the partial representation using their own
/// scientifically valid partial-solution model.
/// </summary>
public interface IIteratedGreedyPartialSolutionImprovement<TSolution,TRemoved> // Define the contract that implementations of IIteratedGreedyPartialSolutionImprovement must supply.
{ // Keep the implementation and owned state for IIteratedGreedyPartialSolutionImprovement within this type.
    /// <summary>Improves a partial solution before reconstruction.</summary>
    /// <param name="partialSolution">Partial solution passed to the operation.</param>
    /// <param name="removedComponents">Components removed during the preceding destruction.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <param name="cancellationToken">Token the operation may observe for cancellation.</param>
    void Improve( // Improves a partial solution before reconstruction.
        ref TSolution partialSolution, // Partial solution passed to the operation.
        in TRemoved removedComponents, // Components removed during the preceding destruction.
        IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random, // Run-owned random source available to the operation.
        CancellationToken cancellationToken); // Token the operation may observe for cancellation.
} // End the scope of the members that make up IIteratedGreedyPartialSolutionImprovement.

/// <summary>Delegate-backed partial-solution improvement hook.</summary>
public sealed class DelegateIteratedGreedyPartialSolutionImprovement<TSolution,TRemoved> : // Keep the state and operations for DelegateIteratedGreedyPartialSolutionImprovement together.
    IIteratedGreedyPartialSolutionImprovement<TSolution,TRemoved> // Provide the IIteratedGreedyPartialSolutionImprovement<TSolution,TRemoved> contract through this implementation.
{ // Keep the implementation and owned state for DelegateIteratedGreedyPartialSolutionImprovement within this type.
    private readonly IteratedGreedyPartialSolutionImprovementDelegate<TSolution,TRemoved> _improvement; // Keep the improvement as state owned by this type.

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="improvement">Improvement method or callback applied to the candidate.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateIteratedGreedyPartialSolutionImprovement( // Creates an adapter around a caller-supplied callback.
        IteratedGreedyPartialSolutionImprovementDelegate<TSolution,TRemoved> improvement) // Improvement method or callback applied to the candidate.
    { // Establish the initial state of DelegateIteratedGreedyPartialSolutionImprovement.
        _improvement = // Set the improvement for later work on this path.
            improvement ?? // Compute the next improvement from the following expression.
            throw new ArgumentNullException(nameof(improvement)); // Supply the fallback when the preferred value is unavailable.
    } // Complete DelegateIteratedGreedyPartialSolutionImprovement construction after its initialization steps.

    /// <summary>Improves a partial solution before reconstruction.</summary>
    /// <param name="partialSolution">Partial solution passed to the operation.</param>
    /// <param name="removedComponents">Components removed during the preceding destruction.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <param name="cancellationToken">Token the operation may observe for cancellation.</param>
    public void Improve( // Improves a partial solution before reconstruction.
        ref TSolution partialSolution, // Partial solution passed to the operation.
        in TRemoved removedComponents, // Components removed during the preceding destruction.
        IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random, // Run-owned random source available to the operation.
        CancellationToken cancellationToken) => // Token the operation may observe for cancellation.
        _improvement( // Produce the result of Improve from this expression.
            ref partialSolution, // Allow _improvement to update partialSolution in the caller's storage.
            in removedComponents, // Pass removedComponents by read-only reference to _improvement.
            problem, // Pass the problem definition to _improvement.
            random, // Pass the caller's random stream to _improvement.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
} // End the scope of the members that make up DelegateIteratedGreedyPartialSolutionImprovement.
