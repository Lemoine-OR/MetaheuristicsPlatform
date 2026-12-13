using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Memetic; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Memetic namespace.

/// <summary>Inputs available to a memetic local-search application policy.</summary>
public readonly record struct MemeticLocalSearchCandidateContext( // Keep the supplied values together in the MemeticLocalSearchCandidateContext record.
    int Generation, // Receive the generation through the int contract.
    int OffspringIndex, // Use the caller's offspring index to scope this operation.
    int OffspringRank, // Receive the offspring rank through the int contract.
    int OffspringCount, // Use the caller's offspring count to scope this operation.
    double Objective, // Receive the objective through the double contract.
    double BestObjective, // Receive the best objective through the double contract.
    int ConsecutiveNonImprovingGenerations, // Receive the consecutive non improving generations through the int contract.
    long LocalSearchInvocations, // Receive the local search invocations through the long contract.
    long SuccessfulLocalSearches); // Receive the successful local searches through the long contract.

/// <summary>Decision returned by a memetic local-search application policy.</summary>
public readonly record struct MemeticLocalSearchDecision( // Keep the supplied values together in the MemeticLocalSearchDecision record.
    bool Apply, // Receive the apply through the bool contract.
    double Probability); // Receive the probability through the double contract.

/// <summary>
/// Chooses which newly generated population members receive local improvement.
/// Policies are representation independent and can therefore be reused by later
/// population engines.
/// </summary>
public interface IMemeticLocalSearchPolicy // Define the contract that implementations of IMemeticLocalSearchPolicy must supply.
{ // Keep the implementation and owned state for IMemeticLocalSearchPolicy within this type.
    /// <summary>Identifier exposed by the component for lookup and reporting.</summary>
    string Id { get; } // Identifier exposed by the component for lookup and reporting.

    /// <summary>Whether the policy requires objective ranking of the offspring block.</summary>
    bool RequiresRanking { get; } // Whether the policy requires objective ranking of the offspring block.

    /// <summary>Computes the policy decision from the current state and run-owned random source.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The decision selected by the policy.</returns>
    MemeticLocalSearchDecision Decide( // Computes the policy decision from the current state and run-owned random source.
        in MemeticLocalSearchCandidateContext context, // Search state used by this operation.
        IRandomSource random); // Run-owned random source available to the operation.
} // End the scope of the members that make up IMemeticLocalSearchPolicy.

/// <summary>Applies local search to every newly generated offspring.</summary>
public sealed class EveryOffspringMemeticLocalSearchPolicy : // Keep the state and operations for EveryOffspringMemeticLocalSearchPolicy together.
    IMemeticLocalSearchPolicy // Provide the IMemeticLocalSearchPolicy contract through this implementation.
{ // Keep the implementation and owned state for EveryOffspringMemeticLocalSearchPolicy within this type.
    /// <summary>Identifier exposed by the component for lookup and reporting.</summary>
    public string Id => // Expose the id through this member.
        MemeticAlgorithmComponentIds.EveryOffspring; // Resolve the value returned as the id.

    /// <summary>Whether the policy requires objective ranking of the offspring block.</summary>
    public bool RequiresRanking => false; // Whether the policy requires objective ranking of the offspring block.

    /// <summary>Computes the policy decision from the current state and run-owned random source.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The decision selected by the policy.</returns>
    public MemeticLocalSearchDecision Decide( // Computes the policy decision from the current state and run-owned random source.
        in MemeticLocalSearchCandidateContext context, // Search state used by this operation.
        IRandomSource random) => // Run-owned random source available to the operation.
        new(true, 1.0); // Produce the result of Decide from this expression.
} // End the scope of the members that make up EveryOffspringMemeticLocalSearchPolicy.

