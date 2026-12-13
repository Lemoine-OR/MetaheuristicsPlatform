namespace MetaheuristicsPlatform.Evaluation.Delegates; // Keep the following types in the MetaheuristicsPlatform.Evaluation.Delegates namespace.

/// <summary>Adapts a caller&apos;s repair operation to the evaluation pipeline.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
public sealed class DelegateSolutionRepair<TSolution> : // Keep the state and operations for DelegateSolutionRepair together.
    ISolutionRepair<TSolution> // Provide the ISolutionRepair<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for DelegateSolutionRepair within this type.
    private readonly SolutionMutationDelegate<TSolution>? _byValueRepair; // Keep the by value repair as state owned by this type.
    private readonly RefSolutionMutationDelegate<TSolution>? _byRefRepair; // Keep the by ref repair as state owned by this type.

    /// <summary>
    /// Compatibility constructor for mutable reference-type solutions.
    /// </summary>
    public DelegateSolutionRepair( // Compatibility constructor for mutable reference-type solutions.
        SolutionMutationDelegate<TSolution> repair) // Receive the repair through the SolutionMutationDelegate<TSolution> contract.
    { // Establish the initial state of DelegateSolutionRepair.
        ArgumentNullException.ThrowIfNull(repair); // Apply the ThrowIfNull guard before using the current inputs.

        if (typeof(TSolution).IsValueType) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Value-type solutions require RefSolutionMutationDelegate<TSolution> " + // Include this value in the accumulated sum.
                "so repaired values propagate back to the pipeline.", // Include this value in the accumulated sum.
                nameof(repair)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        _byValueRepair = repair; // Set the by value repair for later work on this path.
    } // Complete DelegateSolutionRepair construction after its initialization steps.

    /// <summary>
    /// Preferred constructor. Correct for both reference and value types.
    /// </summary>
    public DelegateSolutionRepair( // Preferred constructor. Correct for both reference and value types.
        RefSolutionMutationDelegate<TSolution> repair) // Receive the repair through the RefSolutionMutationDelegate<TSolution> contract.
    { // Establish the initial state of DelegateSolutionRepair.
        _byRefRepair = // Set the by ref repair for later work on this path.
            repair ?? // Compute the next by ref repair from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(repair)); // Use the value computed by nameof as an input to ArgumentNullException.
    } // Complete DelegateSolutionRepair construction after its initialization steps.

    /// <summary>Invokes the supplied repair callback.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="cancellationToken">Token the operation may observe for cancellation.</param>
    /// <returns>Whether the callback reports a change.</returns>
    public bool Repair( // Invokes the supplied repair callback.
        ref TSolution solution, // Solution passed to the operation.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Apply the proposed operation to the supplied candidate or state.
        if (_byRefRepair is not null) // Use the completed condition to select whether this branch may proceed.
        { // Use the optional input only after verifying that it was supplied.
            return _byRefRepair( // Return the result of the operation configured by the following arguments.
                ref solution, // Pass the solution representation to the update or repair operation.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
        } // Rejoin the common path after processing the available optional input.

        return _byValueRepair!( // Return the result of the operation configured by the following arguments.
            solution, // Complete the nested call or constructor before passing its value to the enclosing operation.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // End the update before the surrounding search consumes the resulting state.
} // End the scope of the members that make up DelegateSolutionRepair.