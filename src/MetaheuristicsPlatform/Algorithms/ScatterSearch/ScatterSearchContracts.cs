using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.ScatterSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.ScatterSearch namespace.

/// <summary>Owned solution plus objective value used by Scatter Search.</summary>
public sealed class ScatterSearchReferencePoint<TSolution> // Keep the state and operations for ScatterSearchReferencePoint together.
{ // Keep the implementation and owned state for ScatterSearchReferencePoint within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="solution">Solution represented by this entry.</param>
    /// <param name="objective">Objective value associated with the solution.</param>
    /// <param name="isNew">Whether the point is marked as new for subset generation.</param>
    public ScatterSearchReferencePoint( // Initializes the component with the supplied settings.
        TSolution solution, // Solution represented by this entry.
        double objective, // Objective value associated with the solution.
        bool isNew) // Whether the point is marked as new for subset generation.
    { // Establish the initial state of ScatterSearchReferencePoint.
        Solution = solution; // Set the solution for later work on this path.
        Objective = objective; // Set the objective for later work on this path.
        IsNew = isNew; // Set the is new for later work on this path.
    } // Complete ScatterSearchReferencePoint construction after its initialization steps.

    /// <summary>Solution represented by this entry.</summary>
    public TSolution Solution { get; set; } // Solution represented by this entry.
    /// <summary>Objective value associated with this entry.</summary>
    public double Objective { get; set; } // Objective value associated with this entry.
    /// <summary>Whether the point is marked as a new member of the reference set.</summary>
    public bool IsNew { get; set; } // Whether the point is marked as a new member of the reference set.
} // End the scope of the members that make up ScatterSearchReferencePoint.

/// <summary>Subset of reference points supplied to the solution-combination method.</summary>
public sealed class ScatterSearchSubset<TSolution> // Keep the state and operations for ScatterSearchSubset together.
{ // Keep the implementation and owned state for ScatterSearchSubset within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="members">Reference points grouped into the subset.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public ScatterSearchSubset( // Initializes the component with the supplied settings.
        IReadOnlyList<ScatterSearchReferencePoint<TSolution>> members) // Reference points grouped into the subset.
    { // Establish the initial state of ScatterSearchSubset.
        ArgumentNullException.ThrowIfNull(members); // Apply the ThrowIfNull guard before using the current inputs.

        if (members.Count < 2) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "A Scatter Search combination subset must contain at least two reference points.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(members)); // Use the value computed by nameof as an input to ArgumentException.

        Members = members; // Set the members for later work on this path.
    } // Complete ScatterSearchSubset construction after its initialization steps.

    /// <summary>Entries represented by this set.</summary>
    public IReadOnlyList<ScatterSearchReferencePoint<TSolution>> Members { get; } // Entries represented by this set.
} // End the scope of the members that make up ScatterSearchSubset.

/// <summary>
/// Diversification Generation Method: creates one solution candidate.
/// The optimizer invokes it repeatedly to construct the initial diversified population.
/// </summary>
public interface IScatterSearchDiversificationGenerationMethod<TSolution> // Define the contract that implementations of IScatterSearchDiversificationGenerationMethod must supply.
{ // Keep the implementation and owned state for IScatterSearchDiversificationGenerationMethod within this type.
    /// <summary>Produces candidates for the supplied problem.</summary>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The candidates produced by the generation procedure.</returns>
    TSolution Generate( // Produces candidates for the supplied problem.
        IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random); // Run-owned random source available to the operation.
} // End the scope of the members that make up IScatterSearchDiversificationGenerationMethod.

/// <summary>
/// Optional Improvement Method. It is applied to complete solutions only.
/// </summary>
public interface IScatterSearchImprovementMethod<TSolution> // Define the contract that implementations of IScatterSearchImprovementMethod must supply.
{ // Keep the implementation and owned state for IScatterSearchImprovementMethod within this type.
    /// <summary>Applies local improvement to the supplied solution.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <param name="cancellationToken">Token the operation may observe for cancellation.</param>
    void Improve( // Applies local improvement to the supplied solution.
        ref TSolution solution, // Solution passed to the operation.
        IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random, // Run-owned random source available to the operation.
        CancellationToken cancellationToken); // Token the operation may observe for cancellation.
} // End the scope of the members that make up IScatterSearchImprovementMethod.

