using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.HyperHeuristics; // Keep the following types in the MetaheuristicsPlatform.HyperHeuristics namespace.

/// <summary>Represents a domain-owned solution used by the hyper-heuristic.</summary>
public interface IHyperHeuristicSolution // Represents a domain-owned solution used by the hyper-heuristic.
{ // Keep the implementation and owned state for IHyperHeuristicSolution within this type.
    /// <summary>Copies the solution for independent use by the search.</summary>
    /// <returns>The copied solution.</returns>
    IHyperHeuristicSolution Clone(); // Copies the solution for independent use by the search.
} // End the scope of the members that make up IHyperHeuristicSolution.

/// <summary>Defines a domain operation that can be selected by a hyper-heuristic.</summary>
public interface ILowLevelHeuristic // Defines a domain operation that can be selected by a hyper-heuristic.
{ // Keep the implementation and owned state for ILowLevelHeuristic within this type.
    /// <summary>Identifier exposed by the component for lookup and reporting.</summary>
    string Id { get; } // Identifier exposed by the component for lookup and reporting.

    /// <summary>Applies this low-level heuristic to the supplied solution.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    void Apply( // Applies this low-level heuristic to the supplied solution.
        IHyperHeuristicSolution solution, // Solution passed to the operation.
        IRandomSource random); // Run-owned random source available to the operation.
} // End the scope of the members that make up ILowLevelHeuristic.

/// <summary>Supplies candidates, evaluation, and low-level heuristics to a hyper-heuristic run.</summary>
public interface IHyperHeuristicDomain // Supplies candidates, evaluation, and low-level heuristics to a hyper-heuristic run.
{ // Keep the implementation and owned state for IHyperHeuristicDomain within this type.
    /// <summary>Direction in which objective values are compared.</summary>
    OptimizationSense Sense { get; } // Direction in which objective values are compared.

    /// <summary>The low-level heuristic operators offered by the domain.</summary>
    IReadOnlyList<ILowLevelHeuristic> Heuristics { get; } // The low-level heuristic operators offered by the domain.

    /// <summary>Creates the domain&apos;s initial candidate.</summary>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The initial candidate.</returns>
    IHyperHeuristicSolution CreateInitial( // Creates the domain's initial candidate.
        IRandomSource random); // Run-owned random source available to the operation.

    /// <summary>Evaluates the supplied solution using the configured objective or evaluator.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <returns>The result of evaluating the solution.</returns>
    double Evaluate( // Evaluates the supplied solution using the configured objective or evaluator.
        IHyperHeuristicSolution solution); // Solution passed to the operation.

    /// <summary>Extracts the domain&apos;s description of the supplied solution.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <returns>The description used by the hyper-heuristic.</returns>
    double[] Describe( // Extracts the domain's description of the supplied solution.
        IHyperHeuristicSolution solution); // Solution passed to the operation.
} // End the scope of the members that make up IHyperHeuristicDomain.

/// <summary>Stores the selected solution and accounting for a hyper-heuristic run.</summary>
public sealed class HyperHeuristicOptimizationResult // Stores the selected solution and accounting for a hyper-heuristic run.
{ // Keep the implementation and owned state for HyperHeuristicOptimizationResult within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="bestSolution">Best candidate retained by the run.</param>
    /// <param name="bestObjective">Best objective observed by the run at this checkpoint.</param>
    /// <param name="heuristicTrace">Low-level heuristic selections recorded during the run.</param>
    /// <param name="evaluations">Number of objective evaluations recorded by the run.</param>
    /// <param name="iterations">Number of completed iterations recorded by the run.</param>
    /// <param name="seed">Random seed recorded for the run.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public HyperHeuristicOptimizationResult( // Initializes the component with the supplied settings.
        IHyperHeuristicSolution bestSolution, // Best candidate retained by the run.
        double bestObjective, // Best objective observed by the run at this checkpoint.
        IReadOnlyList<string> heuristicTrace, // Low-level heuristic selections recorded during the run.
        int evaluations, // Number of objective evaluations recorded by the run.
        int iterations, // Number of completed iterations recorded by the run.
        ulong seed) // Random seed recorded for the run.
    { // Establish the initial state of HyperHeuristicOptimizationResult.
        ArgumentNullException.ThrowIfNull(bestSolution); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(heuristicTrace); // Apply the ThrowIfNull guard before using the current inputs.

        BestSolution = bestSolution.Clone(); // Replace the best solution with the value returned by Clone.
        BestObjective = bestObjective; // Set the best objective for later work on this path.
        HeuristicTrace = heuristicTrace.ToArray(); // Replace the heuristic trace with the value returned by ToArray.
        Evaluations = evaluations; // Set the evaluations for later work on this path.
        Iterations = iterations; // Set the iterations for later work on this path.
        Seed = seed; // Set the seed for later work on this path.
    } // Complete HyperHeuristicOptimizationResult construction after its initialization steps.

    /// <summary>The best solution retained by the hyper-heuristic.</summary>
    public IHyperHeuristicSolution BestSolution { get; } // The best solution retained by the hyper-heuristic.
    /// <summary>The objective of the best point retained by the run.</summary>
    public double BestObjective { get; } // The objective of the best point retained by the run.
    /// <summary>The recorded sequence of heuristic identifiers.</summary>
    public IReadOnlyList<string> HeuristicTrace { get; } // The recorded sequence of heuristic identifiers.
    /// <summary>Number of objective evaluations recorded by the run.</summary>
    public int Evaluations { get; } // Number of objective evaluations recorded by the run.
    /// <summary>Number of iterations recorded by the run.</summary>
    public int Iterations { get; } // Number of iterations recorded by the run.
    /// <summary>Random seed recorded for the run.</summary>
    public ulong Seed { get; } // Random seed recorded for the run.
} // End the scope of the members that make up HyperHeuristicOptimizationResult.

