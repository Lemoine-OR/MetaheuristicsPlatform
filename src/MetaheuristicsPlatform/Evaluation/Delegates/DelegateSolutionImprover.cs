namespace MetaheuristicsPlatform.Evaluation.Delegates; // Keep the following types in the MetaheuristicsPlatform.Evaluation.Delegates namespace.

/// <summary>Adapts a caller&apos;s improvement operation to the evaluation pipeline.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
public sealed class DelegateSolutionImprover<TSolution> : // Keep the state and operations for DelegateSolutionImprover together.
    ISolutionImprover<TSolution> // Provide the ISolutionImprover<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for DelegateSolutionImprover within this type.
    private readonly SolutionMutationDelegate<TSolution>? _byValueImprove; // Keep the by value improve as state owned by this type.
    private readonly RefSolutionMutationDelegate<TSolution>? _byRefImprove; // Keep the by ref improve as state owned by this type.

    /// <summary>
    /// Compatibility constructor for mutable reference-type solutions.
    /// </summary>
    public DelegateSolutionImprover( // Compatibility constructor for mutable reference-type solutions.
        SolutionMutationDelegate<TSolution> improve) // Receive the improve through the SolutionMutationDelegate<TSolution> contract.
    { // Establish the initial state of DelegateSolutionImprover.
        ArgumentNullException.ThrowIfNull(improve); // Apply the ThrowIfNull guard before using the current inputs.

        if (typeof(TSolution).IsValueType) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Value-type solutions require RefSolutionMutationDelegate<TSolution> " + // Include this value in the accumulated sum.
                "so improved values propagate back to the pipeline.", // Include this value in the accumulated sum.
                nameof(improve)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        _byValueImprove = improve; // Set the by value improve for later work on this path.
    } // Complete DelegateSolutionImprover construction after its initialization steps.

    /// <summary>
    /// Preferred constructor. Correct for both reference and value types.
    /// </summary>
    public DelegateSolutionImprover( // Preferred constructor. Correct for both reference and value types.
        RefSolutionMutationDelegate<TSolution> improve) // Receive the improve through the RefSolutionMutationDelegate<TSolution> contract.
    { // Establish the initial state of DelegateSolutionImprover.
        _byRefImprove = // Set the by ref improve for later work on this path.
            improve ?? // Compute the next by ref improve from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(improve)); // Use the value computed by nameof as an input to ArgumentNullException.
    } // Complete DelegateSolutionImprover construction after its initialization steps.

    /// <summary>Invokes the supplied improvement callback.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="cancellationToken">Token the operation may observe for cancellation.</param>
    /// <returns>Whether the callback reports a change.</returns>
    public bool Improve( // Invokes the supplied improvement callback.
        ref TSolution solution, // Solution passed to the operation.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Prepare the local state needed to produce the result of Improve.
        if (_byRefImprove is not null) // Use the completed condition to select whether this branch may proceed.
        { // Use the optional input only after verifying that it was supplied.
            return _byRefImprove( // Return the result of the operation configured by the following arguments.
                ref solution, // Pass the solution representation to _byRefImprove.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
        } // Rejoin the common path after processing the available optional input.

        return _byValueImprove!( // Return the result of the operation configured by the following arguments.
            solution, // Complete the nested call or constructor before passing its value to the enclosing operation.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    } // End Improve after resolving its result or failure path.
} // End the scope of the members that make up DelegateSolutionImprover.