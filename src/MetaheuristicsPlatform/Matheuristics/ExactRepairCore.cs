using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Matheuristics; // Keep the following types in the MetaheuristicsPlatform.Matheuristics namespace.

/// <summary>Specifies the domain category of a subproblem variable.</summary>
public enum MatheuristicVariableKind // Specifies the domain category of a subproblem variable.
{ // Group the supported values of MatheuristicVariableKind.
    /// <summary>Allows real-valued values within the variable bounds.</summary>
    Continuous = 0, // Allows real-valued values within the variable bounds.
    /// <summary>Restricts the variable to integer values.</summary>
    Integer = 1, // Restricts the variable to integer values.
    /// <summary>Restricts the variable to zero or one.</summary>
    Binary = 2 // Restricts the variable to zero or one.
} // Close the set of named values used by this enumeration.

/// <summary>Specifies the objective used by an exact or relaxation subproblem.</summary>
public enum MatheuristicSolveMode // Specifies the objective used by an exact or relaxation subproblem.
{ // Group the supported values of MatheuristicSolveMode.
    /// <summary>Solves the subproblem using the original objective.</summary>
    OriginalObjective = 0, // Solves the subproblem using the original objective.
    /// <summary>Solves the subproblem using distance to the target.</summary>
    DistanceToTarget = 1, // Solves the subproblem using distance to the target.
    /// <summary>Combines target distance and the original objective using weights.</summary>
    WeightedDistanceAndObjective = 2, // Combines target distance and the original objective using weights.
    /// <summary>Uses proximity to the reference point as the subproblem objective.</summary>
    ProximityToReference = 3 // Uses proximity to the reference point as the subproblem objective.
} // Close the set of named values used by this enumeration.

/// <summary>Stores the lower and upper limits of a matheuristic variable.</summary>
/// <param name="Lower">Lower bound for the variable.</param>
/// <param name="Upper">Upper bound for the variable.</param>
public readonly record struct MatheuristicVariableBound(double Lower, double Upper); // Stores the lower and upper limits of a matheuristic variable.

/// <summary>Stores coordinates and solver information for a matheuristic point.</summary>
public sealed class MatheuristicPoint // Stores coordinates and solver information for a matheuristic point.
{ // Keep the implementation and owned state for MatheuristicPoint within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="values">Coordinate values associated with the point.</param>
    /// <param name="objective">Objective value associated with the solution.</param>
    /// <param name="isIntegerFeasible">Whether the point satisfies the recorded integrality requirement.</param>
    /// <param name="reducedCosts">Reduced costs associated with the point, when available.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public MatheuristicPoint( // Initializes the component with the supplied settings.
        IReadOnlyList<double> values, // Coordinate values associated with the point.
        double objective, // Objective value associated with the solution.
        bool isIntegerFeasible, // Whether the point satisfies the recorded integrality requirement.
        IReadOnlyList<double>? reducedCosts = null) // Reduced costs associated with the point, when available.
    { // Establish the initial state of MatheuristicPoint.
        ArgumentNullException.ThrowIfNull(values); // Require the input values before inspecting dimensions or entries.

        if (!double.IsFinite(objective)) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(objective)); // Stop this path and report the exception instead of returning a partial result.

        Values = values.ToArray(); // Replace the values with the value returned by ToArray.
        Objective = objective; // Set the objective for later work on this path.
        IsIntegerFeasible = isIntegerFeasible; // Set the is integer feasible for later work on this path.
        ReducedCosts = // Set the reduced costs for later work on this path.
            reducedCosts is null // Select the next reduced costs through the condition below.
                ? Array.Empty<double>() // Use this value when the preceding condition holds.
                : reducedCosts.ToArray(); // Use this alternative when the preceding condition fails.
    } // Complete MatheuristicPoint construction after its initialization steps.

    /// <summary>Coordinate values carried by the point or subproblem record.</summary>
    public IReadOnlyList<double> Values { get; } // Coordinate values carried by the point or subproblem record.
    /// <summary>Objective value associated with this entry.</summary>
    public double Objective { get; } // Objective value associated with this entry.
    /// <summary>Whether the point satisfies the domain&apos;s integer feasibility criterion.</summary>
    public bool IsIntegerFeasible { get; } // Whether the point satisfies the domain's integer feasibility criterion.
    /// <summary>Reduced costs reported by the solver, when available.</summary>
    public IReadOnlyList<double> ReducedCosts { get; } // Reduced costs reported by the solver, when available.
} // End the scope of the members that make up MatheuristicPoint.

