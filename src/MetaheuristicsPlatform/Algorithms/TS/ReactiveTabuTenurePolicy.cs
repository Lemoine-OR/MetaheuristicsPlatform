namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>
/// Reactive prohibition-period controller based on Battiti and Tecchiolli (1994).
/// </summary>
/// <remarks>
/// The original Reactive Tabu Search learns the prohibition period from repetitions:
/// it grows when cycles are detected, decreases when repetition evidence disappears,
/// and requests an escape phase when repetitions persist. The exact numerical reaction
/// constants are problem/configuration choices, so this implementation exposes them rather
/// than pretending that one universal set of constants was prescribed by the paper.
/// </remarks>
public sealed class ReactiveTabuTenurePolicy : IReactiveTabuTenurePolicy
{ // Keep the implementation and owned state for ReactiveTabuTenurePolicy within this type.
    private readonly int _minimumTenure;
    private readonly int _maximumTenure;
    private readonly double _increaseFactor;
    private readonly double _decreaseFactor;
    private readonly int _decreaseAfterIterationsWithoutRepetition;
    private readonly double _cycleMovingAverageAlpha;
    private readonly int _diversificationRepetitionThreshold;
    private readonly double _diversificationCycleMultiplier;
    private readonly int _maximumDiversificationMoves;

