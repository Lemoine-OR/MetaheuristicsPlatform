using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.GeneticAlgorithm;

/// <summary>
/// Owned complete solution and its objective value inside one GA population.
/// </summary>
public sealed class GeneticPopulationMember<TSolution>
{
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="solution">Solution represented by this entry.</param>
    /// <param name="objective">Objective value associated with the solution.</param>
    public GeneticPopulationMember(
        TSolution solution,
        double objective)
    { // Establish the initial state of GeneticPopulationMember.
        Solution = solution;
        Objective = objective;
    } // Complete GeneticPopulationMember construction after its initialization steps.

    /// <summary>Solution represented by this entry.</summary>
    public TSolution Solution { get; }
    /// <summary>Objective value associated with this entry.</summary>
    public double Objective { get; }
}

/// <summary>
/// Two complete offspring produced by one crossover event.
/// </summary>
public readonly record struct GeneticOffspringPair<TSolution>(
    TSolution First,
    TSolution Second);

/// <summary>
/// Creates one complete initial population member.
/// The optimizer invokes this method repeatedly until PopulationSize is reached.
/// </summary>
public interface IGeneticPopulationInitializer<TSolution>
{
    /// <summary>Produces a starting solution for the supplied problem.</summary>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The starting solution.</returns>
    TSolution Create(
        IOptimizationProblem<TSolution> problem,
        IRandomSource random);
}

/// <summary>
/// Selects one parent index from the current evaluated population.
/// </summary>
public interface IGeneticParentSelectionMethod<TSolution>
{
    /// <summary>Selects a parent from the current genetic population.</summary>
    /// <param name="population">Population from which candidates may be selected.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The selected parent.</returns>
    int SelectParent(
        IReadOnlyList<GeneticPopulationMember<TSolution>> population,
        OptimizationSense sense,
        IRandomSource random);
}

/// <summary>
/// Representation-specific recombination of two parent snapshots.
/// </summary>
public interface IGeneticCrossoverMethod<TSolution>
{
    /// <summary>Combines two parent representations using the configured crossover.</summary>
    /// <param name="firstParent">First parent supplied to crossover.</param>
    /// <param name="secondParent">Second parent supplied to crossover.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The offspring produced by crossover.</returns>
    GeneticOffspringPair<TSolution> Crossover(
        TSolution firstParent,
        TSolution secondParent,
        IOptimizationProblem<TSolution> problem,
        IRandomSource random);
}

/// <summary>
/// Representation-specific mutation of one owned offspring snapshot.
/// The implementation may mutate in place or return a replacement object.
/// </summary>
public interface IGeneticMutationMethod<TSolution>
{
    /// <summary>Applies the candidate mutation used by the genetic search.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The candidate produced by mutation.</returns>
    TSolution Mutate(
        TSolution solution,
        IOptimizationProblem<TSolution> problem,
        IRandomSource random);
}

/// <summary>Produces the initial population for a genetic search.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
/// <param name="random">Run-owned random source available to the operation.</param>
/// <returns>The initial candidate population.</returns>
public delegate TSolution GeneticPopulationInitializerDelegate<TSolution>(
    IOptimizationProblem<TSolution> problem,
    IRandomSource random);

/// <summary>Chooses a parent for a genetic operation.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <param name="population">Population from which candidates may be selected.</param>
/// <param name="sense">Direction in which objective values are compared.</param>
/// <param name="random">Run-owned random source available to the operation.</param>
/// <returns>The selected parent.</returns>
public delegate int GeneticParentSelectionDelegate<TSolution>(
    IReadOnlyList<GeneticPopulationMember<TSolution>> population,
    OptimizationSense sense,
    IRandomSource random);

/// <summary>Combines two parent solutions to produce offspring.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <param name="firstParent">First parent supplied to crossover.</param>
/// <param name="secondParent">Second parent supplied to crossover.</param>
/// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
/// <param name="random">Run-owned random source available to the operation.</param>
/// <returns>The offspring created from the two parents.</returns>
public delegate GeneticOffspringPair<TSolution> GeneticCrossoverDelegate<TSolution>(
    TSolution firstParent,
    TSolution secondParent,
    IOptimizationProblem<TSolution> problem,
    IRandomSource random);

