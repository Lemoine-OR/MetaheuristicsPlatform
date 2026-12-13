using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.Evaluation; // Keep the following types in the MetaheuristicsPlatform.Evaluation namespace.

/// <summary>
/// Adapts a non-Lamarckian evaluation pipeline to the standard optimization-problem API.
/// </summary>
public sealed class EvaluationPipelineProblemAdapter<TCandidate, TSolution> : // Keep the state and operations for EvaluationPipelineProblemAdapter together.
    IOptimizationProblem<TCandidate>, // Provide the IOptimizationProblem<TCandidate> contract through this implementation.
    IEvaluationCharacteristicsProvider // Provide the IEvaluationCharacteristicsProvider contract through this implementation.
{ // Keep the implementation and owned state for EvaluationPipelineProblemAdapter within this type.
    private readonly IEvaluationPipeline<TCandidate, TSolution> _pipeline; // Keep the pipeline as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="pipeline">Pipeline used to evaluate a candidate.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public EvaluationPipelineProblemAdapter( // Initializes the component with the supplied settings.
        OptimizationSense sense, // Direction in which objective values are compared.
        IEvaluationPipeline<TCandidate, TSolution> pipeline) // Pipeline used to evaluate a candidate.
    { // Establish the initial state of EvaluationPipelineProblemAdapter.
        _pipeline = // Set the pipeline for later work on this path.
            pipeline ?? // Compute the next pipeline from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(pipeline)); // Use the value computed by nameof as an input to ArgumentNullException.

        if (pipeline.FeedbackMode == // Reject the invalid input or state before the remaining operation can use it.
            ImprovementFeedbackMode.Lamarckian) // Compare the preceding value against this reference.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "The standard IOptimizationProblem<T> API cannot expose Lamarckian " + // Include this value in the accumulated sum.
                "candidate replacement. Use the evaluation pipeline directly or an " + // Include this value in the accumulated sum.
                "algorithm that consumes IEvaluationPipeline.", // Include this value in the accumulated sum.
                nameof(pipeline)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        Sense = sense; // Set the sense for later work on this path.
    } // Complete EvaluationPipelineProblemAdapter construction after its initialization steps.

    /// <summary>Gets the optimization sense.</summary>
    public OptimizationSense Sense { get; } // Gets the optimization sense.

    /// <summary>Gets the concurrency capability, expected cost, and timing variability of candidate evaluation.</summary>
    /// <remarks>Declare parallel support only when concurrent evaluations against this problem instance are safe.</remarks>
    public EvaluationCharacteristics // Expose the evaluation characteristics through this member.
        EvaluationCharacteristics => // Expose the evaluation characteristics value through the expression below.
        _pipeline.EvaluationCharacteristics; // Resolve the value returned as the evaluation characteristics.

    /// <summary>Evaluates the supplied solution using the configured objective or evaluator.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <returns>The result of evaluating the solution.</returns>
    public double Evaluate(TCandidate solution) // Evaluates the supplied solution using the configured objective or evaluator.
    { // Keep the evaluation state and temporary results scoped to this call.
        TCandidate candidate = solution; // Keep the candidate local to the operation that uses it below.

        return _pipeline // Expose the resulting fitness to the caller.
            .Evaluate( // Evaluate this input using the supplied objective contract.
                ref candidate) // Supply the candidate solution to the evaluation operation.
            .Fitness; // Read or invoke the fitness member on the value produced above.
    } // Finish this evaluation path before returning control to the caller.
} // End the scope of the members that make up EvaluationPipelineProblemAdapter.