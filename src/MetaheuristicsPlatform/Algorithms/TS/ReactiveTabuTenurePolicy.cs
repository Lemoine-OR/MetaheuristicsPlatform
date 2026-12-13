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
public sealed class ReactiveTabuTenurePolicy : IReactiveTabuTenurePolicy // Provide the IReactiveTabuTenurePolicy contract through ReactiveTabuTenurePolicy.
{ // Keep the implementation and owned state for ReactiveTabuTenurePolicy within this type.
    private readonly int _minimumTenure; // Keep the minimum tenure as state owned by this type.
    private readonly int _maximumTenure; // Keep the maximum tenure as state owned by this type.
    private readonly double _increaseFactor; // Keep the increase factor as state owned by this type.
    private readonly double _decreaseFactor; // Keep the decrease factor as state owned by this type.
    private readonly int _decreaseAfterIterationsWithoutRepetition; // Keep the decrease after iterations without repetition as state owned by this type.
    private readonly double _cycleMovingAverageAlpha; // Keep the cycle moving average alpha as state owned by this type.
    private readonly int _diversificationRepetitionThreshold; // Keep the diversification repetition threshold as state owned by this type.
    private readonly double _diversificationCycleMultiplier; // Keep the diversification cycle multiplier as state owned by this type.
    private readonly int _maximumDiversificationMoves; // Keep the maximum diversification moves as state owned by this type.