/// <summary>
/// Representation-specific distance used for diversity control.
/// Distances must be finite and non-negative.
/// </summary>
public interface IScatterSearchDistance<TSolution> // Define the contract that implementations of IScatterSearchDistance must supply.
{ // Keep the implementation and owned state for IScatterSearchDistance within this type.
    /// <summary>Measures separation between two candidate solutions.</summary>
    /// <param name="left">First solution to compare.</param>
    /// <param name="right">Second solution to compare.</param>
    /// <returns>The distance reported by the configured measure.</returns>
    double Distance( // Measures separation between two candidate solutions.
        in TSolution left, // First solution to compare.
        in TSolution right); // Second solution to compare.
} // End the scope of the members that make up IScatterSearchDistance.

/// <summary>
/// Reference Set Update Method: builds and maintains the RefSet.
/// Implementations own the responsibility for cloning accepted solutions.
/// </summary>
public interface IScatterSearchReferenceSetUpdateMethod<TSolution> // Define the contract that implementations of IScatterSearchReferenceSetUpdateMethod must supply.
{ // Keep the implementation and owned state for IScatterSearchReferenceSetUpdateMethod within this type.
    /// <summary>Builds an initial reference set from the supplied population.</summary>
    /// <param name="referenceSet">Reference set used or updated by the operation.</param>
    /// <param name="population">Population from which candidates may be selected.</param>
    /// <param name="referenceSetSize">Requested total size of the reference set.</param>
    /// <param name="qualityReferenceSetSize">Requested number of quality-tier entries.</param>
    /// <param name="distance">Distance component used to compare solutions.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="solutionCloner">Component used to retain independent solution snapshots.</param>
    void Initialize( // Builds an initial reference set from the supplied population.
        IList<ScatterSearchReferencePoint<TSolution>> referenceSet, // Reference set used or updated by the operation.
        IReadOnlyList<ScatterSearchReferencePoint<TSolution>> population, // Population from which candidates may be selected.
        int referenceSetSize, // Requested total size of the reference set.
        int qualityReferenceSetSize, // Requested number of quality-tier entries.
        IScatterSearchDistance<TSolution> distance, // Distance component used to compare solutions.
        OptimizationSense sense, // Direction in which objective values are compared.
        ISolutionCloner<TSolution> solutionCloner); // Component used to retain independent solution snapshots.

    /// <summary>Attempts to incorporate the candidate into the reference set.</summary>
    /// <param name="referenceSet">Reference set used or updated by the operation.</param>
    /// <param name="candidate">Candidate considered by the operation.</param>
    /// <param name="distance">Distance component used to compare solutions.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="solutionCloner">Component used to retain independent solution snapshots.</param>
    /// <returns>True when the reference set is updated.</returns>
    bool TryUpdate( // Attempts to incorporate the candidate into the reference set.
        IList<ScatterSearchReferencePoint<TSolution>> referenceSet, // Reference set used or updated by the operation.
        ScatterSearchReferencePoint<TSolution> candidate, // Candidate considered by the operation.
        IScatterSearchDistance<TSolution> distance, // Distance component used to compare solutions.
        OptimizationSense sense, // Direction in which objective values are compared.
        ISolutionCloner<TSolution> solutionCloner); // Component used to retain independent solution snapshots.
} // End the scope of the members that make up IScatterSearchReferenceSetUpdateMethod.

/// <summary>
/// Subset Generation Method: selects subsets of RefSet members to combine.
/// </summary>
public interface IScatterSearchSubsetGenerationMethod<TSolution> // Define the contract that implementations of IScatterSearchSubsetGenerationMethod must supply.
{ // Keep the implementation and owned state for IScatterSearchSubsetGenerationMethod within this type.
    /// <summary>Generates subsets from the current reference set.</summary>
    /// <param name="referenceSet">Reference set used or updated by the operation.</param>
    /// <returns>The subsets selected for combination.</returns>
    IReadOnlyList<ScatterSearchSubset<TSolution>> Generate( // Generates subsets from the current reference set.
        IReadOnlyList<ScatterSearchReferencePoint<TSolution>> referenceSet); // Reference set used or updated by the operation.
} // End the scope of the members that make up IScatterSearchSubsetGenerationMethod.

/// <summary>
/// Solution Combination Method: maps one reference subset to one or more complete candidates.
/// </summary>
public interface IScatterSearchSolutionCombinationMethod<TSolution> // Define the contract that implementations of IScatterSearchSolutionCombinationMethod must supply.
{ // Keep the implementation and owned state for IScatterSearchSolutionCombinationMethod within this type.
    /// <summary>Combines members of a reference subset into candidate solutions.</summary>
    /// <param name="subset">Subset of reference points selected for combination.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The candidates produced by the combination.</returns>
    IEnumerable<TSolution> Combine( // Combines members of a reference subset into candidate solutions.
        ScatterSearchSubset<TSolution> subset, // Subset of reference points selected for combination.
        IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random); // Run-owned random source available to the operation.
} // End the scope of the members that make up IScatterSearchSolutionCombinationMethod.