/// <summary>
/// Applies local search to all offspring every <c>Period</c> generations.
/// Generation numbering starts at one.
/// </summary>
public sealed class PeriodicMemeticLocalSearchPolicy : // Keep the state and operations for PeriodicMemeticLocalSearchPolicy together.
    IMemeticLocalSearchPolicy // Provide the IMemeticLocalSearchPolicy contract through this implementation.
{ // Keep the implementation and owned state for PeriodicMemeticLocalSearchPolicy within this type.
    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="period">Interval between applications of the periodic policy.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public PeriodicMemeticLocalSearchPolicy( // Creates the policy with the supplied configuration.
        int period) // Interval between applications of the periodic policy.
    { // Establish the initial state of PeriodicMemeticLocalSearchPolicy.
        if (period <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(period)); // Stop this path and report the exception instead of returning a partial result.

        Period = period; // Set the period for later work on this path.
    } // Complete PeriodicMemeticLocalSearchPolicy construction after its initialization steps.

    /// <summary>Interval between applications of the periodic policy.</summary>
    public int Period { get; } // Interval between applications of the periodic policy.

    /// <summary>Identifier exposed by the component for lookup and reporting.</summary>
    public string Id => // Expose the id through this member.
        MemeticAlgorithmComponentIds.Periodic; // Resolve the value returned as the id.

    /// <summary>Whether the policy requires objective ranking of the offspring block.</summary>
    public bool RequiresRanking => false; // Whether the policy requires objective ranking of the offspring block.

    /// <summary>Computes the policy decision from the current state and run-owned random source.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The decision selected by the policy.</returns>
    public MemeticLocalSearchDecision Decide( // Computes the policy decision from the current state and run-owned random source.
        in MemeticLocalSearchCandidateContext context, // Search state used by this operation.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Prepare the local state needed to produce the result of Decide.
        bool apply = // Keep the apply local to the operation that uses it below.
            context.Generation % Period == 0; // Provide the initial value for the apply.

        return new( // Package the values below in the result type declared by this method.
            apply, // Supply apply as input 1 to the enclosing constructor.
            apply ? 1.0 : 0.0); // Select the argument value according to the condition of this call path.
    } // End Decide after resolving its result or failure path.
} // End the scope of the members that make up PeriodicMemeticLocalSearchPolicy.

