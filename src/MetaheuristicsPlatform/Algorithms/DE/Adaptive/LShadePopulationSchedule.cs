namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// Equation (10) Linear Population Size Reduction schedule.
/// </summary>
public sealed class LShadePopulationSchedule // Keep the state and operations for LShadePopulationSchedule together.
{ // Keep the implementation and owned state for LShadePopulationSchedule within this type.
    private readonly LinearDePopulationSizeReductionPolicy _policy = // Keep the policy as state owned by this type.
        new(); // Construct the value used for policy before invoking its consumers.

    /// <summary>Computes the target size at the current stage of the evaluation budget.</summary>
    /// <param name="initialPopulationSize">The size of the population at initialization.</param>
    /// <param name="currentPopulationSize">The size of the population before reduction.</param>
    /// <param name="minimumPopulationSize">The lower bound for the reduced population size.</param>
    /// <param name="functionEvaluations">The number of objective evaluations already performed.</param>
    /// <param name="maximumFunctionEvaluations">The objective-evaluation budget.</param>
    /// <returns>The target size subject to the population limits.</returns>
    public int GetTargetPopulationSize( // Computes the target size at the current stage of the evaluation budget.
        int initialPopulationSize, // The size of the population at initialization.
        int currentPopulationSize, // The size of the population before reduction.
        int minimumPopulationSize, // The lower bound for the reduced population size.
        long functionEvaluations, // The number of objective evaluations already performed.
        long maximumFunctionEvaluations) // The objective-evaluation budget.
    { // Resolve the requested value from the available inputs and state.
        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new DePopulationSizeContext( // Construct the value used for the context carrying run state and services before invoking its consumers.
                initialPopulationSize, // Use the current initial population size for DePopulationSizeContext.
                currentPopulationSize, // Use the current current population size for DePopulationSizeContext.
                minimumPopulationSize, // Use the current minimum population size for DePopulationSizeContext.
                functionEvaluations, // Pass the objective-evaluation count to DePopulationSizeContext.
                maximumFunctionEvaluations); // Supply maximumFunctionEvaluations as input 5 to DePopulationSizeContext.

        int target = // Compute the target candidate index once for the operations that follow.
            _policy.GetTargetPopulationSize( // Compute the target candidate index using the operation and inputs below.
                in context); // Pass the context carrying run state and services to GetTargetPopulationSize.

        return Math.Min( // Return the result of the operation configured by the following arguments.
            currentPopulationSize, // Use this as the first value in the min comparison.
            target); // Pass the target candidate index to Min.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up LShadePopulationSchedule.