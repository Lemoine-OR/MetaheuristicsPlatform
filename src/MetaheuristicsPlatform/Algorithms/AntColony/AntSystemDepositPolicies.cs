using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Algorithms.AntColony; // Keep the following types in the MetaheuristicsPlatform.Algorithms.AntColony namespace.

/// <summary>
/// Representation-independent constant deposit policy.
/// Useful when the domain supplies quality information outside the raw objective scale.
/// </summary>
public sealed class ConstantAntSystemDepositPolicy<TSolution> : // Keep the state and operations for ConstantAntSystemDepositPolicy together.
    IAntSystemDepositPolicy<TSolution> // Provide the IAntSystemDepositPolicy<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for ConstantAntSystemDepositPolicy within this type.
    private readonly double _deposit; // Keep the deposit as state owned by this type.

    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="deposit">Constant pheromone amount supplied by the policy.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public ConstantAntSystemDepositPolicy(double deposit = 1.0) // Creates the policy with the supplied configuration.
    { // Establish the initial state of ConstantAntSystemDepositPolicy.
        if (!double.IsFinite(deposit) || deposit < 0.0) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(deposit)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        _deposit = deposit; // Set the deposit for later work on this path.
    } // Complete ConstantAntSystemDepositPolicy construction after its initialization steps.

    /// <summary>Stable component identifier.</summary>
    public string Id => AntColonyComponentIds.ConstantDeposit; // Stable component identifier.

    /// <summary>Returns the deposit multiplier applied to every used pheromone key.</summary>
    public double GetDeposit( // Returns the deposit multiplier applied to every used pheromone key.
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        double objective, // Use the objective value supplied by the caller.
        int antIndex, // Use the caller's ant index to scope this operation.
        int antCount, // Use the caller's ant count to scope this operation.
        IOptimizationProblem<TSolution> problem) => // Use the problem definition supplied by the caller.
        _deposit; // Produce the result of GetDeposit from this expression.
} // End the scope of the members that make up ConstantAntSystemDepositPolicy.

/// <summary>
/// Classical Ant-System-style Q/L deposit for positive minimization objectives.
/// The explicit domain restriction prevents a misleading generic inversion of arbitrary objectives.
/// </summary>
public sealed class PositiveInverseObjectiveAntSystemDepositPolicy<TSolution> : // Keep the state and operations for PositiveInverseObjectiveAntSystemDepositPolicy together.
    IAntSystemDepositPolicy<TSolution> // Provide the IAntSystemDepositPolicy<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for PositiveInverseObjectiveAntSystemDepositPolicy within this type.
    private readonly double _q; // Keep the q as state owned by this type.

    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="q">Numerator used in the inverse-objective deposit.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public PositiveInverseObjectiveAntSystemDepositPolicy(double q = 1.0) // Creates the policy with the supplied configuration.
    { // Establish the initial state of PositiveInverseObjectiveAntSystemDepositPolicy.
        if (!double.IsFinite(q) || q <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(q)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        _q = q; // Set the q for later work on this path.
    } // Complete PositiveInverseObjectiveAntSystemDepositPolicy construction after its initialization steps.

    /// <summary>Stable component identifier.</summary>
    public string Id => AntColonyComponentIds.PositiveInverseObjectiveDeposit; // Stable component identifier.

    /// <summary>Returns the deposit multiplier applied to every used pheromone key.</summary>
    public double GetDeposit( // Returns the deposit multiplier applied to every used pheromone key.
        in TSolution solution, // Inspect the current solution without replacing the caller's value.
        double objective, // Use the objective value supplied by the caller.
        int antIndex, // Use the caller's ant index to scope this operation.
        int antCount, // Use the caller's ant count to scope this operation.
        IOptimizationProblem<TSolution> problem) // Use the problem definition supplied by the caller.
    { // Resolve the requested value from the available inputs and state.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.

        if (problem.Sense != OptimizationSense.Minimize) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "The Q/L Ant System deposit is defined here only for minimization problems."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(objective) || objective <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "The Q/L Ant System deposit requires a finite strictly-positive objective."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.

        return _q / objective; // Return the computed value without retaining local intermediate state.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up PositiveInverseObjectiveAntSystemDepositPolicy.
