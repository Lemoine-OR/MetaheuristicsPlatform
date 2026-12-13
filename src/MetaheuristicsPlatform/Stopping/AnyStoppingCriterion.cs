using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Stopping; // Keep the following types in the MetaheuristicsPlatform.Stopping namespace.

/// <summary>Stops as soon as any child criterion stops.</summary>
public sealed class AnyStoppingCriterion : IStoppingCriterion // Provide the IStoppingCriterion contract through AnyStoppingCriterion.
{ // Keep the implementation and owned state for AnyStoppingCriterion within this type.
    private readonly IReadOnlyList<IStoppingCriterion> _criteria; // Keep the criteria as state owned by this type.

    /// <summary>Groups an ordered collection of child stopping criteria.</summary>
    /// <param name="criteria">Nonempty array of non-null criteria evaluated in array order.</param>
    /// <exception cref="ArgumentNullException">The array is null.</exception>
    /// <exception cref="ArgumentException">The array is empty or contains a null entry.</exception>
    /// <remarks>The array is retained directly. Keep its membership valid while this criterion is in use.</remarks>
    public AnyStoppingCriterion(params IStoppingCriterion[] criteria) // Groups an ordered collection of child stopping criteria.
    { // Establish the initial state of AnyStoppingCriterion.
        ArgumentNullException.ThrowIfNull(criteria); // Apply the ThrowIfNull guard before using the current inputs.
        if (criteria.Length == 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException("At least one stopping criterion is required.", nameof(criteria)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (criteria.Any(static criterion => criterion is null)) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException("Stopping criteria cannot contain null elements.", nameof(criteria)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        _criteria = criteria; // Set the criteria for later work on this path.
    } // Complete AnyStoppingCriterion construction after its initialization steps.

    /// <summary>Gets the name of the composite criterion.</summary>
    public string Name => "Any"; // Gets the name of the composite criterion.

    /// <summary>Stops as soon as one child asks to stop.</summary>
    /// <param name="state">Checkpoint state shared across evaluated children.</param>
    /// <param name="sense">Objective direction forwarded to each evaluated child.</param>
    /// <returns>The first stop decision from a child, or a composite continue decision.</returns>
    public StoppingDecision Evaluate(in OptimizationState state, OptimizationSense sense) // Stops as soon as one child asks to stop.
    { // Keep the evaluation state and temporary results scoped to this call.
        foreach (IStoppingCriterion criterion in _criteria) // Process each criterion from the supplied sequence.
        { // Handle the current criterion from the input sequence.
            StoppingDecision decision = criterion.Evaluate(in state, sense); // Compute the checkpoint decision once for the operations that follow.
            if (decision.ShouldStop) // Use the configured stopping decision before performing more search work.
            { // Honor the current stop decision before attempting more search work.
                return decision; // Return the checkpoint decision to the caller.
            } // Keep the termination handling within the positive stop branch.
        } // Finish the current criterion before advancing the sequence.

        return StoppingDecision.Continue(Name); // Return the result produced by Continue directly to the caller.
    } // Finish this evaluation path before returning control to the caller.
} // End the scope of the members that make up AnyStoppingCriterion.