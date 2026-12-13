using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.

namespace MetaheuristicsPlatform.Constraints; // Keep the following types in the MetaheuristicsPlatform.Constraints namespace.

/// <summary>Evaluates the scalar objective of a constrained continuous candidate.</summary>
/// <param name="solution">Solution passed to the operation.</param>
/// <returns>The scalar objective of the candidate.</returns>
public delegate double ContinuousConstrainedObjective(ReadOnlySpan<double> solution); // Evaluates the scalar objective of a constrained continuous candidate.
/// <summary>Writes constraint values for a continuous candidate.</summary>
/// <param name="solution">Solution passed to the operation.</param>
/// <param name="inequalities">Caller-owned buffer receiving inequality constraint values.</param>
/// <param name="equalities">Caller-owned buffer receiving equality constraint values.</param>
public delegate void ContinuousConstraintEvaluator(ReadOnlySpan<double> solution, Span<double> inequalities, Span<double> equalities); // Writes constraint values for a continuous candidate.

/// <summary>Provides the bounded domain, objective, and constraint evaluation contract for continuous constrained search.</summary>
public interface IContinuousConstrainedOptimizationProblem // Provides the bounded domain, objective, and constraint evaluation contract for continuous constrained search.
{ // Keep the implementation and owned state for IContinuousConstrainedOptimizationProblem within this type.
    /// <summary>Domain and coordinate dimensions of the problem.</summary>
    IBoundedContinuousSearchSpace SearchSpace { get; } // Domain and coordinate dimensions of the problem.
    /// <summary>Direction in which objective values are compared.</summary>
    OptimizationSense Sense { get; } // Direction in which objective values are compared.
    /// <summary>Number of inequality constraint values supplied by the problem.</summary>
    int InequalityCount { get; } // Number of inequality constraint values supplied by the problem.
    /// <summary>Number of equality constraint values supplied by the problem.</summary>
    int EqualityCount { get; } // Number of equality constraint values supplied by the problem.
    /// <summary>Tolerance used to decide equality-constraint feasibility.</summary>
    double EqualityTolerance { get; } // Tolerance used to decide equality-constraint feasibility.
    /// <summary>Evaluates the objective for one candidate solution.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <returns>The objective value of the candidate.</returns>
    double EvaluateObjective(ReadOnlySpan<double> solution); // Evaluates the objective for one candidate solution.
    /// <summary>Evaluates constraint values for a candidate into caller-supplied buffers.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="inequalities">Caller-owned buffer receiving inequality constraint values.</param>
    /// <param name="equalities">Caller-owned buffer receiving equality constraint values.</param>
    void EvaluateConstraints(ReadOnlySpan<double> solution, Span<double> inequalities, Span<double> equalities); // Evaluates constraint values for a candidate into caller-supplied buffers.
} // End the scope of the members that make up IContinuousConstrainedOptimizationProblem.