    private long _lastRepetitionIteration = -1;
    private long _lastDecreaseIteration;
    private int _repetitionsSinceDiversification;

    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="initialTenure">Tenure used when the reactive policy starts.</param>
    /// <param name="minimumTenure">Lower bound on the configured tabu tenure.</param>
    /// <param name="maximumTenure">Upper bound on the configured tabu tenure.</param>
    /// <param name="increaseFactor">Multiplier used when the policy increases tenure.</param>
    /// <param name="decreaseFactor">Multiplier used when the policy reduces tenure.</param>
    /// <param name="decreaseAfterIterationsWithoutRepetition">Number of non-repeating iterations required before reducing tenure.</param>
    /// <param name="cycleMovingAverageAlpha">Weight given to the latest observation in the cycle-length estimate.</param>
    /// <param name="diversificationRepetitionThreshold">Repetition threshold that can trigger diversification.</param>
    /// <param name="diversificationCycleMultiplier">Multiplier that converts cycle length into a diversification budget.</param>
    /// <param name="maximumDiversificationMoves">Upper bound on the number of moves in one diversification phase.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public ReactiveTabuTenurePolicy( // Creates the policy with the supplied configuration.
        int initialTenure = 1, // Tenure used when the reactive policy starts.
        int minimumTenure = 1, // Lower bound on the configured tabu tenure.
        int maximumTenure = 128, // Upper bound on the configured tabu tenure.
        double increaseFactor = 1.3, // Multiplier used when the policy increases tenure.
        double decreaseFactor = 0.9, // Multiplier used when the policy reduces tenure.
        int decreaseAfterIterationsWithoutRepetition = 100, // Number of non-repeating iterations required before reducing tenure.
        double cycleMovingAverageAlpha = 0.1, // Weight given to the latest observation in the cycle-length estimate.
        int diversificationRepetitionThreshold = 3, // Repetition threshold that can trigger diversification.
        double diversificationCycleMultiplier = 1.0, // Multiplier that converts cycle length into a diversification budget.
        int maximumDiversificationMoves = 10_000) // Upper bound on the number of moves in one diversification phase.
    { // Establish the initial state of ReactiveTabuTenurePolicy.
        if (minimumTenure <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(minimumTenure));
        } // Continue into the operation only when the guard permits it.

        if (maximumTenure < minimumTenure)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(maximumTenure));
        } // Continue into the operation only when the guard permits it.

        if (initialTenure < minimumTenure || initialTenure > maximumTenure)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(initialTenure));
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(increaseFactor) || increaseFactor <= 1.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(increaseFactor));
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(decreaseFactor) ||
            decreaseFactor <= 0.0 ||
            decreaseFactor >= 1.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(decreaseFactor));
        } // Keep the validation failure inside the guard condition.

        if (decreaseAfterIterationsWithoutRepetition <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(decreaseAfterIterationsWithoutRepetition));
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(cycleMovingAverageAlpha) ||
            cycleMovingAverageAlpha <= 0.0 ||
            cycleMovingAverageAlpha > 1.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(cycleMovingAverageAlpha));
        } // Keep the validation failure inside the guard condition.

        if (diversificationRepetitionThreshold <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(diversificationRepetitionThreshold));
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(diversificationCycleMultiplier) ||
            diversificationCycleMultiplier <= 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(diversificationCycleMultiplier));
        } // Keep the validation failure inside the guard condition.

        if (maximumDiversificationMoves <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(maximumDiversificationMoves));
        } // Continue into the operation only when the guard permits it.

        CurrentTenure = initialTenure;
        _minimumTenure = minimumTenure;
        _maximumTenure = maximumTenure;
        _increaseFactor = increaseFactor;
        _decreaseFactor = decreaseFactor;
        _decreaseAfterIterationsWithoutRepetition =
            decreaseAfterIterationsWithoutRepetition;
        _cycleMovingAverageAlpha = cycleMovingAverageAlpha;
        _diversificationRepetitionThreshold =
            diversificationRepetitionThreshold;
        _diversificationCycleMultiplier =
            diversificationCycleMultiplier;
        _maximumDiversificationMoves =
            maximumDiversificationMoves;
    } // Complete ReactiveTabuTenurePolicy construction after its initialization steps.

    /// <summary>Tabu tenure currently used by the policy.</summary>
    public int CurrentTenure { get; private set; } // Tabu tenure currently used by the policy.

    /// <summary>Moving estimate of the length of repetition cycles.</summary>
    public double MovingAverageCycleLength { get; private set; } // Moving estimate of the length of repetition cycles.

    /// <summary>Number of previously visited configurations detected by the policy.</summary>
    public long RepetitionsObserved { get; private set; } // Number of previously visited configurations detected by the policy.

    /// <summary>Processes repetition feedback and adjusts the tenure and diversification state.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <returns>The tenure and any diversification request.</returns>
    public ReactiveTabuReaction Observe( // Processes repetition feedback and adjusts the tenure and diversification state.
        in ReactiveTabuTenureContext context) // Search state used by this operation.
    { // Prepare the local state needed to produce the result of Observe.
        bool tenureChanged = false;

        if (context.Repetition.IsRepetition)
        { // Keep the work that requires this condition separate from its alternative.
            RepetitionsObserved++;
            _repetitionsSinceDiversification++;
            _lastRepetitionIteration = context.Iteration;

            double cycleLength = context.Repetition.CycleLength;
            MovingAverageCycleLength =
                MovingAverageCycleLength <= 0.0
                    ? cycleLength
                    : (_cycleMovingAverageAlpha * cycleLength) +
                      ((1.0 - _cycleMovingAverageAlpha) *
                       MovingAverageCycleLength);

            double proposedIncrease =
                CurrentTenure * _increaseFactor;

            int increased =
                proposedIncrease >= _maximumTenure // Resolve increased using the condition that selects the appropriate value.
                    ? _maximumTenure
                    : (int)Math.Ceiling(proposedIncrease);

            if (increased <= CurrentTenure &&
                CurrentTenure < _maximumTenure)
            {
                increased = CurrentTenure + 1;
            }

            if (increased != CurrentTenure)
            {
                CurrentTenure = increased;
                tenureChanged = true;
            }
        } // Finish the selected case before the common continuation.
        else if (_lastRepetitionIteration >= 0 &&
                 context.Iteration - _lastRepetitionIteration >=
                     _decreaseAfterIterationsWithoutRepetition &&
                 context.Iteration - _lastDecreaseIteration >=
                     _decreaseAfterIterationsWithoutRepetition)
        {
            int decreased = (int)Math.Floor(
                CurrentTenure * _decreaseFactor);

            if (decreased >= CurrentTenure &&
                CurrentTenure > _minimumTenure)
            {
                decreased = CurrentTenure - 1;
            }

            decreased = Math.Max(_minimumTenure, decreased);
            _lastDecreaseIteration = context.Iteration;

            if (decreased != CurrentTenure)
            {
                CurrentTenure = decreased;
                tenureChanged = true;
            }
        }

        bool diversificationRequested =
            _repetitionsSinceDiversification >=
            _diversificationRepetitionThreshold;

        int diversificationMoves = 0;

        if (diversificationRequested)
        {
            double basis = Math.Max(
                1.0, // Use this as the first value in the max comparison.
                MovingAverageCycleLength); // Compare against this second value before choosing the max.

            double proposedMoves =
                basis * _diversificationCycleMultiplier;

            diversificationMoves =
                proposedMoves >= _maximumDiversificationMoves
                    ? _maximumDiversificationMoves
                    : Math.Max(
                        1, // Use this as the first value in the max comparison.
                        (int)Math.Ceiling(proposedMoves)); // Compare against this second value before choosing the max.
        }

        return new ReactiveTabuReaction( // Package this path's result using ReactiveTabuReaction.
            CurrentTenure,
            tenureChanged,
            diversificationRequested,
            diversificationMoves);
    } // End Observe after resolving its result or failure path.

    /// <summary>Informs the tenure policy that diversification has been acknowledged.</summary>
    public void AcknowledgeDiversification() // Informs the tenure policy that diversification has been acknowledged.
    { // Limit intermediate state for AcknowledgeDiversification to the current operation.
        _repetitionsSinceDiversification = 0;
    } // Return control to the caller after AcknowledgeDiversification completes.
} // End the scope of the members that make up ReactiveTabuTenurePolicy.
