using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Keep the following types in the MetaheuristicsPlatform.Algorithms.GeneticAlgorithm namespace.

/// <summary>
/// Owned complete solution and its objective value inside one GA population.
/// </summary>
public sealed class GeneticPopulationMember<TSolution> // Keep the state and operations for GeneticPopulationMember together.
{ // Keep the implementation and owned state for GeneticPopulationMember within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="solution">Solution represented by this entry.</param>
    /// <param name="objective">Objective value associated with the solution.</param>
    public GeneticPopulationMember( // Initializes the component with the supplied settings.
        TSolution solution, // Solution represented by this entry.
        double objective) // Objective value associated with the solution.
    { // Establish the initial state of GeneticPopulationMember.
        Solution = solution; // Set the solution for later work on this path.
        Objective = objective; // Set the objective for later work on this path.
    } // Complete GeneticPopulationMember construction after its initialization steps.

    /// <summary>Solution represented by this entry.</summary>
    public TSolution Solution { get; } // Solution represented by this entry.
    /// <summary>Objective value associated with this entry.</summary>
    public double Objective { get; } // Objective value associated with this entry.
} // End the scope of the members that make up GeneticPopulationMember.

/// <summary>
/// Two complete offspring produced by one crossover event.
/// </summary>
public readonly record struct GeneticOffspringPair<TSolution>( // Keep the supplied values together in the GeneticOffspringPair record.
    TSolution First, // Receive the first through the TSolution contract.
    TSolution Second); // Receive the second through the TSolution contract.

/// <summary>
/// Creates one complete initial population member.
/// The optimizer invokes this method repeatedly until PopulationSize is reached.
/// </summary>
public interface IGeneticPopulationInitializer<TSolution> // Define the contract that implementations of IGeneticPopulationInitializer must supply.
{ // Keep the implementation and owned state for IGeneticPopulationInitializer within this type.
    /// <summary>Produces a starting solution for the supplied problem.</summary>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The starting solution.</returns>
    TSolution Create( // Produces a starting solution for the supplied problem.
        IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random); // Run-owned random source available to the operation.
} // End the scope of the members that make up IGeneticPopulationInitializer.

/// <summary>
/// Selects one parent index from the current evaluated population.
/// </summary>
public interface IGeneticParentSelectionMethod<TSolution> // Define the contract that implementations of IGeneticParentSelectionMethod must supply.
{ // Keep the implementation and owned state for IGeneticParentSelectionMethod within this type.
    /// <summary>Selects a parent from the current genetic population.</summary>
    /// <param name="population">Population from which candidates may be selected.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The selected parent.</returns>
    int SelectParent( // Selects a parent from the current genetic population.
        IReadOnlyList<GeneticPopulationMember<TSolution>> population, // Population from which candidates may be selected.
        OptimizationSense sense, // Direction in which objective values are compared.
        IRandomSource random); // Run-owned random source available to the operation.
} // End the scope of the members that make up IGeneticParentSelectionMethod.

/// <summary>
/// Representation-specific recombination of two parent snapshots.
/// </summary>
public interface IGeneticCrossoverMethod<TSolution> // Define the contract that implementations of IGeneticCrossoverMethod must supply.
{ // Keep the implementation and owned state for IGeneticCrossoverMethod within this type.
    /// <summary>Combines two parent representations using the configured crossover.</summary>
    /// <param name="firstParent">First parent supplied to crossover.</param>
    /// <param name="secondParent">Second parent supplied to crossover.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The offspring produced by crossover.</returns>
    GeneticOffspringPair<TSolution> Crossover( // Combines two parent representations using the configured crossover.
        TSolution firstParent, // First parent supplied to crossover.
        TSolution secondParent, // Second parent supplied to crossover.
        IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random); // Run-owned random source available to the operation.
} // End the scope of the members that make up IGeneticCrossoverMethod.

/// <summary>
/// Representation-specific mutation of one owned offspring snapshot.
/// The implementation may mutate in place or return a replacement object.
/// </summary>
public interface IGeneticMutationMethod<TSolution> // Define the contract that implementations of IGeneticMutationMethod must supply.
{ // Keep the implementation and owned state for IGeneticMutationMethod within this type.
    /// <summary>Applies the candidate mutation used by the genetic search.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The candidate produced by mutation.</returns>
    TSolution Mutate( // Applies the candidate mutation used by the genetic search.
        TSolution solution, // Solution passed to the operation.
        IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random); // Run-owned random source available to the operation.
} // End the scope of the members that make up IGeneticMutationMethod.