/// <summary>Wraps continuous objective and constraint callbacks in the platform&apos;s constrained problem contract.</summary>
public sealed class ContinuousConstrainedOptimizationProblem : IContinuousConstrainedOptimizationProblem // Provide the IContinuousConstrainedOptimizationProblem contract through ContinuousConstrainedOptimizationProblem.
{ // Keep the implementation and owned state for ContinuousConstrainedOptimizationProblem within this type.
    private readonly ContinuousConstrainedObjective _objective; // Keep the objective as state owned by this type.
    private readonly ContinuousConstraintEvaluator _constraints; // Keep the constraints as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="searchSpace">Bounds and dimensionality of the continuous decision space.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="inequalityCount">Number of inequality constraint values supplied by the problem.</param>
    /// <param name="equalityCount">Number of equality constraint values supplied by the problem.</param>
    /// <param name="objective">Callback that evaluates the scalar objective.</param>
    /// <param name="constraints">Callback that writes inequality and equality values.</param>
    /// <param name="equalityTolerance">Tolerance used to decide equality-constraint feasibility.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public ContinuousConstrainedOptimizationProblem( // Initializes the component with the supplied settings.
        IBoundedContinuousSearchSpace searchSpace, // Bounds and dimensionality of the continuous decision space.
        OptimizationSense sense, // Direction in which objective values are compared.
        int inequalityCount, // Number of inequality constraint values supplied by the problem.
        int equalityCount, // Number of equality constraint values supplied by the problem.
        ContinuousConstrainedObjective objective, // Callback that evaluates the scalar objective.
        ContinuousConstraintEvaluator constraints, // Callback that writes inequality and equality values.
        double equalityTolerance = 1e-6) // Tolerance used to decide equality-constraint feasibility.
    { // Establish the initial state of ContinuousConstrainedOptimizationProblem.
        ArgumentNullException.ThrowIfNull(searchSpace); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(objective); // Require the delegate that evaluates candidate quality.
        ArgumentNullException.ThrowIfNull(constraints); // Apply the ThrowIfNull guard before using the current inputs.
        if (inequalityCount < 0) throw new ArgumentOutOfRangeException(nameof(inequalityCount)); // Reject the invalid input or state before the remaining operation can use it.
        if (equalityCount < 0) throw new ArgumentOutOfRangeException(nameof(equalityCount)); // Reject the invalid input or state before the remaining operation can use it.
        if (inequalityCount + equalityCount == 0) throw new ArgumentException("At least one constraint is required."); // Reject the invalid input or state before the remaining operation can use it.
        if (!double.IsFinite(equalityTolerance) || equalityTolerance < 0.0) throw new ArgumentOutOfRangeException(nameof(equalityTolerance)); // Reject the invalid input or state before the remaining operation can use it.
        SearchSpace = searchSpace; // Set the search space for later work on this path.
        Sense = sense; // Set the sense for later work on this path.
        InequalityCount = inequalityCount; // Set the inequality count for later work on this path.
        EqualityCount = equalityCount; // Set the equality count for later work on this path.
        EqualityTolerance = equalityTolerance; // Set the equality tolerance for later work on this path.
        _objective = objective; // Update the objective value for the current search step.
        _constraints = constraints; // Set the constraints for later work on this path.
    } // Complete ContinuousConstrainedOptimizationProblem construction after its initialization steps.

    /// <summary>Domain and coordinate dimensions of the problem.</summary>
    public IBoundedContinuousSearchSpace SearchSpace { get; } // Domain and coordinate dimensions of the problem.
    /// <summary>Direction in which objective values are compared.</summary>
    public OptimizationSense Sense { get; } // Direction in which objective values are compared.
    /// <summary>Number of inequality constraint values supplied by the problem.</summary>
    public int InequalityCount { get; } // Number of inequality constraint values supplied by the problem.
    /// <summary>Number of equality constraint values supplied by the problem.</summary>
    public int EqualityCount { get; } // Number of equality constraint values supplied by the problem.
    /// <summary>Tolerance used to decide equality-constraint feasibility.</summary>
    public double EqualityTolerance { get; } // Tolerance used to decide equality-constraint feasibility.

    /// <summary>Evaluates the objective for one candidate solution.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <returns>The objective value of the candidate.</returns>
    public double EvaluateObjective(ReadOnlySpan<double> solution) // Evaluates the objective for one candidate solution.
    { // Keep the evaluation state and temporary results scoped to this call.
        RequireDimension(solution); // Enforce the constraint checked by RequireDimension before using the value below.
        double value = _objective(solution); // Keep the value local to the operation that uses it below.
        if (!double.IsFinite(value)) throw new InvalidOperationException("Objective evaluation must be finite."); // Reject the invalid input or state before the remaining operation can use it.
        return value; // Pass the resulting value back to the caller.
    } // Finish this evaluation path before returning control to the caller.

    /// <summary>Evaluates constraint values for a candidate into caller-supplied buffers.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="inequalities">Caller-owned buffer receiving inequality constraint values.</param>
    /// <param name="equalities">Caller-owned buffer receiving equality constraint values.</param>
    public void EvaluateConstraints(ReadOnlySpan<double> solution, Span<double> inequalities, Span<double> equalities) // Evaluates constraint values for a candidate into caller-supplied buffers.
    { // Keep the evaluation state and temporary results scoped to this call.
        RequireDimension(solution); // Enforce the constraint checked by RequireDimension before using the value below.
        if (inequalities.Length != InequalityCount || equalities.Length != EqualityCount) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException("Constraint vector dimensions do not match the problem."); // Stop this path and report the exception instead of returning a partial result.
        _constraints(solution, inequalities, equalities); // Perform the constraints operation before continuing with this path.
        for (int i = 0; i < inequalities.Length; i++) if (!double.IsFinite(inequalities[i])) throw new InvalidOperationException("Inequality evaluation must be finite."); // Process the indexed range using i to select the current entry.
        for (int i = 0; i < equalities.Length; i++) if (!double.IsFinite(equalities[i])) throw new InvalidOperationException("Equality evaluation must be finite."); // Process the indexed range using i to select the current entry.
    } // Finish this evaluation path before returning control to the caller.

    private void RequireDimension(ReadOnlySpan<double> solution) // Perform require dimension using the supplied inputs.
    { // Limit intermediate state for RequireDimension to the current operation.
        if (solution.Length != SearchSpace.Dimension) throw new ArgumentException("Solution dimension does not match the search space.", nameof(solution)); // Reject the invalid input or state before the remaining operation can use it.
    } // Return control to the caller after RequireDimension completes.
} // End the scope of the members that make up ContinuousConstrainedOptimizationProblem.

