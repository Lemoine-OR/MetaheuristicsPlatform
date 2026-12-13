using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Constructive;

/// <summary>
/// Per-run Reactive GRASP alpha controller following the Prais-Ribeiro probability update.
/// For minimization with strictly positive objective values,
/// q_i = z_best / A_i and p_i = q_i / sum_j q_j.
/// For maximization, the platform uses the sense-consistent mirrored ratio q_i = A_i / z_best.
/// </summary>
public sealed class PraisRibeiroReactiveAlphaController
{ // Keep the implementation and owned state for PraisRibeiroReactiveAlphaController within this type.
    private readonly double[] _alphas;
    private readonly double[] _probabilities;
    private readonly double[] _means;
    private readonly long[] _counts;
    private readonly OptimizationSense _sense;
    private readonly int _probabilityUpdatePeriod;

    private long _observations;
    private int _distinctObserved;
    private int _probabilityUpdates;
    private bool _hasBest;
    private double _bestObjective;

    /// <summary>Creates one isolated controller for an optimization run.</summary>
    public PraisRibeiroReactiveAlphaController( // Creates one isolated controller for an optimization run.
        IReadOnlyList<double> alphaValues,
        int probabilityUpdatePeriod,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    { // Establish the initial state of PraisRibeiroReactiveAlphaController.
        ArgumentNullException.ThrowIfNull(alphaValues);

        if (alphaValues.Count == 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Reactive GRASP requires at least one alpha value.",
                nameof(alphaValues));
        } // Continue into the operation only when the guard permits it.

        if (probabilityUpdatePeriod <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(probabilityUpdatePeriod));
        } // Continue into the operation only when the guard permits it.

        _alphas = new double[alphaValues.Count];
        _probabilities = new double[alphaValues.Count];
        _means = new double[alphaValues.Count];
        _counts = new long[alphaValues.Count];
        _sense = sense; // Update the objective direction for the current search step.
        _probabilityUpdatePeriod = probabilityUpdatePeriod;

        double uniform = 1.0 / alphaValues.Count;

        for (int i = 0; i < alphaValues.Count; i++)
        { // Process the current item selected by the i index.
            double alpha = alphaValues[i];

            if (!double.IsFinite(alpha) || alpha < 0.0 || alpha > 1.0)
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(alphaValues),
                    "Every Reactive GRASP alpha value must be finite and lie in [0,1].");
            } // Keep the validation failure inside the guard condition.

            for (int j = 0; j < i; j++)
            { // Process the current item selected by the j index.
                if (_alphas[j].Equals(alpha))
                { // Stop at the input or state boundary when the preceding guard fails.
                    throw new ArgumentException( // Fail before using arguments that violate the input contract.
                        "Reactive GRASP alpha values must be unique.",
                        nameof(alphaValues));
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

        double u = random.NextDouble();
        double cumulative = 0.0;

        for (int i = 0; i < _probabilities.Length - 1; i++)
        { // Process the current item selected by the i index.
            cumulative += _probabilities[i];

            if (u < cumulative)
            {
                return i;
            }
        } // Finish the current indexed update before advancing i.

        return _probabilities.Length - 1;
    } // Return the selected item or outcome before the caller applies the next update.

    /// <summary>
    /// Records the locally improved objective obtained with one alpha value.
    /// Probability recomputation is attempted periodically after every alpha has
    /// been observed at least once.
    /// </summary>
    public void Observe(
        int alphaIndex, // Use the caller's alpha index to scope this operation.
        double objective) // Use the objective value supplied by the caller.
    { // Limit intermediate state for Observe to the current operation.
        if ((uint)alphaIndex >= (uint)_alphas.Length)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(alphaIndex));
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(objective))
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(objective),
                "Reactive GRASP objective observations must be finite.");
        } // Keep the validation failure inside the guard condition.

        long count = ++_counts[alphaIndex];

        if (count == 1)
        { // Keep the work that requires this condition separate from its alternative.
            _distinctObserved++;
            _means[alphaIndex] = objective; // Store this step's value in the selected entry of _means.
        } // Finish the selected case before the common continuation.
        else // Select the alternative path when the preceding guard does not hold.
        { // Handle the complementary case after the preceding condition failed.
            _means[alphaIndex] += // Accumulate the contribution in the selected entry of _means.
                (objective - _means[alphaIndex]) / count;
        } // Finish the alternative path before continuing.

        if (!_hasBest ||
            _sense.IsBetter(
                objective, // Pass the objective value to IsBetter.
                _bestObjective)) // Pass the best objective recorded so far to IsBetter.
        { // Enter the replacement path only for a better objective under the configured sense.
            _bestObjective = objective; // Update the best objective recorded so far for the current search step.
            _hasBest = true;
        } // Keep the improvement update within the successful comparison branch.

        _observations++;

        if ((_observations % _probabilityUpdatePeriod) == 0 &&
            _distinctObserved == _alphas.Length)
        { // Apply the case selected by the size of the inputs or current state.
            RecomputeProbabilities();
        } // Finish processing the size-dependent case.
    } // Return control to the caller after Observe completes.

    private void RecomputeProbabilities()
    { // Limit intermediate state for RecomputeProbabilities to the current operation.
        if (!_hasBest)
        {
            return; // Exit this path before performing the remaining work of the operation.
        }

        if (!(_bestObjective > 0.0))
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "The canonical Prais-Ribeiro ratio update requires strictly positive objective values. " +
                "Use an objective transformation at the problem boundary when the natural objective can be zero or negative.");
        } // Continue into the operation only when the guard permits it.

        double qualitySum = 0.0;

        for (int i = 0; i < _means.Length; i++) // Visit each element of _means in index order.
        { // Process the current item selected by the i index.
            double average = _means[i];

            if (!(average > 0.0))
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "The canonical Prais-Ribeiro ratio update requires strictly positive per-alpha average objective values.");
            } // Continue into the operation only when the guard permits it.

            double quality =
                _sense == OptimizationSense.Minimize // Resolve quality using the condition that selects the appropriate value.
                    ? _bestObjective / average
                    : average / _bestObjective;

            if (!double.IsFinite(quality) || quality <= 0.0)
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Reactive GRASP produced an invalid Prais-Ribeiro quality weight.");
            } // Keep the validation failure inside the guard condition.

            _probabilities[i] = quality; // Store this step's value in the selected entry of _probabilities.
            qualitySum += quality;
        } // Finish the current indexed update before advancing i.

        if (!double.IsFinite(qualitySum) || qualitySum <= 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Reactive GRASP produced an invalid probability normalization constant.");
        } // Keep the validation failure inside the guard condition.

        double inverse = 1.0 / qualitySum;

        for (int i = 0; i < _probabilities.Length; i++) // Visit each element of _probabilities in index order.
        { // Process the current item selected by the i index.
            _probabilities[i] *= inverse; // Scale the selected entry of _probabilities in place.
        } // Finish the current indexed update before advancing i.

        _probabilityUpdates++;
    } // Return control to the caller after RecomputeProbabilities completes.
} // End the scope of the members that make up PraisRibeiroReactiveAlphaController.