    private long _lastRepetitionIteration = -1; // Keep the last repetition iteration as state owned by this type.
    private long _lastDecreaseIteration; // Keep the last decrease iteration as state owned by this type.
    private int _repetitionsSinceDiversification; // Keep the repetitions since diversification as state owned by this type.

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
        if (minimumTenure <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(minimumTenure)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (maximumTenure < minimumTenure) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(maximumTenure)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (initialTenure < minimumTenure || initialTenure > maximumTenure) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(initialTenure)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(increaseFactor) || increaseFactor <= 1.0) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(increaseFactor)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(decreaseFactor) || // Reject the invalid input or state before the remaining operation can use it.
            decreaseFactor <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            decreaseFactor >= 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(decreaseFactor)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (decreaseAfterIterationsWithoutRepetition <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(decreaseAfterIterationsWithoutRepetition)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(cycleMovingAverageAlpha) || // Reject the invalid input or state before the remaining operation can use it.
            cycleMovingAverageAlpha <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            cycleMovingAverageAlpha > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(cycleMovingAverageAlpha)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (diversificationRepetitionThreshold <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(diversificationRepetitionThreshold)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(diversificationCycleMultiplier) || // Reject the invalid input or state before the remaining operation can use it.
            diversificationCycleMultiplier <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(diversificationCycleMultiplier)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (maximumDiversificationMoves <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(maximumDiversificationMoves)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        CurrentTenure = initialTenure; // Set the current tenure for later work on this path.
        _minimumTenure = minimumTenure; // Set the minimum tenure for later work on this path.
        _maximumTenure = maximumTenure; // Set the maximum tenure for later work on this path.
        _increaseFactor = increaseFactor; // Set the increase factor for later work on this path.
        _decreaseFactor = decreaseFactor; // Set the decrease factor for later work on this path.
        _decreaseAfterIterationsWithoutRepetition = // Set the decrease after iterations without repetition for later work on this path.
            decreaseAfterIterationsWithoutRepetition; // Use this value for the decrease after iterations without repetition update.
        _cycleMovingAverageAlpha = cycleMovingAverageAlpha; // Set the cycle moving average alpha for later work on this path.
        _diversificationRepetitionThreshold = // Set the diversification repetition threshold for later work on this path.
            diversificationRepetitionThreshold; // Use this value for the diversification repetition threshold update.
        _diversificationCycleMultiplier = // Set the diversification cycle multiplier for later work on this path.
            diversificationCycleMultiplier; // Use this value for the diversification cycle multiplier update.
        _maximumDiversificationMoves = // Set the maximum diversification moves for later work on this path.
            maximumDiversificationMoves; // Use this value for the maximum diversification moves update.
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
        bool tenureChanged = false; // Keep the tenure changed local to the operation that uses it below.

        if (context.Repetition.IsRepetition) // Use the completed condition to select whether this branch may proceed.
        { // Keep the work that requires this condition separate from its alternative.
            RepetitionsObserved++; // Advance the repetitions observed after processing the current value.
            _repetitionsSinceDiversification++; // Advance the repetitions since diversification after processing the current value.
            _lastRepetitionIteration = context.Iteration; // Set the last repetition iteration for later work on this path.

            double cycleLength = context.Repetition.CycleLength; // Keep the cycle length local to the operation that uses it below.
            MovingAverageCycleLength = // Set the moving average cycle length for later work on this path.
                MovingAverageCycleLength <= 0.0 // Select the next moving average cycle length through the condition below.
                    ? cycleLength // Use this value when the preceding condition holds.
                    : (_cycleMovingAverageAlpha * cycleLength) + // Use this alternative when the preceding condition fails.
                      ((1.0 - _cycleMovingAverageAlpha) * // Include this value in the accumulated sum.
                       MovingAverageCycleLength); // Use the moving average cycle length as a factor in the product.

            double proposedIncrease = // Keep the proposed increase local to the operation that uses it below.
                CurrentTenure * _increaseFactor; // Provide the initial value for the proposed increase.

            int increased = // Keep the increased local to the operation that uses it below.
                proposedIncrease >= _maximumTenure // Resolve increased using the condition that selects the appropriate value.
                    ? _maximumTenure // Use this value when the preceding condition holds.
                    : (int)Math.Ceiling(proposedIncrease); // Use this alternative when the preceding condition fails.

            if (increased <= CurrentTenure && // Require all the stated predicates before taking this branch.
                CurrentTenure < _maximumTenure) // Require this additional predicate before entering the guarded branch.
            { // Keep the work that depends on this condition within the guarded path.
                increased = CurrentTenure + 1; // Set the increased for later work on this path.
            } // Rejoin the enclosing operation after handling this condition.

            if (increased != CurrentTenure) // Handle the case where the compared values differ.
            { // Keep the work that depends on this condition within the guarded path.
                CurrentTenure = increased; // Set the current tenure for later work on this path.
                tenureChanged = true; // Set the tenure changed for later work on this path.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the selected case before the common continuation.
        else if (_lastRepetitionIteration >= 0 && // Require this check together with the preceding predicate.
                 context.Iteration - _lastRepetitionIteration >= // Evaluate the comparison used by this decision.
                     _decreaseAfterIterationsWithoutRepetition && // Use the decrease after iterations without repetition on the right side of the range comparison.
                 context.Iteration - _lastDecreaseIteration >= // Evaluate the comparison used by this decision.
                     _decreaseAfterIterationsWithoutRepetition) // Use the decrease after iterations without repetition on the right side of the range comparison.
        { // Keep the work that depends on this condition within the guarded path.
            int decreased = (int)Math.Floor( // Keep the decreased local to the operation that uses it below.
                CurrentTenure * _decreaseFactor); // Use the scaled result as input 1 to Floor.

            if (decreased >= CurrentTenure && // Require all the stated predicates before taking this branch.
                CurrentTenure > _minimumTenure) // Require this additional predicate before entering the guarded branch.
            { // Keep the work that depends on this condition within the guarded path.
                decreased = CurrentTenure - 1; // Set the decreased for later work on this path.
            } // Rejoin the enclosing operation after handling this condition.

            decreased = Math.Max(_minimumTenure, decreased); // Replace the decreased with the value returned by Max.
            _lastDecreaseIteration = context.Iteration; // Set the last decrease iteration for later work on this path.

            if (decreased != CurrentTenure) // Handle the case where the compared values differ.
            { // Keep the work that depends on this condition within the guarded path.
                CurrentTenure = decreased; // Set the current tenure for later work on this path.
                tenureChanged = true; // Set the tenure changed for later work on this path.
            } // Rejoin the enclosing operation after handling this condition.
        } // Rejoin the enclosing operation after handling this condition.

        bool diversificationRequested = // Keep the diversification requested local to the operation that uses it below.
            _repetitionsSinceDiversification >= // Use the repetitions since diversification on the left side of the range comparison.
            _diversificationRepetitionThreshold; // Use the diversification repetition threshold on the right side of the range comparison.

        int diversificationMoves = 0; // Keep the diversification moves local to the operation that uses it below.

        if (diversificationRequested) // Use the diversification requested flag to select this path.
        { // Keep the work that depends on this condition within the guarded path.
            double basis = Math.Max( // Keep the basis local to the operation that uses it below.
                1.0, // Use this as the first value in the max comparison.
                MovingAverageCycleLength); // Compare against this second value before choosing the max.

            double proposedMoves = // Keep the proposed moves local to the operation that uses it below.
                basis * _diversificationCycleMultiplier; // Provide the initial value for the proposed moves.

            diversificationMoves = // Set the diversification moves for later work on this path.
                proposedMoves >= _maximumDiversificationMoves // Select the next diversification moves through the condition below.
                    ? _maximumDiversificationMoves // Use this value when the preceding condition holds.
                    : Math.Max( // Use this alternative when the preceding condition fails.
                        1, // Use this as the first value in the max comparison.
                        (int)Math.Ceiling(proposedMoves)); // Compare against this second value before choosing the max.
        } // Rejoin the enclosing operation after handling this condition.

        return new ReactiveTabuReaction( // Package this path's result using ReactiveTabuReaction.
            CurrentTenure, // Supply CurrentTenure as input 1 to ReactiveTabuReaction.
            tenureChanged, // Supply tenureChanged as input 2 to ReactiveTabuReaction.
            diversificationRequested, // Supply diversificationRequested as input 3 to ReactiveTabuReaction.
            diversificationMoves); // Supply diversificationMoves as input 4 to ReactiveTabuReaction.
    } // End Observe after resolving its result or failure path.

    /// <summary>Informs the tenure policy that diversification has been acknowledged.</summary>
    public void AcknowledgeDiversification() // Informs the tenure policy that diversification has been acknowledged.
    { // Limit intermediate state for AcknowledgeDiversification to the current operation.
        _repetitionsSinceDiversification = 0; // Set the repetitions since diversification for later work on this path.
    } // Return control to the caller after AcknowledgeDiversification completes.
} // End the scope of the members that make up ReactiveTabuTenurePolicy.