/// <summary>Produces diverse starting candidates for scatter search.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
/// <param name="random">Run-owned random source available to the operation.</param>
/// <returns>The diversified starting candidates.</returns>
public delegate TSolution ScatterSearchDiversificationDelegate<TSolution>( // Declare the input and result contract for ScatterSearchDiversificationDelegate callbacks.
    IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
    IRandomSource random); // Run-owned random source available to the operation.

/// <summary>Applies local improvement to a scatter-search candidate.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <param name="solution">Solution passed to the operation.</param>
/// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
/// <param name="random">Run-owned random source available to the operation.</param>
/// <param name="cancellationToken">Token the operation may observe for cancellation.</param>
public delegate void ScatterSearchImprovementDelegate<TSolution>( // Declare the input and result contract for ScatterSearchImprovementDelegate callbacks.
    ref TSolution solution, // Solution passed to the operation.
    IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
    IRandomSource random, // Run-owned random source available to the operation.
    CancellationToken cancellationToken); // Token the operation may observe for cancellation.

/// <summary>Measures separation between two scatter-search candidates.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <param name="left">First solution to compare.</param>
/// <param name="right">Second solution to compare.</param>
/// <returns>The measured distance between the candidates.</returns>
public delegate double ScatterSearchDistanceDelegate<TSolution>( // Declare the input and result contract for ScatterSearchDistanceDelegate callbacks.
    in TSolution left, // First solution to compare.
    in TSolution right); // Second solution to compare.

/// <summary>Combines reference points into new candidates.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <param name="subset">Subset of reference points selected for combination.</param>
/// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
/// <param name="random">Run-owned random source available to the operation.</param>
/// <returns>The candidate solutions produced by combination.</returns>
public delegate IEnumerable<TSolution> ScatterSearchCombinationDelegate<TSolution>( // Declare the input and result contract for ScatterSearchCombinationDelegate callbacks.
    ScatterSearchSubset<TSolution> subset, // Subset of reference points selected for combination.
    IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
    IRandomSource random); // Run-owned random source available to the operation.

/// <summary>Adapts a caller&apos;s diversification delegate to scatter-search initialization.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
public sealed class DelegateScatterSearchDiversificationGenerationMethod<TSolution> : // Keep the state and operations for DelegateScatterSearchDiversificationGenerationMethod together.
    IScatterSearchDiversificationGenerationMethod<TSolution> // Provide the IScatterSearchDiversificationGenerationMethod<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for DelegateScatterSearchDiversificationGenerationMethod within this type.
    private readonly ScatterSearchDiversificationDelegate<TSolution> _generator; // Keep the generator as state owned by this type.

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="generator">Delegate that produces diversified starting solutions.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateScatterSearchDiversificationGenerationMethod( // Creates an adapter around a caller-supplied callback.
        ScatterSearchDiversificationDelegate<TSolution> generator) // Delegate that produces diversified starting solutions.
    { // Establish the initial state of DelegateScatterSearchDiversificationGenerationMethod.
        _generator = // Set the generator for later work on this path.
            generator ?? // Compute the next generator from the following expression.
            throw new ArgumentNullException(nameof(generator)); // Supply the fallback when the preferred value is unavailable.
    } // Complete DelegateScatterSearchDiversificationGenerationMethod construction after its initialization steps.

    /// <summary>Produces candidates for the supplied problem.</summary>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The candidates produced by the generation procedure.</returns>
    public TSolution Generate( // Produces candidates for the supplied problem.
        IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random) => // Run-owned random source available to the operation.
        _generator(problem, random); // Produce the result of Generate from this expression.
} // End the scope of the members that make up DelegateScatterSearchDiversificationGenerationMethod.

