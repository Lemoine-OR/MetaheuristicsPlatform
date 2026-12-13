using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Constructive; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constructive namespace.

/// <summary>
/// Per-run Reactive GRASP alpha controller following the Prais-Ribeiro probability update.
/// For minimization with strictly positive objective values,
/// q_i = z_best / A_i and p_i = q_i / sum_j q_j.
/// For maximization, the platform uses the sense-consistent mirrored ratio q_i = A_i / z_best.
/// </summary>
public sealed class PraisRibeiroReactiveAlphaController // Keep the state and operations for PraisRibeiroReactiveAlphaController together.
{ // Keep the implementation and owned state for PraisRibeiroReactiveAlphaController within this type.
    private readonly double[] _alphas; // Keep the alphas as state owned by this type.
    private readonly double[] _probabilities; // Keep the probabilities as state owned by this type.
    private readonly double[] _means; // Keep the means as state owned by this type.
    private readonly long[] _counts; // Keep the counts as state owned by this type.
    private readonly OptimizationSense _sense; // Keep the sense as state owned by this type.
    private readonly int _probabilityUpdatePeriod; // Keep the probability update period as state owned by this type.

    private long _observations; // Keep the observations as state owned by this type.
    private int _distinctObserved; // Keep the distinct observed as state owned by this type.
    private int _probabilityUpdates; // Keep the probability updates as state owned by this type.
    private bool _hasBest; // Keep the has best as state owned by this type.
    private double _bestObjective; // Keep the best objective as state owned by this type.

    /// <summary>Creates one isolated controller for an optimization run.</summary>
    public PraisRibeiroReactiveAlphaController( // Creates one isolated controller for an optimization run.
        IReadOnlyList<double> alphaValues, // Receive the alpha values through the IReadOnlyList<double> contract.
        int probabilityUpdatePeriod, // Receive the probability update period through the int contract.
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Establish the initial state of PraisRibeiroReactiveAlphaController.
        ArgumentNullException.ThrowIfNull(alphaValues); // Apply the ThrowIfNull guard before using the current inputs.

        if (alphaValues.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Reactive GRASP requires at least one alpha value.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(alphaValues)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        if (probabilityUpdatePeriod <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(probabilityUpdatePeriod)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        _alphas = new double[alphaValues.Count]; // Set the alphas for later work on this path.
        _probabilities = new double[alphaValues.Count]; // Set the probabilities for later work on this path.
        _means = new double[alphaValues.Count]; // Set the means for later work on this path.
        _counts = new long[alphaValues.Count]; // Set the counts for later work on this path.
        _sense = sense; // Update the objective direction for the current search step.
        _probabilityUpdatePeriod = probabilityUpdatePeriod; // Set the probability update period for later work on this path.

        double uniform = 1.0 / alphaValues.Count; // Keep the uniform local to the operation that uses it below.

        for (int i = 0; i < alphaValues.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            double alpha = alphaValues[i]; // Keep the alpha local to the operation that uses it below.

            if (!double.IsFinite(alpha) || alpha < 0.0 || alpha > 1.0) // Reject the invalid input or state before the remaining operation can use it.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(alphaValues), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                    "Every Reactive GRASP alpha value must be finite and lie in [0,1]."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
            } // Keep the validation failure inside the guard condition.

            for (int j = 0; j < i; j++) // Process the indexed range using j to select the current entry.
            { // Process the current item selected by the j index.
                if (_alphas[j].Equals(alpha)) // Reject the invalid input or state before the remaining operation can use it.
                { // Stop at the input or state boundary when the preceding guard fails.
                    throw new ArgumentException( // Fail before using arguments that violate the input contract.
                        "Reactive GRASP alpha values must be unique.", // Supply this fixed value at argument 1 of ArgumentException.
                        nameof(alphaValues)); // Use the value computed by nameof as an input to ArgumentException.
                } // Continue into the operation only when the guard permits it.
            } // Finish the current indexed update before advancing j.

            _alphas[i] = alpha; // Store this step's value in the selected entry of _alphas.
            _probabilities[i] = uniform; // Store this step's value in the selected entry of _probabilities.
        } // Finish the current indexed update before advancing i.

        _bestObjective = sense.WorstValue(); // Update the best objective recorded so far for the current search step.
    } // Complete PraisRibeiroReactiveAlphaController construction after its initialization steps.

    /// <summary>Number of configured discrete alpha values.</summary>
    public int Count => _alphas.Length; // Number of configured discrete alpha values.

    /// <summary>Number of distinct alpha values observed at least once.</summary>
    public int DistinctObserved => _distinctObserved; // Number of distinct alpha values observed at least once.

    /// <summary>Number of successful probability-vector recomputations.</summary>
    public int ProbabilityUpdates => _probabilityUpdates; // Number of successful probability-vector recomputations.

    /// <summary>Returns an alpha value by stable controller index.</summary>
    public double GetAlpha(int index) => _alphas[index]; // Returns an alpha value by stable controller index.

    /// <summary>Returns the current selection probability of an alpha index.</summary>
    public double GetProbability(int index) => _probabilities[index]; // Returns the current selection probability of an alpha index.

    /// <summary>Selects an alpha index from the current discrete probability distribution.</summary>
    public int SelectAlphaIndex(IRandomSource random) // Selects an alpha index from the current discrete probability distribution.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        double u = random.NextDouble(); // Keep the u local to the operation that uses it below.
        double cumulative = 0.0; // Keep the cumulative local to the operation that uses it below.

        for (int i = 0; i < _probabilities.Length - 1; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            cumulative += _probabilities[i]; // Accumulate this contribution in the cumulative.

            if (u < cumulative) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Resolve this case immediately instead of running the rest of the operation.
                return i; // Return the i established by this path.
            } // Continue into the remaining work only when this early-return condition does not hold.
        } // Finish the current indexed update before advancing i.