/// <summary>Defines the mutation of one genetic candidate.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <param name="solution">Solution passed to the operation.</param>
/// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
/// <param name="random">Run-owned random source available to the operation.</param>
/// <returns>The result of mutating the supplied solution.</returns>
public delegate TSolution GeneticMutationDelegate<TSolution>(
    TSolution solution,
    IOptimizationProblem<TSolution> problem,
    IRandomSource random);

/// <summary>Adapts a caller&apos;s initialization delegate to the genetic population interface.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
public sealed class DelegateGeneticPopulationInitializer<TSolution> :
    IGeneticPopulationInitializer<TSolution>
{
    private readonly GeneticPopulationInitializerDelegate<TSolution> _initializer;

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="initializer">Component or callback that supplies the initial population.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateGeneticPopulationInitializer(
        GeneticPopulationInitializerDelegate<TSolution> initializer)
    { // Establish the initial state of DelegateGeneticPopulationInitializer.
        _initializer =
            initializer ??
            throw new ArgumentNullException(nameof(initializer));
    } // Complete DelegateGeneticPopulationInitializer construction after its initialization steps.

    /// <summary>Produces a starting solution for the supplied problem.</summary>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The starting solution.</returns>
    public TSolution Create(
        IOptimizationProblem<TSolution> problem,
        IRandomSource random) =>
        _initializer(problem, random);
}

/// <summary>Adapts a caller&apos;s selection delegate to the genetic parent-selection interface.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
public sealed class DelegateGeneticParentSelectionMethod<TSolution> :
    IGeneticParentSelectionMethod<TSolution>
{
    private readonly GeneticParentSelectionDelegate<TSolution> _selection;

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="selection">Callback used to select a parent.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateGeneticParentSelectionMethod(
        GeneticParentSelectionDelegate<TSolution> selection)
    { // Establish the initial state of DelegateGeneticParentSelectionMethod.
        _selection =
            selection ??
            throw new ArgumentNullException(nameof(selection));
    } // Complete DelegateGeneticParentSelectionMethod construction after its initialization steps.

    /// <summary>Selects a parent from the current genetic population.</summary>
    /// <param name="population">Population from which candidates may be selected.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The selected parent.</returns>
    public int SelectParent(
        IReadOnlyList<GeneticPopulationMember<TSolution>> population,
        OptimizationSense sense,
        IRandomSource random) =>
        _selection(population, sense, random);
}

/// <summary>Adapts a caller&apos;s crossover delegate to the genetic crossover interface.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
public sealed class DelegateGeneticCrossoverMethod<TSolution> :
    IGeneticCrossoverMethod<TSolution>
{
    private readonly GeneticCrossoverDelegate<TSolution> _crossover;

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="crossover">Component or callback that combines parent solutions.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateGeneticCrossoverMethod(
        GeneticCrossoverDelegate<TSolution> crossover)
    { // Establish the initial state of DelegateGeneticCrossoverMethod.
        _crossover =
            crossover ??
            throw new ArgumentNullException(nameof(crossover));
    } // Complete DelegateGeneticCrossoverMethod construction after its initialization steps.

    /// <summary>Combines two parent representations using the configured crossover.</summary>
    /// <param name="firstParent">First parent supplied to crossover.</param>
    /// <param name="secondParent">Second parent supplied to crossover.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The offspring produced by crossover.</returns>
    public GeneticOffspringPair<TSolution> Crossover(
        TSolution firstParent,
        TSolution secondParent,
        IOptimizationProblem<TSolution> problem,
        IRandomSource random) =>
        _crossover(
            firstParent,
            secondParent,
            problem,
            random);
}

/// <summary>Adapts a caller&apos;s mutation delegate to the genetic mutation interface.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
public sealed class DelegateGeneticMutationMethod<TSolution> :
    IGeneticMutationMethod<TSolution>
{
    private readonly GeneticMutationDelegate<TSolution> _mutation;

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="mutation">Component or callback that generates a variation of a solution.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateGeneticMutationMethod(
        GeneticMutationDelegate<TSolution> mutation)
    { // Establish the initial state of DelegateGeneticMutationMethod.
        _mutation =
            mutation ??
            throw new ArgumentNullException(nameof(mutation));
    } // Complete DelegateGeneticMutationMethod construction after its initialization steps.

    /// <summary>Applies the candidate mutation used by the genetic search.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The candidate produced by mutation.</returns>
    public TSolution Mutate(
        TSolution solution,
        IOptimizationProblem<TSolution> problem,
        IRandomSource random) =>
        _mutation(
            solution,
            problem,
            random);
}
