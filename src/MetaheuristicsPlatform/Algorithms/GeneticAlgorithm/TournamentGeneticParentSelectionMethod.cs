using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Keep the following types in the MetaheuristicsPlatform.Algorithms.GeneticAlgorithm namespace.

/// <summary>
/// Objective-sense symmetric tournament selection with sampling with replacement.
/// </summary>
public sealed class TournamentGeneticParentSelectionMethod<TSolution> : // Keep the state and operations for TournamentGeneticParentSelectionMethod together.
    IGeneticParentSelectionMethod<TSolution> // Provide the IGeneticParentSelectionMethod<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for TournamentGeneticParentSelectionMethod within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="tournamentSize">Number of candidates compared in a selection tournament.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public TournamentGeneticParentSelectionMethod( // Initializes the component with the supplied settings.
        int tournamentSize = 2) // Number of candidates compared in a selection tournament.
    { // Establish the initial state of TournamentGeneticParentSelectionMethod.
        if (tournamentSize < 2) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(tournamentSize)); // Stop this path and report the exception instead of returning a partial result.

        TournamentSize = tournamentSize; // Set the tournament size for later work on this path.
    } // Complete TournamentGeneticParentSelectionMethod construction after its initialization steps.

    /// <summary>Number of competitors compared in a tournament.</summary>
    public int TournamentSize { get; } // Number of competitors compared in a tournament.

    /// <summary>Selects a parent from the current genetic population.</summary>
    /// <param name="population">Population from which candidates may be selected.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The selected parent.</returns>
    public int SelectParent( // Selects a parent from the current genetic population.
        IReadOnlyList<GeneticPopulationMember<TSolution>> population, // Population from which candidates may be selected.
        OptimizationSense sense, // Direction in which objective values are compared.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        ArgumentNullException.ThrowIfNull(population); // Require the current candidate set before selecting or updating members.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (population.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Tournament selection requires a non-empty population.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(population)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        int bestIndex = // Keep the best index available while comparing subsequent candidates.
            random.NextInt32(population.Count); // Draw an integer from the current random source.

        for (int draw = 1; // Process the indexed range using draw to select the current entry.
             draw < TournamentSize; // Keep this pass within the range ending at TournamentSize.
             draw++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the draw index.
            int challengerIndex = // Record the challenger index for later lookup or update.
                random.NextInt32(population.Count); // Draw an integer from the current random source.

            if (sense.IsBetter( // Use the optimization direction to decide whether the proposed value improves the reference.
                    population[challengerIndex].Objective, // Read the objective value for IsBetter.
                    population[bestIndex].Objective)) // Read the objective value for IsBetter.
            { // Enter the replacement path only for a better objective under the configured sense.
                bestIndex = // Set the best index for later work on this path.
                    challengerIndex; // Use this value for the best index update.
            } // Keep the improvement update within the successful comparison branch.
        } // Finish the current indexed update before advancing draw.

        return bestIndex; // Pass the resulting best index back to the caller.
    } // Return the selected item or outcome before the caller applies the next update.
} // End the scope of the members that make up TournamentGeneticParentSelectionMethod.