/// <summary>Stores evaluated constraints and the resulting feasibility information.</summary>
public sealed class ConstraintEvaluation // Stores evaluated constraints and the resulting feasibility information.
{ // Keep the implementation and owned state for ConstraintEvaluation within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="inequalities">Values recorded for the inequality constraints.</param>
    /// <param name="equalities">Values recorded for the equality constraints.</param>
    /// <param name="equalityTolerance">Tolerance used to decide equality-constraint feasibility.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public ConstraintEvaluation(double[] inequalities, double[] equalities, double equalityTolerance) // Initializes the component with the supplied settings.
    { // Establish the initial state of ConstraintEvaluation.
        ArgumentNullException.ThrowIfNull(inequalities); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(equalities); // Apply the ThrowIfNull guard before using the current inputs.
        Inequalities = (double[])inequalities.Clone(); // Set the inequalities for later work on this path.
        Equalities = (double[])equalities.Clone(); // Set the equalities for later work on this path.
        EqualityTolerance = equalityTolerance; // Set the equality tolerance for later work on this path.
        double total = 0.0; // Initialize the running sum before accumulating contributions.
        for (int i = 0; i < inequalities.Length; i++) total += Math.Max(0.0, inequalities[i]); // Process the indexed range using i to select the current entry.
        for (int i = 0; i < equalities.Length; i++) total += Math.Max(0.0, Math.Abs(equalities[i]) - equalityTolerance); // Process the indexed range using i to select the current entry.
        TotalViolation = total; // Set the total violation for later work on this path.
        IsFeasible = total <= 0.0; // Set the is feasible for later work on this path.
    } // Complete ConstraintEvaluation construction after its initialization steps.
    /// <summary>The residuals for inequality constraints.</summary>
    public double[] Inequalities { get; } // The residuals for inequality constraints.
    /// <summary>The residuals for equality constraints.</summary>
    public double[] Equalities { get; } // The residuals for equality constraints.
    /// <summary>Tolerance used to decide equality-constraint feasibility.</summary>
    public double EqualityTolerance { get; } // Tolerance used to decide equality-constraint feasibility.
    /// <summary>Aggregate magnitude of the constraint violations.</summary>
    public double TotalViolation { get; } // Aggregate magnitude of the constraint violations.
    /// <summary>Whether the evaluated constraints meet the feasibility criteria.</summary>
    public bool IsFeasible { get; } // Whether the evaluated constraints meet the feasibility criteria.
    /// <summary>Projects the constraint residuals into their violation components.</summary>
    /// <returns>The vector of constraint violations.</returns>
    public double[] ViolationVector() // Projects the constraint residuals into their violation components.
    { // Prepare the local state needed to produce the result of ViolationVector.
        double[] values = new double[Inequalities.Length + Equalities.Length]; // Allocate storage for the coordinate values before filling its entries.
        for (int i = 0; i < Inequalities.Length; i++) values[i] = Math.Max(0.0, Inequalities[i]); // Process the indexed range using i to select the current entry.
        for (int i = 0; i < Equalities.Length; i++) values[Inequalities.Length + i] = Math.Max(0.0, Math.Abs(Equalities[i]) - EqualityTolerance); // Process the indexed range using i to select the current entry.
        return values; // Return the coordinate values to the caller.
    } // End ViolationVector after resolving its result or failure path.
} // End the scope of the members that make up ConstraintEvaluation.

