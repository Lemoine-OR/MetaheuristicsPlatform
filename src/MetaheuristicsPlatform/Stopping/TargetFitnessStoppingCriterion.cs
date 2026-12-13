using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Stopping; // Keep the following types in the MetaheuristicsPlatform.Stopping namespace.

/// <summary>Stops when the target fitness has been reached.</summary>
public sealed class TargetFitnessStoppingCriterion : IStoppingCriterion // Provide the IStoppingCriterion contract through TargetFitnessStoppingCriterion.
{ // Keep the implementation and owned state for TargetFitnessStoppingCriterion within this type.
    /// <summary>Creates a criterion with a fixed limit for the run.</summary>
    /// <param name="targetFitness">Inclusive objective threshold. Infinity is accepted and NaN is rejected.</param>
    /// <exception cref="ArgumentOutOfRangeException">The threshold is NaN.</exception>
    public TargetFitnessStoppingCriterion(double targetFitness) // Creates a criterion with a fixed limit for the run.
    { // Establish the initial state of TargetFitnessStoppingCriterion.
        if (double.IsNaN(targetFitness)) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(targetFitness)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        TargetFitness = targetFitness; // Set the target fitness for later work on this path.
    } // Complete TargetFitnessStoppingCriterion construction after its initialization steps.

    /// <summary>Gets the inclusive target objective.</summary>
    public double TargetFitness { get; } // Gets the inclusive target objective.

    /// <summary>Gets the criterion name reported in stopping decisions.</summary>
    public string Name => "TargetFitness"; // Gets the criterion name reported in stopping decisions.

    /// <summary>Stops when the state has a best solution and its objective reaches the target.</summary>
    /// <param name="state">Run state at the current stopping checkpoint.</param>
    /// <param name="sense">Optimization direction. Determines whether reaching the target requires a lower or higher objective.</param>
    /// <returns>A stop decision when the limit is reached, otherwise a continue decision.</returns>
    public StoppingDecision Evaluate(in OptimizationState state, OptimizationSense sense) // Stops when the state has a best solution and its objective reaches the target.
    { // Keep the evaluation state and temporary results scoped to this call.
        bool reached = state.HasBestSolution && // Keep the reached local to the operation that uses it below.
                       sense.IsTargetReached(state.BestFitness, TargetFitness); // Require this additional condition before taking the guarded path.

        return reached // Choose the caller-visible result according to the condition below.
            ? StoppingDecision.Stop(Name, $"Target fitness ({TargetFitness:G17}) reached.") // Use this value when the preceding condition holds.
            : StoppingDecision.Continue(Name); // Use this alternative when the preceding condition fails.
    } // Finish this evaluation path before returning control to the caller.
} // End the scope of the members that make up TargetFitnessStoppingCriterion.