/// <summary>Defines the execution contract for a hyper-heuristic.</summary>
/// <typeparam name="TParameters">Algorithm-specific settings used by the optimizer.</typeparam>
public interface IHyperHeuristicOptimizer<in TParameters> // Define the contract that implementations of IHyperHeuristicOptimizer must supply.
    where TParameters : IMetaheuristicParameters // Require TParameters to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for IHyperHeuristicOptimizer within this type.
    /// <summary>Runs the optimizer for the supplied problem or domain.</summary>
    /// <param name="domain">Domain that supplies objective evaluation and low-level heuristics.</param>
    /// <param name="parameters">Algorithm-specific settings for this run.</param>
    /// <param name="options">Optional common run settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token used to observe cancellation during the run.</param>
    /// <returns>The result, including the outcome recorded by the implementation.</returns>
    HyperHeuristicOptimizationResult Optimize( // Runs the optimizer for the supplied problem or domain.
        IHyperHeuristicDomain domain, // Domain that supplies objective evaluation and low-level heuristics.
        TParameters parameters, // Algorithm-specific settings for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default); // Token used to observe cancellation during the run.
} // End the scope of the members that make up IHyperHeuristicOptimizer.

internal sealed class HyperHeuristicCandidate // Keep the state and operations for HyperHeuristicCandidate together.
{ // Keep the implementation and owned state for HyperHeuristicCandidate within this type.
    public HyperHeuristicCandidate( // Initialize a HyperHeuristicCandidate with the state supplied by its caller.
        IHyperHeuristicSolution solution, // Use the solution representation supplied by the caller.
        double objective) // Use the objective value supplied by the caller.
    { // Establish the initial state of HyperHeuristicCandidate.
        Solution = solution; // Set the solution for later work on this path.
        Objective = objective; // Set the objective for later work on this path.
    } // Complete HyperHeuristicCandidate construction after its initialization steps.

    public IHyperHeuristicSolution Solution { get; } // Expose the solution through this member.
    public double Objective { get; } // Expose the objective through this member.
} // End the scope of the members that make up HyperHeuristicCandidate.

internal static class HyperHeuristicToolkit // Keep the state and operations for HyperHeuristicToolkit together.
{ // Keep the implementation and owned state for HyperHeuristicToolkit within this type.
    public static IRandomSource CreateRandom( // Construct the random consumed by the caller.
        OptimizationOptions? options, // Use the configured execution controls supplied by the caller.
        out ulong seed) // Use the seed controlling the stochastic sequence supplied by the caller.
    { // Prepare the inputs and configuration assembled by CreateRandom.
        options ??= new OptimizationOptions(); // Store the updated value for later work in this operation.
        options.Validate(); // Check the preconditions enforced by Validate before continuing.
        seed = options.Seed; // Update the seed controlling the stochastic sequence for the current search step.
        return options.RandomSourceFactory.Create(seed); // Return the result produced by Create directly to the caller.
    } // Finish construction before returning the requested component or value.