/// <summary>Pairs a continuous candidate with its objective and constraint evaluation.</summary>
public sealed class ConstrainedPoint // Pairs a continuous candidate with its objective and constraint evaluation.
{ // Keep the implementation and owned state for ConstrainedPoint within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="solution">Solution represented by this entry.</param>
    /// <param name="objective">Objective value associated with the solution.</param>
    /// <param name="constraints">Constraint evaluator or constraint values associated with the candidate.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public ConstrainedPoint(double[] solution, double objective, ConstraintEvaluation constraints) // Initializes the component with the supplied settings.
    { // Establish the initial state of ConstrainedPoint.
        ArgumentNullException.ThrowIfNull(solution); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(constraints); // Apply the ThrowIfNull guard before using the current inputs.
        Solution = (double[])solution.Clone(); Objective = objective; Constraints = constraints; // Set the solution for later work on this path.
    } // Complete ConstrainedPoint construction after its initialization steps.
    /// <summary>Solution represented by this entry.</summary>
    public double[] Solution { get; } // Solution represented by this entry.
    /// <summary>Objective value associated with this entry.</summary>
    public double Objective { get; } // Objective value associated with this entry.
    /// <summary>The evaluated constraint information associated with the point.</summary>
    public ConstraintEvaluation Constraints { get; } // The evaluated constraint information associated with the point.
} // End the scope of the members that make up ConstrainedPoint.

/// <summary>Stores the selected point and accounting data from a constrained optimization run.</summary>
public sealed class ConstrainedOptimizationResult // Stores the selected point and accounting data from a constrained optimization run.
{ // Keep the implementation and owned state for ConstrainedOptimizationResult within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="best">Best point recorded for the optimization run.</param>
    /// <param name="evaluations">Number of objective evaluations recorded by the run.</param>
    /// <param name="iterations">Number of completed iterations recorded by the run.</param>
    /// <param name="seed">Random seed recorded for the run.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public ConstrainedOptimizationResult(ConstrainedPoint best, int evaluations, int iterations, ulong seed) // Initializes the component with the supplied settings.
    { // Establish the initial state of ConstrainedOptimizationResult.
        ArgumentNullException.ThrowIfNull(best); Best = best; Evaluations = evaluations; Iterations = iterations; Seed = seed; // Apply the ThrowIfNull guard before using the current inputs.
    } // Complete ConstrainedOptimizationResult construction after its initialization steps.
    /// <summary>Best point recorded for the run.</summary>
    public ConstrainedPoint Best { get; } // Best point recorded for the run.
    /// <summary>Number of objective evaluations recorded by the run.</summary>
    public int Evaluations { get; } // Number of objective evaluations recorded by the run.
    /// <summary>Number of iterations recorded by the run.</summary>
    public int Iterations { get; } // Number of iterations recorded by the run.
    /// <summary>Random seed recorded for the run.</summary>
    public ulong Seed { get; } // Random seed recorded for the run.
} // End the scope of the members that make up ConstrainedOptimizationResult.