/// <summary>Produces the initial population for a genetic search.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
/// <param name="random">Run-owned random source available to the operation.</param>
/// <returns>The initial candidate population.</returns>
public delegate TSolution GeneticPopulationInitializerDelegate<TSolution>( // Declare the input and result contract for GeneticPopulationInitializerDelegate callbacks.
    IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
    IRandomSource random); // Run-owned random source available to the operation.

/// <summary>Chooses a parent for a genetic operation.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <param name="population">Population from which candidates may be selected.</param>
/// <param name="sense">Direction in which objective values are compared.</param>
/// <param name="random">Run-owned random source available to the operation.</param>
/// <returns>The selected parent.</returns>
public delegate int GeneticParentSelectionDelegate<TSolution>( // Declare the input and result contract for GeneticParentSelectionDelegate callbacks.
    IReadOnlyList<GeneticPopulationMember<TSolution>> population, // Population from which candidates may be selected.
    OptimizationSense sense, // Direction in which objective values are compared.
    IRandomSource random); // Run-owned random source available to the operation.

/// <summary>Combines two parent solutions to produce offspring.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <param name="firstParent">First parent supplied to crossover.</param>
/// <param name="secondParent">Second parent supplied to crossover.</param>
/// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
/// <param name="random">Run-owned random source available to the operation.</param>
/// <returns>The offspring created from the two parents.</returns>
public delegate GeneticOffspringPair<TSolution> GeneticCrossoverDelegate<TSolution>( // Declare the input and result contract for GeneticCrossoverDelegate callbacks.
    TSolution firstParent, // First parent supplied to crossover.
    TSolution secondParent, // Second parent supplied to crossover.
    IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
    IRandomSource random); // Run-owned random source available to the operation.

/// <summary>Defines the mutation of one genetic candidate.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <param name="solution">Solution passed to the operation.</param>
/// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
/// <param name="random">Run-owned random source available to the operation.</param>
/// <returns>The result of mutating the supplied solution.</returns>
public delegate TSolution GeneticMutationDelegate<TSolution>( // Declare the input and result contract for GeneticMutationDelegate callbacks.
    TSolution solution, // Solution passed to the operation.
    IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
    IRandomSource random); // Run-owned random source available to the operation.

/// <summary>Adapts a caller&apos;s initialization delegate to the genetic population interface.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
public sealed class DelegateGeneticPopulationInitializer<TSolution> : // Keep the state and operations for DelegateGeneticPopulationInitializer together.
    IGeneticPopulationInitializer<TSolution> // Provide the IGeneticPopulationInitializer<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for DelegateGeneticPopulationInitializer within this type.
    private readonly GeneticPopulationInitializerDelegate<TSolution> _initializer; // Keep the initializer as state owned by this type.

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="initializer">Component or callback that supplies the initial population.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateGeneticPopulationInitializer( // Creates an adapter around a caller-supplied callback.
        GeneticPopulationInitializerDelegate<TSolution> initializer) // Component or callback that supplies the initial population.
    { // Establish the initial state of DelegateGeneticPopulationInitializer.
        _initializer = // Set the initializer for later work on this path.
            initializer ?? // Compute the next initializer from the following expression.
            throw new ArgumentNullException(nameof(initializer)); // Supply the fallback when the preferred value is unavailable.
    } // Complete DelegateGeneticPopulationInitializer construction after its initialization steps.

    /// <summary>Produces a starting solution for the supplied problem.</summary>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The starting solution.</returns>
    public TSolution Create( // Produces a starting solution for the supplied problem.
        IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random) => // Run-owned random source available to the operation.
        _initializer(problem, random); // Produce the result of Create from this expression.
} // End the scope of the members that make up DelegateGeneticPopulationInitializer.

