namespace MetaheuristicsPlatform.Evaluation.Delegates; // Keep the following types in the MetaheuristicsPlatform.Evaluation.Delegates namespace.

/// <summary>Adapts a caller&apos;s objective function to the evaluation pipeline.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
public sealed class DelegateSolutionEvaluator<TSolution> : // Keep the state and operations for DelegateSolutionEvaluator together.
    ISolutionEvaluator<TSolution> // Provide the ISolutionEvaluator<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for DelegateSolutionEvaluator within this type.
    private readonly SolutionEvaluatorDelegate<TSolution> _evaluate; // Keep the evaluate as state owned by this type.

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="evaluate">Delegate that supplies the candidate objective.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateSolutionEvaluator( // Creates an adapter around a caller-supplied callback.
        SolutionEvaluatorDelegate<TSolution> evaluate) // Delegate that supplies the candidate objective.
    { // Establish the initial state of DelegateSolutionEvaluator.
        _evaluate = // Set the evaluate for later work on this path.
            evaluate ?? // Compute the next evaluate from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(evaluate)); // Use the value computed by nameof as an input to ArgumentNullException.
    } // Complete DelegateSolutionEvaluator construction after its initialization steps.

    /// <summary>Obtains the objective value for one decoded solution.</summary>
    /// <param name="solution">Problem solution to evaluate.</param>
    /// <param name="cancellationToken">Token the objective evaluation can observe.</param>
    /// <returns>The solution's objective value.</returns>
    public double Evaluate( // Obtains the objective value for one decoded solution.
        TSolution solution, // Problem solution to evaluate.
        CancellationToken cancellationToken = default) => // Token the objective evaluation can observe.
        _evaluate( // Produce the result of Evaluate from this expression.
            solution, // Pass the solution representation to _evaluate.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
} // End the scope of the members that make up DelegateSolutionEvaluator.