/// <summary>Defines an optimizer that runs against a constrained continuous problem.</summary>
/// <typeparam name="TParameters">Algorithm-specific settings used by the optimizer.</typeparam>
public interface IConstrainedOptimizer<in TParameters> where TParameters : IMetaheuristicParameters // Define the contract that implementations of IConstrainedOptimizer must supply.
{ // Keep the implementation and owned state for IConstrainedOptimizer within this type.
    /// <summary>Runs the optimizer for the supplied problem or domain.</summary>
    /// <param name="problem">Continuous objective and constraints evaluated during the search.</param>
    /// <param name="parameters">Algorithm-specific settings for this run.</param>
    /// <param name="options">Optional common run settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token used to observe cancellation during the run.</param>
    /// <returns>The result, including the outcome recorded by the implementation.</returns>
    ConstrainedOptimizationResult Optimize(IContinuousConstrainedOptimizationProblem problem, TParameters parameters, OptimizationOptions? options = null, CancellationToken cancellationToken = default); // Runs the optimizer for the supplied problem or domain.
} // End the scope of the members that make up IConstrainedOptimizer.

internal sealed class ConstrainedCandidate // Keep the state and operations for ConstrainedCandidate together.
{ // Keep the implementation and owned state for ConstrainedCandidate within this type.
    public ConstrainedCandidate(double[] position, double objective, ConstraintEvaluation constraints) { Position = position; Objective = objective; Constraints = constraints; } // Store the candidate coordinates, objective, and constraint evaluation together.
    public double[] Position { get; } // Expose the position through this member.
    public double Objective { get; } // Expose the objective through this member.
    public ConstraintEvaluation Constraints { get; } // Expose the constraints through this member.
    public double Score { get; set; } // Expose the score through this member.
} // End the scope of the members that make up ConstrainedCandidate.

