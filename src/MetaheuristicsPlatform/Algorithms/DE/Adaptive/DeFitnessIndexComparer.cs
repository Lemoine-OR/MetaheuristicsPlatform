using MetaheuristicsPlatform.Algorithms.DE.State;
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Keep adaptive differential evolution variants with their parameter policies.

/// <summary>
/// Deterministic current-fitness index comparer for p-best ranking.
/// Ties are broken by population index.
/// </summary>
internal sealed class DeFitnessIndexComparer :
    IComparer<int>
{ // Keep the implementation and owned state for DeFitnessIndexComparer within this type.
    private readonly DePopulationBuffers _population;
    private readonly OptimizationSense _sense;

    internal DeFitnessIndexComparer(
        DePopulationBuffers population, // Use the parent population supplied by the caller.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Establish the initial state of DeFitnessIndexComparer.
        _population = // Update the parent population for the current search step.
            population ??
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(population)); // Use the value computed by nameof as an input to ArgumentNullException.

        _sense = sense; // Update the objective direction for the current search step.
    } // Complete DeFitnessIndexComparer construction after its initialization steps.

    public int Compare(
        int left, // Receive the left through the int contract.
        int right) // Receive the right through the int contract.
    { // Prepare the local state needed to produce the result of Compare.
        if (left == right) // Apply the case that requires these values to match.
        { // Resolve this case immediately instead of running the rest of the operation.
            return 0;
        } // Continue into the remaining work only when this early-return condition does not hold.

        double leftFitness =
            _population.GetFitness(left);

        double rightFitness =
            _population.GetFitness(right);

        if (_sense.IsBetter(
                leftFitness,
                rightFitness))
        { // Enter the replacement path only for a better objective under the configured sense.
            return -1;
        } // Keep the improvement update within the successful comparison branch.

        if (_sense.IsBetter(
                rightFitness,
                leftFitness))
        { // Enter the replacement path only for a better objective under the configured sense.
            return 1;
        } // Keep the improvement update within the successful comparison branch.

        return left.CompareTo(right);
    } // End Compare after resolving its result or failure path.
} // End the scope of the members that make up DeFitnessIndexComparer.