/// <summary>Describes the domain and restrictions supplied to an exact-repair solve.</summary>
public sealed class ExactRepairRequest // Describes the domain and restrictions supplied to an exact-repair solve.
{ // Keep the implementation and owned state for ExactRepairRequest within this type.
    /// <summary>Mode selected for this component.</summary>
    public MatheuristicSolveMode Mode { get; init; } = MatheuristicSolveMode.OriginalObjective; // Mode selected for this component.
    /// <summary>Values that the exact repair must keep at their specified variable indices.</summary>
    public IReadOnlyDictionary<int, double> FixedValues { get; init; } = new Dictionary<int, double>(); // Values that the exact repair must keep at their specified variable indices.
    /// <summary>Variable-specific bounds applied during exact repair.</summary>
    public IReadOnlyDictionary<int, MatheuristicVariableBound> Bounds { get; init; } = new Dictionary<int, MatheuristicVariableBound>(); // Variable-specific bounds applied during exact repair.
    /// <summary>The optional set of variable indices permitted to be active.</summary>
    public IReadOnlyCollection<int>? AllowedActiveIndices { get; init; } // The optional set of variable indices permitted to be active.
    /// <summary>Target coordinates supplied to the subproblem.</summary>
    public IReadOnlyList<double>? TargetValues { get; init; } // Target coordinates supplied to the subproblem.
    /// <summary>Reference coordinates supplied to the subproblem.</summary>
    public IReadOnlyList<double>? ReferenceValues { get; init; } // Reference coordinates supplied to the subproblem.
    /// <summary>The optional limit on how many coordinates may differ from the reference.</summary>
    public int? HammingRadius { get; init; } // The optional limit on how many coordinates may differ from the reference.
    /// <summary>The optional upper limit on the distance used to constrain the repair neighborhood.</summary>
    public double? DistanceLimit { get; init; } // The optional upper limit on the distance used to constrain the repair neighborhood.
    /// <summary>Objective threshold supplied to the subproblem.</summary>
    public double? ObjectiveCutoff { get; init; } // Objective threshold supplied to the subproblem.
    /// <summary>Weight of the original objective in the subproblem objective.</summary>
    public double OriginalObjectiveWeight { get; init; } // Weight of the original objective in the subproblem objective.
    /// <summary>Node limit supplied to the exact subproblem solve.</summary>
    public int NodeLimit { get; init; } = 1000; // Node limit supplied to the exact subproblem solve.
} // End the scope of the members that make up ExactRepairRequest.

/// <summary>Records the outcome of an exact or relaxation solve.</summary>
public sealed class MatheuristicSolveResult // Records the outcome of an exact or relaxation solve.
{ // Keep the implementation and owned state for MatheuristicSolveResult within this type.
    private MatheuristicSolveResult(bool hasSolution, MatheuristicPoint? point, int exploredNodes) // Initialize a MatheuristicSolveResult with the state supplied by its caller.
    { // Establish the initial state of MatheuristicSolveResult.
        HasSolution = hasSolution; // Set the has solution for later work on this path.
        Point = point; // Set the point for later work on this path.
        ExploredNodes = exploredNodes; // Set the explored nodes for later work on this path.
    } // Complete MatheuristicSolveResult construction after its initialization steps.

    /// <summary>Whether the solve returned a feasible point.</summary>
    public bool HasSolution { get; } // Whether the solve returned a feasible point.
    /// <summary>The point returned by the solver, if one was found.</summary>
    public MatheuristicPoint? Point { get; } // The point returned by the solver, if one was found.
    /// <summary>The number of search nodes explored by the exact solver.</summary>
    public int ExploredNodes { get; } // The number of search nodes explored by the exact solver.

    /// <summary>Builds an exact-repair outcome without a feasible point.</summary>
    /// <param name="exploredNodes">The number of explored solver nodes associated with the outcome.</param>
    /// <returns>The unsuccessful solve result with its search effort.</returns>
    public static MatheuristicSolveResult NoSolution(int exploredNodes = 0) => // Builds an exact-repair outcome without a feasible point.
        new(false, null, exploredNodes); // Produce the result of NoSolution from this expression.

