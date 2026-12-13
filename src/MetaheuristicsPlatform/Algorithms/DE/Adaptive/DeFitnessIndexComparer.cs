using MetaheuristicsPlatform.Algorithms.DE.State; // Bring the MetaheuristicsPlatform.Algorithms.DE.State contracts into scope for this file.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// Deterministic current-fitness index comparer for p-best ranking.
/// Ties are broken by population index.
/// </summary>
internal sealed class DeFitnessIndexComparer : // Keep the state and operations for DeFitnessIndexComparer together.
    IComparer<int> // Provide the IComparer<int> contract through this implementation.
{ // Keep the implementation and owned state for DeFitnessIndexComparer within this type.
    private readonly DePopulationBuffers _population; // Keep the population as state owned by this type.
    private readonly OptimizationSense _sense; // Keep the sense as state owned by this type.

    internal DeFitnessIndexComparer( // Initialize a DeFitnessIndexComparer with the state supplied by its caller.
        DePopulationBuffers population, // Use the parent population supplied by the caller.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Establish the initial state of DeFitnessIndexComparer.
        _population = // Update the parent population for the current search step.
            population ?? // Compute the next population from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(population)); // Use the value computed by nameof as an input to ArgumentNullException.

        _sense = sense; // Update the objective direction for the current search step.
    } // Complete DeFitnessIndexComparer construction after its initialization steps.

    public int Compare( // Expose the result of compare through the int contract.
        int left, // Receive the left through the int contract.
        int right) // Receive the right through the int contract.
    { // Prepare the local state needed to produce the result of Compare.
        if (left == right) // Apply the case that requires these values to match.
        { // Resolve this case immediately instead of running the rest of the operation.
            return 0; // Return the ordering result selected by the comparison above.
        } // Continue into the remaining work only when this early-return condition does not hold.

        double leftFitness = // Keep the left fitness local to the operation that uses it below.
            _population.GetFitness(left); // Use the result of GetFitness as the left fitness for subsequent work.

        double rightFitness = // Keep the right fitness local to the operation that uses it below.
            _population.GetFitness(right); // Use the result of GetFitness as the right fitness for subsequent work.

        if (_sense.IsBetter( // Use the predicate's outcome to decide whether to enter the guarded work.
                leftFitness, // Supply leftFitness as input 1 to IsBetter.
                rightFitness)) // Supply rightFitness as input 2 to IsBetter.
        { // Enter the replacement path only for a better objective under the configured sense.
            return -1; // Return the signed result selected by this branch.
        } // Keep the improvement update within the successful comparison branch.

        if (_sense.IsBetter( // Use the predicate's outcome to decide whether to enter the guarded work.
                rightFitness, // Supply rightFitness as input 1 to IsBetter.
                leftFitness)) // Supply leftFitness as input 2 to IsBetter.
        { // Enter the replacement path only for a better objective under the configured sense.
            return 1; // Return the ordering result selected by the comparison above.
        } // Keep the improvement update within the successful comparison branch.

        return left.CompareTo(right); // Return the result produced by CompareTo directly to the caller.
    } // End Compare after resolving its result or failure path.
} // End the scope of the members that make up DeFitnessIndexComparer.