internal static class ConstraintToolkit // Keep the state and operations for ConstraintToolkit together.
{ // Keep the implementation and owned state for ConstraintToolkit within this type.
    public static IRandomSource CreateRandom(OptimizationOptions? options, out ulong seed) // Construct the random consumed by the caller.
    { // Prepare the inputs and configuration assembled by CreateRandom.
        options ??= new OptimizationOptions(); options.Validate(); seed = options.Seed; return options.RandomSourceFactory.Create(seed); // Return the result of this expression to the caller.
    } // Finish construction before returning the requested component or value.
    public static double ObjectiveKey(double objective, OptimizationSense sense) => sense == OptimizationSense.Minimize ? objective : -objective; // Expose the result of objective key through the double contract.
    public static ConstrainedCandidate Evaluate(IContinuousConstrainedOptimizationProblem problem, double[] position, ref int evaluations) // Compute the objective or decision for the state supplied by the caller.
    { // Keep the evaluation state and temporary results scoped to this call.
        double objective = problem.EvaluateObjective(position); // Compute the objective value once for the operations that follow.
        double[] inequalities = new double[problem.InequalityCount]; // Keep the inequalities local to the operation that uses it below.
        double[] equalities = new double[problem.EqualityCount]; // Keep the equalities local to the operation that uses it below.
        problem.EvaluateConstraints(position, inequalities, equalities); // Perform the evaluate constraints operation before continuing with this path.
        evaluations++; // Advance the objective-evaluation count after accounting for the current item.
        return new ConstrainedCandidate(position, objective, new ConstraintEvaluation(inequalities, equalities, problem.EqualityTolerance)); // Package this path's result using ConstrainedCandidate.
    } // Finish this evaluation path before returning control to the caller.
    public static List<ConstrainedCandidate> Initialize(IContinuousConstrainedOptimizationProblem problem, int size, IRandomSource random, ref int evaluations) // Expose the result of initialize through the List<ConstrainedCandidate> contract.
    { // Prepare the state consumed by the first search update.
        List<ConstrainedCandidate> population = new(size); // Keep the population local to the operation that uses it below.
        for (int i = 0; i < size; i++) { double[] position = new double[problem.SearchSpace.Dimension]; problem.SearchSpace.Sample(random, position); population.Add(Evaluate(problem, position, ref evaluations)); } // Process the indexed range using i to select the current entry.
        return population; // Return the parent population to the caller.
    } // End initialization after setting up the initial search state.
    public static int DebCompare(ConstrainedCandidate left, ConstrainedCandidate right, OptimizationSense sense) // Expose the result of deb compare through the int contract.
    { // Prepare the local state needed to produce the result of DebCompare.
        if (left.Constraints.IsFeasible && !right.Constraints.IsFeasible) return -1; // Require all the stated predicates before taking this branch.
        if (!left.Constraints.IsFeasible && right.Constraints.IsFeasible) return 1; // Require all the stated predicates before taking this branch.
        if (left.Constraints.IsFeasible) return ObjectiveKey(left.Objective, sense).CompareTo(ObjectiveKey(right.Objective, sense)); // Return the result of this expression to the caller.
        return left.Constraints.TotalViolation.CompareTo(right.Constraints.TotalViolation); // Return the result produced by CompareTo directly to the caller.
    } // End DebCompare after resolving its result or failure path.
    public static ConstrainedCandidate BestByDeb(IReadOnlyList<ConstrainedCandidate> population, OptimizationSense sense) // Expose the result of best by deb through the ConstrainedCandidate contract.
    { // Prepare the local state needed to produce the result of BestByDeb.
        ConstrainedCandidate best = population[0]; for (int i = 1; i < population.Count; i++) if (DebCompare(population[i], best, sense) < 0) best = population[i]; return best; // Read the best solution retained so far from the relevant indexed position.
    } // End BestByDeb after resolving its result or failure path.
    public static ConstrainedCandidate Tournament(IReadOnlyList<ConstrainedCandidate> population, IRandomSource random, Func<ConstrainedCandidate,ConstrainedCandidate,int> compare) // Expose the result of tournament through the ConstrainedCandidate contract.
    { // Prepare the local state needed to produce the result of Tournament.
        ConstrainedCandidate first = population[random.NextInt32(population.Count)]; ConstrainedCandidate second = population[random.NextInt32(population.Count)]; int order = compare(first, second); return order < 0 ? first : order > 0 ? second : (random.NextDouble() < 0.5 ? first : second); // Keep the first local to the operation that uses it below.
    } // End Tournament after resolving its result or failure path.
    public static List<ConstrainedCandidate> Select(IEnumerable<ConstrainedCandidate> candidates, int count, Comparison<ConstrainedCandidate> comparison) // Expose the result of select through the List<ConstrainedCandidate> contract.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        List<ConstrainedCandidate> ordered = candidates.ToList(); ordered.Sort(comparison); if (ordered.Count > count) ordered.RemoveRange(count, ordered.Count-count); return ordered; // Keep the ordered local to the operation that uses it below.
    } // Return the selected item or outcome before the caller applies the next update.
    public static double[] SbxChild(ReadOnlySpan<double> first, ReadOnlySpan<double> second, IBoundedContinuousSearchSpace space, IRandomSource random, double crossoverProbability, double distributionIndex) // Expose the result of sbx child through the double[] contract.
    { // Prepare the local state needed to produce the result of SbxChild.
        double[] child = first.ToArray(); if (random.NextDouble() > crossoverProbability) return child; ReadOnlySpan<double> lower = space.LowerBounds; ReadOnlySpan<double> upper = space.UpperBounds; // Keep the child local to the operation that uses it below.
        for (int i=0;i<child.Length;i++) { if (random.NextDouble()>0.5) continue; double u=random.NextDouble(); double beta=u<=0.5?Math.Pow(2.0*u,1.0/(distributionIndex+1.0)):Math.Pow(1.0/(2.0*(1.0-u)),1.0/(distributionIndex+1.0)); child[i]=0.5*((1.0+beta)*first[i]+(1.0-beta)*second[i]); child[i]=Math.Clamp(child[i],lower[i],upper[i]); } // Process the indexed range using i to select the current entry.
        return child; // Pass the resulting child back to the caller.
    } // End SbxChild after resolving its result or failure path.
    public static void PolynomialMutate(Span<double> position, IBoundedContinuousSearchSpace space, IRandomSource random, double probability, double distributionIndex) // Perform polynomial mutate using the supplied inputs.
    { // Limit intermediate state for PolynomialMutate to the current operation.
        ReadOnlySpan<double> lower=space.LowerBounds; ReadOnlySpan<double> upper=space.UpperBounds; // Keep the lower local to the operation that uses it below.
        for(int i=0;i<position.Length;i++){ if(random.NextDouble()>probability) continue; double width=upper[i]-lower[i]; if(width<=0.0) continue; double u=random.NextDouble(); double delta=u<0.5?Math.Pow(2.0*u,1.0/(distributionIndex+1.0))-1.0:1.0-Math.Pow(2.0*(1.0-u),1.0/(distributionIndex+1.0)); position[i]=Math.Clamp(position[i]+delta*width,lower[i],upper[i]); } // Process the indexed range using i to select the current entry.
    } // Return control to the caller after PolynomialMutate completes.
    public static double NextGaussian(IRandomSource random) { double u1=Math.Max(random.NextDouble(),1e-12); double u2=random.NextDouble(); return Math.Sqrt(-2.0*Math.Log(u1))*Math.Cos(2.0*Math.PI*u2); } // Keep this compact implementation of NextGaussian within its method scope.
    public static double[] GaussianChild(ReadOnlySpan<double> parent, IBoundedContinuousSearchSpace space, IRandomSource random, double sigma) // Expose the result of gaussian child through the double[] contract.
    { // Prepare the local state needed to produce the result of GaussianChild.
        double[] child=parent.ToArray(); ReadOnlySpan<double> lower=space.LowerBounds; ReadOnlySpan<double> upper=space.UpperBounds; for(int i=0;i<child.Length;i++){double width=upper[i]-lower[i]; child[i]=Math.Clamp(child[i]+sigma*width*NextGaussian(random),lower[i],upper[i]);} return child; // Keep the child local to the operation that uses it below.
    } // End GaussianChild after resolving its result or failure path.
    public static double[] DifferentialTrial(IReadOnlyList<ConstrainedCandidate> population, int targetIndex, IBoundedContinuousSearchSpace space, IRandomSource random, double differentialWeight, double crossoverProbability) // Expose the result of differential trial through the double[] contract.
    { // Prepare the local state needed to produce the result of DifferentialTrial.
        int n=population.Count; int a,b,c; do{a=random.NextInt32(n);}while(a==targetIndex); do{b=random.NextInt32(n);}while(b==targetIndex||b==a); do{c=random.NextInt32(n);}while(c==targetIndex||c==a||c==b); double[] target=population[targetIndex].Position; double[] trial=(double[])target.Clone(); int forced=random.NextInt32(trial.Length); ReadOnlySpan<double> lower=space.LowerBounds; ReadOnlySpan<double> upper=space.UpperBounds; // Keep the n local to the operation that uses it below.
        for(int i=0;i<trial.Length;i++){if(i!=forced&&random.NextDouble()>crossoverProbability)continue; trial[i]=population[a].Position[i]+differentialWeight*(population[b].Position[i]-population[c].Position[i]); trial[i]=Math.Clamp(trial[i],lower[i],upper[i]);} return trial; // Process the indexed range using i to select the current entry.
    } // End DifferentialTrial after resolving its result or failure path.
    public static ConstrainedPoint ToPoint(ConstrainedCandidate candidate)=>new(candidate.Position,candidate.Objective,candidate.Constraints); // Expose the result of to point through the ConstrainedPoint contract.
    public static double ViolationPower(ConstrainedCandidate candidate,double power){double total=0.0;foreach(double v in candidate.Constraints.ViolationVector())total+=Math.Pow(v,power);return total;} // Keep this compact implementation of ViolationPower within its method scope.
} // End the scope of the members that make up ConstraintToolkit.