    /// <summary>Builds an exact-repair outcome with a feasible point.</summary>
    /// <param name="point">The feasible point obtained by the solver.</param>
    /// <param name="exploredNodes">The number of explored solver nodes associated with the outcome.</param>
    /// <returns>The successful solve result with its search effort.</returns>
    public static MatheuristicSolveResult FromPoint(MatheuristicPoint point, int exploredNodes = 0) // Builds an exact-repair outcome with a feasible point.
    { // Prepare the local state needed to produce the result of FromPoint.
        ArgumentNullException.ThrowIfNull(point); // Apply the ThrowIfNull guard before using the current inputs.
        return new MatheuristicSolveResult(true, point, exploredNodes); // Package this path's result using MatheuristicSolveResult.
    } // End FromPoint after resolving its result or failure path.
} // End the scope of the members that make up MatheuristicSolveResult.

/// <summary>Supplies problem data and solver operations needed by an exact-repair matheuristic.</summary>
public interface IExactRepairMatheuristicDomain // Supplies problem data and solver operations needed by an exact-repair matheuristic.
{ // Keep the implementation and owned state for IExactRepairMatheuristicDomain within this type.
    /// <summary>Direction in which objective values are compared.</summary>
    OptimizationSense Sense { get; } // Direction in which objective values are compared.
    /// <summary>Domain classification of the problem variables.</summary>
    IReadOnlyList<MatheuristicVariableKind> VariableKinds { get; } // Domain classification of the problem variables.

    /// <summary>Creates the domain&apos;s initial candidate.</summary>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The initial candidate.</returns>
    MatheuristicPoint CreateInitial(IRandomSource random); // Creates the domain's initial candidate.

    /// <summary>Evaluates the problem point at the supplied variable values.</summary>
    /// <param name="values">The problem variables in their declared order.</param>
    /// <returns>The evaluated point with its objective and feasibility data.</returns>
    double Evaluate(IReadOnlyList<double> values); // Evaluates the problem point at the supplied variable values.

    /// <summary>Checks whether the supplied coordinates satisfy the problem&apos;s integrality requirements.</summary>
    /// <param name="values">Coordinate values to check against the domain.</param>
    /// <returns>True when the integer feasibility check passes.</returns>
    bool IsIntegerFeasible(IReadOnlyList<double> values); // Checks whether the supplied coordinates satisfy the problem's integrality requirements.

    /// <summary>Submits a relaxation request to the configured solver.</summary>
    /// <param name="request">Subproblem request supplied to the solver.</param>
    /// <param name="cancellationToken">Token the operation may observe for cancellation.</param>
    /// <returns>The outcome of the relaxation solve.</returns>
    MatheuristicSolveResult SolveRelaxation( // Submits a relaxation request to the configured solver.
        ExactRepairRequest request, // Subproblem request supplied to the solver.
        CancellationToken cancellationToken); // Token the operation may observe for cancellation.

    /// <summary>Submits an exact subproblem request to the configured solver.</summary>
    /// <param name="request">Subproblem request supplied to the solver.</param>
    /// <param name="cancellationToken">Token the operation may observe for cancellation.</param>
    /// <returns>The outcome of the exact solve.</returns>
    MatheuristicSolveResult SolveExact( // Submits an exact subproblem request to the configured solver.
        ExactRepairRequest request, // Subproblem request supplied to the solver.
        CancellationToken cancellationToken); // Token the operation may observe for cancellation.
} // End the scope of the members that make up IExactRepairMatheuristicDomain.