        return _probabilities.Length - 1; // Return the computed value without retaining local intermediate state.
    } // Return the selected item or outcome before the caller applies the next update.

    /// <summary>
    /// Records the locally improved objective obtained with one alpha value.
    /// Probability recomputation is attempted periodically after every alpha has
    /// been observed at least once.
    /// </summary>
    public void Observe( // Perform observe using the supplied inputs.
        int alphaIndex, // Use the caller's alpha index to scope this operation.
        double objective) // Use the objective value supplied by the caller.
    { // Limit intermediate state for Observe to the current operation.
        if ((uint)alphaIndex >= (uint)_alphas.Length) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(alphaIndex)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(objective)) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(objective), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "Reactive GRASP objective observations must be finite."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        long count = ++_counts[alphaIndex]; // Keep the count local to the operation that uses it below.

        if (count == 1) // Apply the case that requires these values to match.
        { // Keep the work that requires this condition separate from its alternative.
            _distinctObserved++; // Advance the distinct observed after processing the current value.
            _means[alphaIndex] = objective; // Store this step's value in the selected entry of _means.
        } // Finish the selected case before the common continuation.
        else // Select the alternative path when the preceding guard does not hold.
        { // Handle the complementary case after the preceding condition failed.
            _means[alphaIndex] += // Accumulate the contribution in the selected entry of _means.
                (objective - _means[alphaIndex]) / count; // Compute the next selected buffer entry from the following expression.
        } // Finish the alternative path before continuing.

        if (!_hasBest || // Take this branch when any of the stated alternatives holds.
            _sense.IsBetter( // Allow this alternative condition to satisfy the check.
                objective, // Pass the objective value to IsBetter.
                _bestObjective)) // Pass the best objective recorded so far to IsBetter.
        { // Enter the replacement path only for a better objective under the configured sense.
            _bestObjective = objective; // Update the best objective recorded so far for the current search step.
            _hasBest = true; // Set the has best for later work on this path.
        } // Keep the improvement update within the successful comparison branch.

        _observations++; // Advance the observations after processing the current value.

        if ((_observations % _probabilityUpdatePeriod) == 0 && // Require all the stated predicates before taking this branch.
            _distinctObserved == _alphas.Length) // Require this additional predicate before entering the guarded branch.
        { // Apply the case selected by the size of the inputs or current state.
            RecomputeProbabilities(); // Perform the recompute probabilities operation before continuing with this path.
        } // Finish processing the size-dependent case.
    } // Return control to the caller after Observe completes.

    private void RecomputeProbabilities() // Perform recompute probabilities using the supplied inputs.
    { // Limit intermediate state for RecomputeProbabilities to the current operation.
        if (!_hasBest) // Handle the case rejected by the predicate.
        { // Resolve this case immediately instead of running the rest of the operation.
            return; // Exit this path before performing the remaining work of the operation.
        } // Continue into the remaining work only when this early-return condition does not hold.

        if (!(_bestObjective > 0.0)) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "The canonical Prais-Ribeiro ratio update requires strictly positive objective values. " + // Include this value in the accumulated sum.
                "Use an objective transformation at the problem boundary when the natural objective can be zero or negative."); // Include this value in the accumulated sum.
        } // Continue into the operation only when the guard permits it.

        double qualitySum = 0.0; // Keep the quality sum local to the operation that uses it below.

        for (int i = 0; i < _means.Length; i++) // Visit each element of _means in index order.
        { // Process the current item selected by the i index.
            double average = _means[i]; // Keep the average local to the operation that uses it below.

            if (!(average > 0.0)) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The canonical Prais-Ribeiro ratio update requires strictly positive per-alpha average objective values."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Continue into the operation only when the guard permits it.

            double quality = // Keep the quality local to the operation that uses it below.
                _sense == OptimizationSense.Minimize // Resolve quality using the condition that selects the appropriate value.
                    ? _bestObjective / average // Use this value when the preceding condition holds.
                    : average / _bestObjective; // Use this alternative when the preceding condition fails.

            if (!double.IsFinite(quality) || quality <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Reactive GRASP produced an invalid Prais-Ribeiro quality weight."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.

            _probabilities[i] = quality; // Store this step's value in the selected entry of _probabilities.
            qualitySum += quality; // Accumulate this contribution in the quality sum.
        } // Finish the current indexed update before advancing i.

        if (!double.IsFinite(qualitySum) || qualitySum <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Reactive GRASP produced an invalid probability normalization constant."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.

        double inverse = 1.0 / qualitySum; // Keep the inverse local to the operation that uses it below.

        for (int i = 0; i < _probabilities.Length; i++) // Visit each element of _probabilities in index order.
        { // Process the current item selected by the i index.
            _probabilities[i] *= inverse; // Scale the selected entry of _probabilities in place.
        } // Finish the current indexed update before advancing i.

        _probabilityUpdates++; // Advance the probability updates after processing the current value.
    } // Return control to the caller after RecomputeProbabilities completes.
} // End the scope of the members that make up PraisRibeiroReactiveAlphaController.