/// <summary>Adapts a caller&apos;s selection delegate to the genetic parent-selection interface.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
public sealed class DelegateGeneticParentSelectionMethod<TSolution> : // Keep the state and operations for DelegateGeneticParentSelectionMethod together.
    IGeneticParentSelectionMethod<TSolution> // Provide the IGeneticParentSelectionMethod<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for DelegateGeneticParentSelectionMethod within this type.
    private readonly GeneticParentSelectionDelegate<TSolution> _selection; // Keep the selection as state owned by this type.

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="selection">Callback used to select a parent.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateGeneticParentSelectionMethod( // Creates an adapter around a caller-supplied callback.
        GeneticParentSelectionDelegate<TSolution> selection) // Callback used to select a parent.
    { // Establish the initial state of DelegateGeneticParentSelectionMethod.
        _selection = // Set the selection for later work on this path.
            selection ?? // Compute the next selection from the following expression.
            throw new ArgumentNullException(nameof(selection)); // Supply the fallback when the preferred value is unavailable.
    } // Complete DelegateGeneticParentSelectionMethod construction after its initialization steps.

    /// <summary>Selects a parent from the current genetic population.</summary>
    /// <param name="population">Population from which candidates may be selected.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The selected parent.</returns>
    public int SelectParent( // Selects a parent from the current genetic population.
        IReadOnlyList<GeneticPopulationMember<TSolution>> population, // Population from which candidates may be selected.
        OptimizationSense sense, // Direction in which objective values are compared.
        IRandomSource random) => // Run-owned random source available to the operation.
        _selection(population, sense, random); // Produce the result of SelectParent from this expression.
} // End the scope of the members that make up DelegateGeneticParentSelectionMethod.

/// <summary>Adapts a caller&apos;s crossover delegate to the genetic crossover interface.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
public sealed class DelegateGeneticCrossoverMethod<TSolution> : // Keep the state and operations for DelegateGeneticCrossoverMethod together.
    IGeneticCrossoverMethod<TSolution> // Provide the IGeneticCrossoverMethod<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for DelegateGeneticCrossoverMethod within this type.
    private readonly GeneticCrossoverDelegate<TSolution> _crossover; // Keep the crossover as state owned by this type.

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="crossover">Component or callback that combines parent solutions.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateGeneticCrossoverMethod( // Creates an adapter around a caller-supplied callback.
        GeneticCrossoverDelegate<TSolution> crossover) // Component or callback that combines parent solutions.
    { // Establish the initial state of DelegateGeneticCrossoverMethod.
        _crossover = // Set the crossover for later work on this path.
            crossover ?? // Compute the next crossover from the following expression.
            throw new ArgumentNullException(nameof(crossover)); // Supply the fallback when the preferred value is unavailable.
    } // Complete DelegateGeneticCrossoverMethod construction after its initialization steps.

    /// <summary>Combines two parent representations using the configured crossover.</summary>
    /// <param name="firstParent">First parent supplied to crossover.</param>
    /// <param name="secondParent">Second parent supplied to crossover.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The offspring produced by crossover.</returns>
    public GeneticOffspringPair<TSolution> Crossover( // Combines two parent representations using the configured crossover.
        TSolution firstParent, // First parent supplied to crossover.
        TSolution secondParent, // Second parent supplied to crossover.
        IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random) => // Run-owned random source available to the operation.
        _crossover( // Produce the result of Crossover from this expression.
            firstParent, // Supply firstParent as input 1 to _crossover.
            secondParent, // Supply secondParent as input 2 to _crossover.
            problem, // Pass the problem definition to _crossover.
            random); // Pass the caller's random stream to _crossover.
} // End the scope of the members that make up DelegateGeneticCrossoverMethod.

/// <summary>Adapts a caller&apos;s mutation delegate to the genetic mutation interface.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
public sealed class DelegateGeneticMutationMethod<TSolution> : // Keep the state and operations for DelegateGeneticMutationMethod together.
    IGeneticMutationMethod<TSolution> // Provide the IGeneticMutationMethod<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for DelegateGeneticMutationMethod within this type.
    private readonly GeneticMutationDelegate<TSolution> _mutation; // Keep the mutation as state owned by this type.

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="mutation">Component or callback that generates a variation of a solution.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateGeneticMutationMethod( // Creates an adapter around a caller-supplied callback.
        GeneticMutationDelegate<TSolution> mutation) // Component or callback that generates a variation of a solution.
    { // Establish the initial state of DelegateGeneticMutationMethod.
        _mutation = // Set the mutation for later work on this path.
            mutation ?? // Compute the next mutation from the following expression.
            throw new ArgumentNullException(nameof(mutation)); // Supply the fallback when the preferred value is unavailable.
    } // Complete DelegateGeneticMutationMethod construction after its initialization steps.

    /// <summary>Applies the candidate mutation used by the genetic search.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The candidate produced by mutation.</returns>
    public TSolution Mutate( // Applies the candidate mutation used by the genetic search.
        TSolution solution, // Solution passed to the operation.
        IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random) => // Run-owned random source available to the operation.
        _mutation( // Produce the result of Mutate from this expression.
            solution, // Pass the solution representation to _mutation.
            problem, // Pass the problem definition to _mutation.
            random); // Pass the caller's random stream to _mutation.
} // End the scope of the members that make up DelegateGeneticMutationMethod.