/// <summary>Stores the selected solution and solve trace from an exact-repair run.</summary>
public sealed class MatheuristicOptimizationResult // Stores the selected solution and solve trace from an exact-repair run.
{ // Keep the implementation and owned state for MatheuristicOptimizationResult within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="best">Best point recorded for the optimization run.</param>
    /// <param name="exactRepairTrace">Trace of solver-assisted repair operations.</param>
    /// <param name="exactSolves">Number of exact subproblem solves.</param>
    /// <param name="relaxationSolves">Number of relaxation solves.</param>
    /// <param name="iterations">Number of completed iterations recorded by the run.</param>
    /// <param name="seed">Random seed recorded for the run.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public MatheuristicOptimizationResult( // Initializes the component with the supplied settings.
        MatheuristicPoint best, // Best point recorded for the optimization run.
        IReadOnlyList<string> exactRepairTrace, // Trace of solver-assisted repair operations.
        int exactSolves, // Number of exact subproblem solves.
        int relaxationSolves, // Number of relaxation solves.
        int iterations, // Number of completed iterations recorded by the run.
        ulong seed) // Random seed recorded for the run.
    { // Establish the initial state of MatheuristicOptimizationResult.
        ArgumentNullException.ThrowIfNull(best); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(exactRepairTrace); // Apply the ThrowIfNull guard before using the current inputs.

        Best = // Set the best for later work on this path.
            new MatheuristicPoint( // Use this value for the best update.
                best.Values, // Read the values value for MatheuristicPoint.
                best.Objective, // Read the objective value for MatheuristicPoint.
                best.IsIntegerFeasible, // Read the is integer feasible value for MatheuristicPoint.
                best.ReducedCosts); // Read the reduced costs value for MatheuristicPoint.

        ExactRepairTrace = exactRepairTrace.ToArray(); // Replace the exact repair trace with the value returned by ToArray.
        ExactSolves = exactSolves; // Set the exact solves for later work on this path.
        RelaxationSolves = relaxationSolves; // Set the relaxation solves for later work on this path.
        Iterations = iterations; // Set the iterations for later work on this path.
        Seed = seed; // Set the seed for later work on this path.
    } // Complete MatheuristicOptimizationResult construction after its initialization steps.

    /// <summary>Best point recorded for the run.</summary>
    public MatheuristicPoint Best { get; } // Best point recorded for the run.
    /// <summary>The objective of the best point retained by the run.</summary>
    public double BestObjective => Best.Objective; // The objective of the best point retained by the run.
    /// <summary>The recorded sequence of exact-repair events.</summary>
    public IReadOnlyList<string> ExactRepairTrace { get; } // The recorded sequence of exact-repair events.
    /// <summary>The number of exact solve attempts recorded in the run.</summary>
    public int ExactSolves { get; } // The number of exact solve attempts recorded in the run.
    /// <summary>Number of relaxation solves recorded by the run.</summary>
    public int RelaxationSolves { get; } // Number of relaxation solves recorded by the run.
    /// <summary>Number of iterations recorded by the run.</summary>
    public int Iterations { get; } // Number of iterations recorded by the run.
    /// <summary>Random seed recorded for the run.</summary>
    public ulong Seed { get; } // Random seed recorded for the run.
} // End the scope of the members that make up MatheuristicOptimizationResult.

/// <summary>Defines the execution contract for an optimizer that uses exact repair.</summary>
/// <typeparam name="TParameters">Algorithm-specific settings used by the optimizer.</typeparam>
public interface IExactRepairMatheuristicOptimizer<in TParameters> // Define the contract that implementations of IExactRepairMatheuristicOptimizer must supply.
    where TParameters : IMetaheuristicParameters // Require TParameters to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for IExactRepairMatheuristicOptimizer within this type.
    /// <summary>Runs the optimizer for the supplied problem or domain.</summary>
    /// <param name="domain">Domain that supplies problem data and the exact repair backend.</param>
    /// <param name="parameters">Algorithm-specific settings for this run.</param>
    /// <param name="options">Optional common run settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token used to observe cancellation during the run.</param>
    /// <returns>The result, including the outcome recorded by the implementation.</returns>
    MatheuristicOptimizationResult Optimize( // Runs the optimizer for the supplied problem or domain.
        IExactRepairMatheuristicDomain domain, // Domain that supplies problem data and the exact repair backend.
        TParameters parameters, // Algorithm-specific settings for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default); // Token used to observe cancellation during the run.
} // End the scope of the members that make up IExactRepairMatheuristicOptimizer.

internal static class ExactRepairToolkit // Keep the state and operations for ExactRepairToolkit together.
{ // Keep the implementation and owned state for ExactRepairToolkit within this type.
    public static IRandomSource CreateRandom(OptimizationOptions? options, out ulong seed) // Construct the random consumed by the caller.
    { // Prepare the inputs and configuration assembled by CreateRandom.
        options ??= new OptimizationOptions(); // Store the updated value for later work in this operation.
        options.Validate(); // Check the preconditions enforced by Validate before continuing.
        seed = options.Seed; // Update the seed controlling the stochastic sequence for the current search step.
        return options.RandomSourceFactory.Create(seed); // Return the result produced by Create directly to the caller.
    } // Finish construction before returning the requested component or value.