/// <summary>Applies local search independently with a fixed probability.</summary>
public sealed class ProbabilisticMemeticLocalSearchPolicy : // Keep the state and operations for ProbabilisticMemeticLocalSearchPolicy together.
    IMemeticLocalSearchPolicy // Provide the IMemeticLocalSearchPolicy contract through this implementation.
{ // Keep the implementation and owned state for ProbabilisticMemeticLocalSearchPolicy within this type.
    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="probability">Probability with which the policy attempts the operation.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public ProbabilisticMemeticLocalSearchPolicy( // Creates the policy with the supplied configuration.
        double probability) // Probability with which the policy attempts the operation.
    { // Establish the initial state of ProbabilisticMemeticLocalSearchPolicy.
        if (!double.IsFinite(probability) || // Reject the invalid input or state before the remaining operation can use it.
            probability < 0.0 || // Allow this condition as an alternative to the preceding predicate.
            probability > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(probability)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        Probability = probability; // Set the probability for later work on this path.
    } // Complete ProbabilisticMemeticLocalSearchPolicy construction after its initialization steps.

    /// <summary>Probability used by the selection or activation policy.</summary>
    public double Probability { get; } // Probability used by the selection or activation policy.

    /// <summary>Identifier exposed by the component for lookup and reporting.</summary>
    public string Id => // Expose the id through this member.
        MemeticAlgorithmComponentIds.Probabilistic; // Resolve the value returned as the id.

    /// <summary>Whether the policy requires objective ranking of the offspring block.</summary>
    public bool RequiresRanking => false; // Whether the policy requires objective ranking of the offspring block.

    /// <summary>Computes the policy decision from the current state and run-owned random source.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The decision selected by the policy.</returns>
    public MemeticLocalSearchDecision Decide( // Computes the policy decision from the current state and run-owned random source.
        in MemeticLocalSearchCandidateContext context, // Search state used by this operation.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Prepare the local state needed to produce the result of Decide.
        if (Probability <= 0.0) // Enter this case when the value reaches the lower side of the comparison boundary.
            return new(false, 0.0); // Package the values below in the result type declared by this method.

        if (Probability >= 1.0) // Enter this case when the value reaches the upper side of the comparison boundary.
            return new(true, 1.0); // Package the values below in the result type declared by this method.

        return new( // Package the values below in the result type declared by this method.
            random.NextDouble() < Probability, // Draw the stochastic input from the current random source.
            Probability); // Supply Probability as input 2 to the enclosing constructor.
    } // End Decide after resolving its result or failure path.
} // End the scope of the members that make up ProbabilisticMemeticLocalSearchPolicy.

/// <summary>
/// Applies local search to the best objective-ranked fraction of newly generated
/// offspring. Elites copied from the preceding generation are excluded by the engine.
/// </summary>
public sealed class TopFractionMemeticLocalSearchPolicy : // Keep the state and operations for TopFractionMemeticLocalSearchPolicy together.
    IMemeticLocalSearchPolicy // Provide the IMemeticLocalSearchPolicy contract through this implementation.
{ // Keep the implementation and owned state for TopFractionMemeticLocalSearchPolicy within this type.
    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="fraction">Fraction of eligible candidates selected by the policy.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public TopFractionMemeticLocalSearchPolicy( // Creates the policy with the supplied configuration.
        double fraction) // Fraction of eligible candidates selected by the policy.
    { // Establish the initial state of TopFractionMemeticLocalSearchPolicy.
        if (!double.IsFinite(fraction) || // Reject the invalid input or state before the remaining operation can use it.
            fraction <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            fraction > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(fraction)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        Fraction = fraction; // Set the fraction for later work on this path.
    } // Complete TopFractionMemeticLocalSearchPolicy construction after its initialization steps.

    /// <summary>The fraction of the ranked population selected for local search.</summary>
    public double Fraction { get; } // The fraction of the ranked population selected for local search.

    /// <summary>Identifier exposed by the component for lookup and reporting.</summary>
    public string Id => // Expose the id through this member.
        MemeticAlgorithmComponentIds.TopFraction; // Resolve the value returned as the id.

    /// <summary>Whether the policy requires objective ranking of the offspring block.</summary>
    public bool RequiresRanking => true; // Whether the policy requires objective ranking of the offspring block.

    /// <summary>Computes the policy decision from the current state and run-owned random source.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The decision selected by the policy.</returns>
    public MemeticLocalSearchDecision Decide( // Computes the policy decision from the current state and run-owned random source.
        in MemeticLocalSearchCandidateContext context, // Search state used by this operation.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Prepare the local state needed to produce the result of Decide.
        int selected = // Keep the selected local to the operation that uses it below.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                1, // Use this as the first value in the max comparison.
                (int)Math.Ceiling( // Compare against this second value before choosing the max.
                    context.OffspringCount * // Use this value as a factor in the product.
                    Fraction)); // Use the fraction as a factor in the product.

        bool apply = // Keep the apply local to the operation that uses it below.
            context.OffspringRank < selected; // Provide the initial value for the apply.

        return new( // Package the values below in the result type declared by this method.
            apply, // Supply apply as input 1 to the enclosing constructor.
            apply ? 1.0 : 0.0); // Select the argument value according to the condition of this call path.
    } // End Decide after resolving its result or failure path.
} // End the scope of the members that make up TopFractionMemeticLocalSearchPolicy.

/// <summary>
/// Linearly increases local-search pressure as the number of consecutive generations
/// without a global improvement approaches <c>StagnationWindow</c>.
/// </summary>
public sealed class StagnationAdaptiveMemeticLocalSearchPolicy : // Keep the state and operations for StagnationAdaptiveMemeticLocalSearchPolicy together.
    IMemeticLocalSearchPolicy // Provide the IMemeticLocalSearchPolicy contract through this implementation.
{ // Keep the implementation and owned state for StagnationAdaptiveMemeticLocalSearchPolicy within this type.
    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="minimumProbability">Lower endpoint of the adaptive probability range.</param>
    /// <param name="maximumProbability">Upper endpoint of the adaptive probability range.</param>
    /// <param name="stagnationWindow">Number of non-improving steps considered by the stagnation policy.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public StagnationAdaptiveMemeticLocalSearchPolicy( // Creates the policy with the supplied configuration.
        double minimumProbability = 0.1, // Lower endpoint of the adaptive probability range.
        double maximumProbability = 1.0, // Upper endpoint of the adaptive probability range.
        int stagnationWindow = 10) // Number of non-improving steps considered by the stagnation policy.
    { // Establish the initial state of StagnationAdaptiveMemeticLocalSearchPolicy.
        if (!double.IsFinite(minimumProbability) || // Reject the invalid input or state before the remaining operation can use it.
            minimumProbability < 0.0 || // Allow this condition as an alternative to the preceding predicate.
            minimumProbability > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(minimumProbability)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(maximumProbability) || // Reject the invalid input or state before the remaining operation can use it.
            maximumProbability < minimumProbability || // Allow this condition as an alternative to the preceding predicate.
            maximumProbability > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(maximumProbability)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (stagnationWindow <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(stagnationWindow)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        MinimumProbability = minimumProbability; // Set the minimum probability for later work on this path.
        MaximumProbability = maximumProbability; // Set the maximum probability for later work on this path.
        StagnationWindow = stagnationWindow; // Set the stagnation window for later work on this path.
    } // Complete StagnationAdaptiveMemeticLocalSearchPolicy construction after its initialization steps.

    /// <summary>Lower bound of the adaptive probability range.</summary>
    public double MinimumProbability { get; } // Lower bound of the adaptive probability range.

    /// <summary>Upper bound of the adaptive probability range.</summary>
    public double MaximumProbability { get; } // Upper bound of the adaptive probability range.

    /// <summary>Number of non-improving steps considered by the stagnation rule.</summary>
    public int StagnationWindow { get; } // Number of non-improving steps considered by the stagnation rule.

    /// <summary>Identifier exposed by the component for lookup and reporting.</summary>
    public string Id => // Expose the id through this member.
        MemeticAlgorithmComponentIds.AdaptiveStagnation; // Resolve the value returned as the id.

    /// <summary>Whether the policy requires objective ranking of the offspring block.</summary>
    public bool RequiresRanking => false; // Whether the policy requires objective ranking of the offspring block.

    /// <summary>Computes the policy decision from the current state and run-owned random source.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The decision selected by the policy.</returns>
    public MemeticLocalSearchDecision Decide( // Computes the policy decision from the current state and run-owned random source.
        in MemeticLocalSearchCandidateContext context, // Search state used by this operation.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Prepare the local state needed to produce the result of Decide.
        double pressure = // Keep the pressure local to the operation that uses it below.
            Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                1.0, // Use this as the first value in the min comparison.
                (double)context.ConsecutiveNonImprovingGenerations / // Compare against this second value before choosing the min.
                StagnationWindow); // Use this denominator to scale the numerator.

        double probability = // Keep the probability local to the operation that uses it below.
            MinimumProbability + // Include the minimum probability in the accumulated sum.
            (MaximumProbability - MinimumProbability) * // Use this value as a factor in the product.
            pressure; // Use the pressure as a factor in the product.

        if (probability <= 0.0) // Enter this case when the value reaches the lower side of the comparison boundary.
            return new(false, 0.0); // Package the values below in the result type declared by this method.

        if (probability >= 1.0) // Enter this case when the value reaches the upper side of the comparison boundary.
            return new(true, 1.0); // Package the values below in the result type declared by this method.

        return new( // Package the values below in the result type declared by this method.
            random.NextDouble() < probability, // Draw the stochastic input from the current random source.
            probability); // Supply probability as input 2 to the enclosing constructor.
    } // End Decide after resolving its result or failure path.
} // End the scope of the members that make up StagnationAdaptiveMemeticLocalSearchPolicy.