/// <summary>Adapts a caller&apos;s improvement delegate to the scatter-search improvement step.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
public sealed class DelegateScatterSearchImprovementMethod<TSolution> : // Keep the state and operations for DelegateScatterSearchImprovementMethod together.
    IScatterSearchImprovementMethod<TSolution> // Provide the IScatterSearchImprovementMethod<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for DelegateScatterSearchImprovementMethod within this type.
    private readonly ScatterSearchImprovementDelegate<TSolution> _improvement; // Keep the improvement as state owned by this type.

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="improvement">Improvement method or callback applied to the candidate.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateScatterSearchImprovementMethod( // Creates an adapter around a caller-supplied callback.
        ScatterSearchImprovementDelegate<TSolution> improvement) // Improvement method or callback applied to the candidate.
    { // Establish the initial state of DelegateScatterSearchImprovementMethod.
        _improvement = // Set the improvement for later work on this path.
            improvement ?? // Compute the next improvement from the following expression.
            throw new ArgumentNullException(nameof(improvement)); // Supply the fallback when the preferred value is unavailable.
    } // Complete DelegateScatterSearchImprovementMethod construction after its initialization steps.

    /// <summary>Applies local improvement to the supplied solution.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <param name="cancellationToken">Token the operation may observe for cancellation.</param>
    public void Improve( // Applies local improvement to the supplied solution.
        ref TSolution solution, // Solution passed to the operation.
        IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random, // Run-owned random source available to the operation.
        CancellationToken cancellationToken) => // Token the operation may observe for cancellation.
        _improvement( // Produce the result of Improve from this expression.
            ref solution, // Pass the solution representation to _improvement.
            problem, // Pass the problem definition to _improvement.
            random, // Pass the caller's random stream to _improvement.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
} // End the scope of the members that make up DelegateScatterSearchImprovementMethod.

/// <summary>Adapts a caller&apos;s distance function to the scatter-search distance contract.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
public sealed class DelegateScatterSearchDistance<TSolution> : // Keep the state and operations for DelegateScatterSearchDistance together.
    IScatterSearchDistance<TSolution> // Provide the IScatterSearchDistance<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for DelegateScatterSearchDistance within this type.
    private readonly ScatterSearchDistanceDelegate<TSolution> _distance; // Keep the distance as state owned by this type.

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="distance">Distance function or component used to compare solutions.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateScatterSearchDistance( // Creates an adapter around a caller-supplied callback.
        ScatterSearchDistanceDelegate<TSolution> distance) // Distance function or component used to compare solutions.
    { // Establish the initial state of DelegateScatterSearchDistance.
        _distance = // Update the computed distance for the current search step.
            distance ?? // Compute the next distance from the following expression.
            throw new ArgumentNullException(nameof(distance)); // Supply the fallback when the preferred value is unavailable.
    } // Complete DelegateScatterSearchDistance construction after its initialization steps.

    /// <summary>Measures separation between two candidate solutions.</summary>
    /// <param name="left">First solution to compare.</param>
    /// <param name="right">Second solution to compare.</param>
    /// <returns>The distance reported by the configured measure.</returns>
    public double Distance( // Measures separation between two candidate solutions.
        in TSolution left, // First solution to compare.
        in TSolution right) => // Second solution to compare.
        _distance(in left, in right); // Produce the result of Distance from this expression.
} // End the scope of the members that make up DelegateScatterSearchDistance.

/// <summary>Adapts a caller&apos;s combination delegate to the scatter-search combination step.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
public sealed class DelegateScatterSearchSolutionCombinationMethod<TSolution> : // Keep the state and operations for DelegateScatterSearchSolutionCombinationMethod together.
    IScatterSearchSolutionCombinationMethod<TSolution> // Provide the IScatterSearchSolutionCombinationMethod<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for DelegateScatterSearchSolutionCombinationMethod within this type.
    private readonly ScatterSearchCombinationDelegate<TSolution> _combination; // Keep the combination as state owned by this type.

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="combination">Procedure used to combine selected reference points.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateScatterSearchSolutionCombinationMethod( // Creates an adapter around a caller-supplied callback.
        ScatterSearchCombinationDelegate<TSolution> combination) // Procedure used to combine selected reference points.
    { // Establish the initial state of DelegateScatterSearchSolutionCombinationMethod.
        _combination = // Set the combination for later work on this path.
            combination ?? // Compute the next combination from the following expression.
            throw new ArgumentNullException(nameof(combination)); // Supply the fallback when the preferred value is unavailable.
    } // Complete DelegateScatterSearchSolutionCombinationMethod construction after its initialization steps.

    /// <summary>Combines members of a reference subset into candidate solutions.</summary>
    /// <param name="subset">Subset of reference points selected for combination.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The candidates produced by the combination.</returns>
    public IEnumerable<TSolution> Combine( // Combines members of a reference subset into candidate solutions.
        ScatterSearchSubset<TSolution> subset, // Subset of reference points selected for combination.
        IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random) => // Run-owned random source available to the operation.
        _combination(subset, problem, random); // Produce the result of Combine from this expression.
} // End the scope of the members that make up DelegateScatterSearchSolutionCombinationMethod.