    public static void ValidateDomain(IExactRepairMatheuristicDomain domain) // Check the supplied state or options before letting downstream operations use them.
    { // Check the preconditions handled by ValidateDomain.
        ArgumentNullException.ThrowIfNull(domain); // Require a domain before obtaining its objective, operators, or representation.
        ArgumentNullException.ThrowIfNull(domain.VariableKinds); // Apply the ThrowIfNull guard before using the current inputs.

        if (domain.VariableKinds.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "An exact-repair matheuristic domain requires at least one variable.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(domain)); // Use the value computed by nameof as an input to ArgumentException.
    } // Return normally once the applicable validation checks have passed.

    public static MatheuristicPoint Initialize( // Expose the result of initialize through the MatheuristicPoint contract.
        IExactRepairMatheuristicDomain domain, // Receive the domain through the IExactRepairMatheuristicDomain contract.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the state consumed by the first search update.
        MatheuristicPoint initial = domain.CreateInitial(random); // Keep the initial local to the operation that uses it below.
        ValidatePoint(domain, initial, requireIntegerFeasible: true); // Check the preconditions enforced by ValidatePoint before continuing.
        return initial; // Pass the resulting initial back to the caller.
    } // End initialization after setting up the initial search state.

    public static MatheuristicSolveResult SolveRelaxation( // Expose the result of solve relaxation through the MatheuristicSolveResult contract.
        IExactRepairMatheuristicDomain domain, // Receive the domain through the IExactRepairMatheuristicDomain contract.
        ExactRepairRequest request, // Receive the subproblem objective and restrictions imposed by the caller.
        CancellationToken cancellationToken, // Receive the cancellation signal owned by the caller.
        ref int relaxationSolves) // Receive the relaxation solves through the int contract.
    { // Prepare the local state needed to produce the result of SolveRelaxation.
        cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
        ValidateRequest(domain, request); // Check the preconditions enforced by ValidateRequest before continuing.

        MatheuristicSolveResult result = // Keep the result local to the operation that uses it below.
            domain.SolveRelaxation(request, cancellationToken); // Use the result of SolveRelaxation as the result for subsequent work.

        relaxationSolves++; // Advance the relaxation solves after processing the current value.

        if (result.HasSolution) // Use the completed condition to select whether this branch may proceed.
        { // Keep the work that depends on this condition within the guarded path.
            if (result.Point is null) // Reject the invalid input or state before the remaining operation can use it.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Relaxation solver reported a solution without a point."); // Supply this fixed value at argument 1 of InvalidOperationException.

            ValidatePoint(domain, result.Point, requireIntegerFeasible: false); // Check the preconditions enforced by ValidatePoint before continuing.

            if (result.Point.ReducedCosts.Count != 0 && // Reject the invalid input or state before the remaining operation can use it.
                result.Point.ReducedCosts.Count != domain.VariableKinds.Count) // Require this additional predicate before entering the guarded branch.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Relaxation reduced costs must be empty or match the variable count."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Rejoin the enclosing operation after handling this condition.

        return result; // Pass the resulting result back to the caller.
    } // End SolveRelaxation after resolving its result or failure path.

    public static MatheuristicSolveResult SolveExact( // Expose the result of solve exact through the MatheuristicSolveResult contract.
        IExactRepairMatheuristicDomain domain, // Receive the domain through the IExactRepairMatheuristicDomain contract.
        ExactRepairRequest request, // Receive the subproblem objective and restrictions imposed by the caller.
        CancellationToken cancellationToken, // Receive the cancellation signal owned by the caller.
        ref int exactSolves) // Receive the exact solves through the int contract.
    { // Prepare the local state needed to produce the result of SolveExact.
        cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
        ValidateRequest(domain, request); // Check the preconditions enforced by ValidateRequest before continuing.

        MatheuristicSolveResult result = // Keep the result local to the operation that uses it below.
            domain.SolveExact(request, cancellationToken); // Use the result of SolveExact as the result for subsequent work.

        exactSolves++; // Advance the exact solves after processing the current value.

        if (result.HasSolution) // Use the completed condition to select whether this branch may proceed.
        { // Keep the work that depends on this condition within the guarded path.
            if (result.Point is null) // Reject the invalid input or state before the remaining operation can use it.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Exact solver reported a solution without a point."); // Supply this fixed value at argument 1 of InvalidOperationException.

            ValidatePoint(domain, result.Point, requireIntegerFeasible: true); // Check the preconditions enforced by ValidatePoint before continuing.
        } // Rejoin the enclosing operation after handling this condition.

        return result; // Pass the resulting result back to the caller.
    } // End SolveExact after resolving its result or failure path.

    public static MatheuristicPoint RoundRelaxation( // Expose the result of round relaxation through the MatheuristicPoint contract.
        IExactRepairMatheuristicDomain domain, // Receive the domain through the IExactRepairMatheuristicDomain contract.
        MatheuristicPoint relaxation) // Receive the relaxation through the MatheuristicPoint contract.
    { // Prepare the local state needed to produce the result of RoundRelaxation.
        double[] values = relaxation.Values.ToArray(); // Compute the coordinate values once for the operations that follow.

        for (int index = 0; index < values.Length; index++) // Visit each element of values in index order.
        { // Process the current item selected by the index index.
            switch (domain.VariableKinds[index]) // Select the case or result associated with the current selector value.
            { // Dispatch the work using the requested mode or representation.
                case MatheuristicVariableKind.Binary: // Select this branch when the selector matches the specified value.
                    values[index] = values[index] >= 0.5 ? 1.0 : 0.0; // Write the indexed entry from the coordinate values into its indexed slot.
                    break; // Leave this selector case before resuming the surrounding operation.

                case MatheuristicVariableKind.Integer: // Select this branch when the selector matches the specified value.
                    values[index] = // Write the indexed entry from the coordinate values into its indexed slot.
                        Math.Round(values[index], MidpointRounding.AwayFromZero); // Use the result of Round to refresh the selected buffer entry.
                    break; // Leave this selector case before resuming the surrounding operation.
            } // Rejoin the common path after the selected case finishes.
        } // Finish the current indexed update before advancing index.

        double objective = domain.Evaluate(values); // Compute the objective value once for the operations that follow.

        if (!double.IsFinite(objective)) // Reject the invalid input or state before the remaining operation can use it.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Rounded objective must be finite."); // Supply this fixed value at argument 1 of InvalidOperationException.

        return new MatheuristicPoint( // Package this path's result using MatheuristicPoint.
            values, // Pass the coordinate values to MatheuristicPoint.
            objective, // Pass the objective value to MatheuristicPoint.
            domain.IsIntegerFeasible(values)); // Use the value computed by IsIntegerFeasible as an input to MatheuristicPoint.
    } // End RoundRelaxation after resolving its result or failure path.

    public static bool Better( // Expose the result of better through the bool contract.
        MatheuristicPoint candidate, // Use the candidate solution supplied by the caller.
        MatheuristicPoint incumbent, // Use the incumbent solution supplied by the caller.
        OptimizationSense sense) => // Interpret objective comparisons using the caller's direction.
        sense == OptimizationSense.Minimize // Produce the result of Better from this expression.
            ? candidate.Objective < incumbent.Objective // Use this value when the preceding condition holds.
            : candidate.Objective > incumbent.Objective; // Use this alternative when the preceding condition fails.

    public static double ImprovementCutoff( // Expose the result of improvement cutoff through the double contract.
        MatheuristicPoint incumbent, // Use the incumbent solution supplied by the caller.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double amount) => // Receive the amount through the double contract.
        sense == OptimizationSense.Minimize // Produce the result of ImprovementCutoff from this expression.
            ? incumbent.Objective - amount // Use this value when the preceding condition holds.
            : incumbent.Objective + amount; // Use this alternative when the preceding condition fails.

    public static double AbsoluteDistance( // Expose the result of absolute distance through the double contract.
        IReadOnlyList<double> first, // Receive the first through the IReadOnlyList<double> contract.
        IReadOnlyList<double> second) // Receive the second through the IReadOnlyList<double> contract.
    { // Prepare the local state needed to produce the result of AbsoluteDistance.
        if (first.Count != second.Count) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Distance vectors must have the same dimension."); // Supply this fixed value at argument 1 of ArgumentException.

        double distance = 0.0; // Initialize the computed distance before accumulating contributions.

        for (int index = 0; index < first.Count; index++) // Pair coordinates by index while comparing the two inputs.
            distance += Math.Abs(first[index] - second[index]); // Accumulate this contribution in the computed distance.

        return distance; // Return the distance after accumulating the contributions from the compared inputs.
    } // End AbsoluteDistance after resolving its result or failure path.

    public static int HammingDistance( // Expose the result of hamming distance through the int contract.
        IReadOnlyList<double> first, // Receive the first through the IReadOnlyList<double> contract.
        IReadOnlyList<double> second, // Receive the second through the IReadOnlyList<double> contract.
        IReadOnlyList<MatheuristicVariableKind> kinds) // Receive the kinds through the IReadOnlyList<MatheuristicVariableKind> contract.
    { // Prepare the local state needed to produce the result of HammingDistance.
        if (first.Count != second.Count || // Reject the invalid input or state before the remaining operation can use it.
            first.Count != kinds.Count) // Allow this final alternative to satisfy the branch condition.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Hamming vectors and variable kinds must have the same dimension."); // Supply this fixed value at argument 1 of ArgumentException.

        int distance = 0; // Initialize the computed distance before accumulating contributions.

        for (int index = 0; index < first.Count; index++) // Pair coordinates by index while comparing the two inputs.
        { // Process the current item selected by the index index.
            if (kinds[index] != MatheuristicVariableKind.Binary) // Handle the case where the compared values differ.
                continue; // Leave this entry out of the remaining work for the current pass.

            if ((first[index] >= 0.5) != (second[index] >= 0.5)) // Handle the case where the compared values differ.
                distance++; // Advance the computed distance after accounting for the current item.
        } // Finish the current indexed update before advancing index.

        return distance; // Return the distance after accumulating the contributions from the compared inputs.
    } // End HammingDistance after resolving its result or failure path.

    public static int[] BinaryIndices(IExactRepairMatheuristicDomain domain) => // Expose the result of binary indices through the int[] contract.
        Enumerable.Range(0, domain.VariableKinds.Count) // Produce the result of BinaryIndices from this expression.
            .Where(index => domain.VariableKinds[index] == MatheuristicVariableKind.Binary) // Keep only entries that satisfy the specified predicate.
            .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

    public static int[] ActiveBinaryIndices( // Expose the result of active binary indices through the int[] contract.
        IExactRepairMatheuristicDomain domain, // Receive the domain through the IExactRepairMatheuristicDomain contract.
        MatheuristicPoint point) => // Receive the point through the MatheuristicPoint contract.
        BinaryIndices(domain) // Produce the result of ActiveBinaryIndices from this expression.
            .Where(index => point.Values[index] >= 0.5) // Keep only entries that satisfy the specified predicate.
            .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

    public static MatheuristicOptimizationResult Result( // Expose the result of result through the MatheuristicOptimizationResult contract.
        MatheuristicPoint best, // Use the best solution retained so far supplied by the caller.
        IReadOnlyList<string> trace, // Receive the trace through the IReadOnlyList<string> contract.
        int exactSolves, // Receive the exact solves through the int contract.
        int relaxationSolves, // Receive the relaxation solves through the int contract.
        int iterations, // Use the iteration count supplied by the caller.
        ulong seed) => // Use the seed controlling the stochastic sequence supplied by the caller.
        new( // Assemble the target-typed result using the ordered inputs below.
            best, // Initialize the constructed value using the best solution retained so far.
            trace, // Supply trace as input 2 to the enclosing constructor.
            exactSolves, // Supply exactSolves as input 3 to the enclosing constructor.
            relaxationSolves, // Supply relaxationSolves as input 4 to the enclosing constructor.
            iterations, // Initialize the constructed value using the iteration count.
            seed); // Initialize the constructed value using the seed controlling the stochastic sequence.

    private static void ValidatePoint( // Check the supplied state or options before letting downstream operations use them.
        IExactRepairMatheuristicDomain domain, // Receive the domain through the IExactRepairMatheuristicDomain contract.
        MatheuristicPoint point, // Receive the point through the MatheuristicPoint contract.
        bool requireIntegerFeasible) // Receive the require integer feasible through the bool contract.
    { // Check the preconditions handled by ValidatePoint.
        ArgumentNullException.ThrowIfNull(point); // Apply the ThrowIfNull guard before using the current inputs.

        if (point.Values.Count != domain.VariableKinds.Count) // Reject the invalid input or state before the remaining operation can use it.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Matheuristic point dimension does not match the domain variable count."); // Supply this fixed value at argument 1 of InvalidOperationException.

        if (!double.IsFinite(point.Objective)) // Reject the invalid input or state before the remaining operation can use it.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Matheuristic point objective must be finite."); // Supply this fixed value at argument 1 of InvalidOperationException.

        if (requireIntegerFeasible && // Reject the invalid input or state before the remaining operation can use it.
            (!point.IsIntegerFeasible || // Require this additional condition before taking the guarded path.
             !domain.IsIntegerFeasible(point.Values))) // Allow this alternative condition to satisfy the check.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Exact-repair point must be integer feasible."); // Supply this fixed value at argument 1 of InvalidOperationException.
    } // Return normally once the applicable validation checks have passed.

    private static void ValidateRequest( // Check the supplied state or options before letting downstream operations use them.
        IExactRepairMatheuristicDomain domain, // Receive the domain through the IExactRepairMatheuristicDomain contract.
        ExactRepairRequest request) // Receive the subproblem objective and restrictions imposed by the caller.
    { // Check the preconditions handled by ValidateRequest.
        ArgumentNullException.ThrowIfNull(request); // Apply the ThrowIfNull guard before using the current inputs.

        if (request.NodeLimit <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(request.NodeLimit)); // Stop this path and report the exception instead of returning a partial result.

        if (!double.IsFinite(request.OriginalObjectiveWeight) || // Reject the invalid input or state before the remaining operation can use it.
            request.OriginalObjectiveWeight < 0.0 || // Allow this condition as an alternative to the preceding predicate.
            request.OriginalObjectiveWeight > 1.0) // Allow this final alternative to satisfy the branch condition.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(request.OriginalObjectiveWeight)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.

        if (request.TargetValues is not null && // Reject the invalid input or state before the remaining operation can use it.
            request.TargetValues.Count != domain.VariableKinds.Count) // Require this additional predicate before entering the guarded branch.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Target vector dimension mismatch.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(request)); // Use the value computed by nameof as an input to ArgumentException.

        if (request.ReferenceValues is not null && // Reject the invalid input or state before the remaining operation can use it.
            request.ReferenceValues.Count != domain.VariableKinds.Count) // Require this additional predicate before entering the guarded branch.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Reference vector dimension mismatch.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(request)); // Use the value computed by nameof as an input to ArgumentException.

        foreach (KeyValuePair<int, double> fixedValue in request.FixedValues) // Process each fixed value from the supplied sequence.
        { // Handle the current fixedValue from the input sequence.
            if (fixedValue.Key < 0 || // Reject the invalid input or state before the remaining operation can use it.
                fixedValue.Key >= domain.VariableKinds.Count || // Allow this condition as an alternative to the preceding predicate.
                !double.IsFinite(fixedValue.Value)) // Allow this alternative condition to satisfy the check.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Invalid exact-repair fixing.", // Supply this fixed value at argument 1 of ArgumentException.
                    nameof(request)); // Use the value computed by nameof as an input to ArgumentException.
        } // Finish the current fixedValue before advancing the sequence.

        foreach (KeyValuePair<int, MatheuristicVariableBound> bound in request.Bounds) // Process each bound from the supplied sequence.
        { // Handle the current bound from the input sequence.
            if (bound.Key < 0 || // Reject the invalid input or state before the remaining operation can use it.
                bound.Key >= domain.VariableKinds.Count || // Allow this condition as an alternative to the preceding predicate.
                !double.IsFinite(bound.Value.Lower) || // Allow this alternative condition to satisfy the check.
                !double.IsFinite(bound.Value.Upper) || // Allow this alternative condition to satisfy the check.
                bound.Value.Lower > bound.Value.Upper) // Allow this final alternative to satisfy the branch condition.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    "Invalid exact-repair variable bound.", // Supply this fixed value at argument 1 of ArgumentException.
                    nameof(request)); // Use the value computed by nameof as an input to ArgumentException.
        } // Finish the current bound before advancing the sequence.

        if (request.AllowedActiveIndices is not null) // Use the permitted set of active coordinates only when available.
        { // Use the optional input only after verifying that it was supplied.
            foreach (int index in request.AllowedActiveIndices) // Process each index from the supplied sequence.
            { // Handle the current index from the input sequence.
                if (index < 0 || index >= domain.VariableKinds.Count) // Reject the invalid input or state before the remaining operation can use it.
                    throw new ArgumentException( // Fail before using arguments that violate the input contract.
                        "Invalid allowed-active variable index.", // Supply this fixed value at argument 1 of ArgumentException.
                        nameof(request)); // Use the value computed by nameof as an input to ArgumentException.
            } // Finish the current index before advancing the sequence.
        } // Rejoin the common path after processing the available optional input.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up ExactRepairToolkit.