    public static void ValidateDomain( // Check the supplied state or options before letting downstream operations use them.
        IHyperHeuristicDomain domain) // Receive the domain through the IHyperHeuristicDomain contract.
    { // Check the preconditions handled by ValidateDomain.
        ArgumentNullException.ThrowIfNull(domain); // Require a domain before obtaining its objective, operators, or representation.
        ArgumentNullException.ThrowIfNull(domain.Heuristics); // Apply the ThrowIfNull guard before using the current inputs.

        if (domain.Heuristics.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "A hyper-heuristic domain requires at least one low-level heuristic.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(domain)); // Use the value computed by nameof as an input to ArgumentException.

        HashSet<string> ids = // Keep the ids local to the operation that uses it below.
            new(StringComparer.Ordinal); // Construct the value used for ids before invoking its consumers.

        foreach (ILowLevelHeuristic heuristic in domain.Heuristics) // Process each heuristic from the supplied sequence.
        { // Handle the current heuristic from the input sequence.
            ArgumentNullException.ThrowIfNull(heuristic); // Apply the ThrowIfNull guard before using the current inputs.

            if (string.IsNullOrWhiteSpace(heuristic.Id)) // Reject the invalid input or state before the remaining operation can use it.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Low-level heuristic IDs must be non-empty.", // Supply this fixed value at argument 1 of ArgumentException.
                    nameof(domain)); // Use the value computed by nameof as an input to ArgumentException.

            if (!ids.Add(heuristic.Id)) // Reject the invalid input or state before the remaining operation can use it.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Low-level heuristic IDs must be unique.", // Supply this fixed value at argument 1 of ArgumentException.
                    nameof(domain)); // Use the value computed by nameof as an input to ArgumentException.
        } // Finish the current heuristic before advancing the sequence.
    } // Return normally once the applicable validation checks have passed.

    public static HyperHeuristicCandidate Initialize( // Expose the result of initialize through the HyperHeuristicCandidate contract.
        IHyperHeuristicDomain domain, // Receive the domain through the IHyperHeuristicDomain contract.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        ref int evaluations) // Allow this operation to update the objective-evaluation count in the caller.
    { // Prepare the state consumed by the first search update.
        IHyperHeuristicSolution solution = // Compute the solution representation once for the operations that follow.
            domain.CreateInitial(random); // Compute the solution representation using the operation and inputs below.

        return Evaluate( // Return the result of the operation configured by the following arguments.
            domain, // Supply domain as input 1 to Evaluate.
            solution, // Supply the solution representation to the evaluation operation.
            ref evaluations); // Supply the objective-evaluation count to the evaluation operation.
    } // End initialization after setting up the initial search state.

    public static HyperHeuristicCandidate CloneAndApply( // Expose the result of clone and apply through the HyperHeuristicCandidate contract.
        IHyperHeuristicDomain domain, // Receive the domain through the IHyperHeuristicDomain contract.
        HyperHeuristicCandidate current, // Use the incumbent solution supplied by the caller.
        int heuristicIndex, // Use the caller's heuristic index to scope this operation.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        ref int evaluations) // Allow this operation to update the objective-evaluation count in the caller.
    { // Prepare the local state needed to produce the result of CloneAndApply.
        IHyperHeuristicSolution solution = // Compute the solution representation once for the operations that follow.
            current.Solution.Clone(); // Compute the solution representation using the operation and inputs below.

        domain.Heuristics[heuristicIndex].Apply( // Apply the prepared operation through Apply at this point.
            solution, // Pass the solution representation to the update or repair operation.
            random); // Pass the caller's random stream to the update or repair operation.

        return Evaluate( // Return the result of the operation configured by the following arguments.
            domain, // Supply domain as input 1 to Evaluate.
            solution, // Supply the solution representation to the evaluation operation.
            ref evaluations); // Supply the objective-evaluation count to the evaluation operation.
    } // End CloneAndApply after resolving its result or failure path.

    public static HyperHeuristicCandidate Evaluate( // Compute the objective or decision for the state supplied by the caller.
        IHyperHeuristicDomain domain, // Receive the domain through the IHyperHeuristicDomain contract.
        IHyperHeuristicSolution solution, // Use the solution representation supplied by the caller.
        ref int evaluations) // Allow this operation to update the objective-evaluation count in the caller.
    { // Keep the evaluation state and temporary results scoped to this call.
        double objective = // Keep the candidate's scalar objective for the comparison or update below.
            domain.Evaluate(solution); // Compute the objective value using the operation and inputs below.

        if (!double.IsFinite(objective)) // Reject the invalid input or state before the remaining operation can use it.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Hyper-heuristic domain evaluation must return a finite value."); // Supply this fixed value at argument 1 of InvalidOperationException.

        evaluations++; // Advance the objective-evaluation count after accounting for the current item.

        return new HyperHeuristicCandidate( // Package this path's result using HyperHeuristicCandidate.
            solution, // Pass the solution representation to HyperHeuristicCandidate.
            objective); // Pass the objective value to HyperHeuristicCandidate.
    } // Finish this evaluation path before returning control to the caller.

    public static double Key( // Expose the result of key through the double contract.
        double objective, // Use the objective value supplied by the caller.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of Key.
        return sense == OptimizationSense.Minimize // Choose the caller-visible result according to the condition below.
            ? objective // Use this value when the preceding condition holds.
            : -objective; // Use this alternative when the preceding condition fails.
    } // End Key after resolving its result or failure path.

    public static bool Better( // Expose the result of better through the bool contract.
        double left, // Receive the left through the double contract.
        double right, // Receive the right through the double contract.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of Better.
        // Compare the candidates according to the configured objective direction.
        return Key(left, sense) <
               Key(right, sense); // Use this value on the right side of the range comparison.
    } // End Better after resolving its result or failure path.

    public static double SignedImprovement( // Expose the result of signed improvement through the double contract.
        double before, // Receive the before through the double contract.
        double after, // Receive the after through the double contract.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of SignedImprovement.
        return // Return the computed value without retaining local intermediate state.
            Key(before, sense) - // Use this value as the starting value of the difference.
            Key(after, sense); // Subtract this value from the first term.
    } // End SignedImprovement after resolving its result or failure path.

    public static double Improvement( // Expose the result of improvement through the double contract.
        double before, // Receive the before through the double contract.
        double after, // Receive the after through the double contract.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Prepare the local state needed to produce the result of Improvement.
        return Math.Max( // Return the result of the operation configured by the following arguments.
            0.0, // Use this as the first value in the max comparison.
            SignedImprovement( // Compare against this second value before choosing the max.
                before, // Supply before as input 1 to SignedImprovement.
                after, // Supply after as input 2 to SignedImprovement.
                sense)); // Pass the objective direction to SignedImprovement.
    } // End Improvement after resolving its result or failure path.

    public static int RandomHeuristic( // Expose the result of random heuristic through the int contract.
        IHyperHeuristicDomain domain, // Receive the domain through the IHyperHeuristicDomain contract.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the local state needed to produce the result of RandomHeuristic.
        return random.NextInt32( // Return the result of the operation configured by the following arguments.
            domain.Heuristics.Count); // Set the exclusive upper endpoint of the integer draw.
    } // End RandomHeuristic after resolving its result or failure path.

    public static int BestScoreIndex( // Expose the result of best score index through the int contract.
        IReadOnlyList<double> scores, // Receive the scores through the IReadOnlyList<double> contract.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the local state needed to produce the result of BestScoreIndex.
        double best = // Compute the best solution retained so far once for the operations that follow.
            scores.Max(); // Compute the best solution retained so far using the operation and inputs below.

        int[] ties = // Keep the ties local to the operation that uses it below.
            Enumerable.Range(0, scores.Count) // Use the result of ToArray as the ties for subsequent work.
                .Where(index => scores[index] == best) // Keep only entries that satisfy the specified predicate.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        return ties[ // Select the indexed entry using the supplied position.
            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                ties.Length)]; // Set the exclusive upper endpoint of the integer draw.
    } // End BestScoreIndex after resolving its result or failure path.

    public static double FeatureDistance( // Expose the result of feature distance through the double contract.
        IReadOnlyList<double> first, // Receive the first through the IReadOnlyList<double> contract.
        IReadOnlyList<double> second) // Receive the second through the IReadOnlyList<double> contract.
    { // Prepare the local state needed to produce the result of FeatureDistance.
        if (first.Count != second.Count) // Handle the case where the compared values differ.
            return double.PositiveInfinity; // Expose the resulting positive infinity to the caller.

        double total = 0.0; // Initialize the running sum before accumulating contributions.

        for (int i = 0; i < first.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            double delta = // Keep the delta local to the operation that uses it below.
                first[i] - second[i]; // Provide the initial value for the delta.

            total += // Accumulate this contribution in the running sum.
                delta * delta; // Compute the next total from the following expression.
        } // Finish the current indexed update before advancing i.

        return Math.Sqrt(total); // Return the result produced by Sqrt directly to the caller.
    } // End FeatureDistance after resolving its result or failure path.

    public static HyperHeuristicOptimizationResult Result( // Expose the result of result through the HyperHeuristicOptimizationResult contract.
        HyperHeuristicCandidate best, // Use the best solution retained so far supplied by the caller.
        IReadOnlyList<string> trace, // Receive the trace through the IReadOnlyList<string> contract.
        int evaluations, // Use the objective-evaluation count supplied by the caller.
        int iterations, // Use the iteration count supplied by the caller.
        ulong seed) // Use the seed controlling the stochastic sequence supplied by the caller.
    { // Prepare the local state needed to produce the result of Result.
        return new HyperHeuristicOptimizationResult( // Package this path's result using HyperHeuristicOptimizationResult.
            best.Solution, // Read the solution value for HyperHeuristicOptimizationResult.
            best.Objective, // Read the objective value for HyperHeuristicOptimizationResult.
            trace, // Supply trace as input 3 to HyperHeuristicOptimizationResult.
            evaluations, // Pass the objective-evaluation count to HyperHeuristicOptimizationResult.
            iterations, // Pass the iteration count to HyperHeuristicOptimizationResult.
            seed); // Pass the seed controlling the stochastic sequence to HyperHeuristicOptimizationResult.
    } // End Result after resolving its result or failure path.
} // End the scope of the members that make up HyperHeuristicToolkit.
