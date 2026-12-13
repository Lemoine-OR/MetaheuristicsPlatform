using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch namespace.

/// <summary>
/// Learns a joint weight for each destroy/repair pair and samples pairs by segmented roulette.
/// </summary>
public sealed class PairCoupledSegmentedRouletteOperatorSelectionStrategy : // Keep the state and operations for PairCoupledSegmentedRouletteOperatorSelectionStrategy together.
    IAdaptiveLargeNeighborhoodOperatorSelectionStrategy // Provide the IAdaptiveLargeNeighborhoodOperatorSelectionStrategy contract through this implementation.
{ // Keep the implementation and owned state for PairCoupledSegmentedRouletteOperatorSelectionStrategy within this type.
    /// <summary>Gets the component identifier reported as <c>alns.advanced.selection.pair-coupled-segmented-roulette</c>.</summary>
    public string Id => // Expose the id through this member.
        "alns.advanced.selection.pair-coupled-segmented-roulette"; // Resolve the value returned as the id.

    /// <summary>Creates a run-local session for adaptive destroy and repair selection.</summary>
    /// <param name="destroyOperatorCount">Number of destroy operators available to the session.</param>
    /// <param name="repairOperatorCount">Number of repair operators available to the session.</param>
    /// <param name="parameters">Settings supplied to the session.</param>
    /// <returns>The session used to select operator pairs during the run.</returns>
    public IAdaptiveLargeNeighborhoodOperatorSelectionSession CreateSession( // Creates a run-local session for adaptive destroy and repair selection.
        int destroyOperatorCount, // Number of destroy operators available to the session.
        int repairOperatorCount, // Number of repair operators available to the session.
        AdaptiveLargeNeighborhoodSearchParameters parameters) // Settings supplied to the session.
    { // Prepare the inputs and configuration assembled by CreateSession.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.

        if (destroyOperatorCount <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(destroyOperatorCount)); // Stop this path and report the exception instead of returning a partial result.

        if (repairOperatorCount <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(repairOperatorCount)); // Stop this path and report the exception instead of returning a partial result.

        return new Session( // Package this path's result using Session.
            destroyOperatorCount, // Use the current destroy operator count for Session.
            repairOperatorCount, // Use the current repair operator count for Session.
            parameters); // Pass the method-specific settings to Session.
    } // Finish construction before returning the requested component or value.

    private sealed class Session : // Keep the state and operations for Session together.
        IAdaptiveLargeNeighborhoodOperatorSelectionSession // Provide the IAdaptiveLargeNeighborhoodOperatorSelectionSession contract through this implementation.
    { // Keep the implementation and owned state for Session within this type.
        private readonly int _repairOperatorCount; // Keep the repair operator count as state owned by this type.
        private readonly AdaptiveLargeNeighborhoodSearchParameters _parameters; // Keep the parameters as state owned by this type.
        private readonly double[] _pairWeights; // Keep the pair weights as state owned by this type.
        private readonly double[] _pairScores; // Keep the pair scores as state owned by this type.
        private readonly int[] _pairUsage; // Keep the pair usage as state owned by this type.

        public Session( // Initialize a Session with the state supplied by its caller.
            int destroyOperatorCount, // Use the caller's destroy operator count to scope this operation.
            int repairOperatorCount, // Use the caller's repair operator count to scope this operation.
            AdaptiveLargeNeighborhoodSearchParameters parameters) // Use the method-specific settings supplied by the caller.
        { // Establish the initial state of Session.
            _repairOperatorCount = // Set the repair operator count for later work on this path.
                repairOperatorCount; // Use this value for the repair operator count update.

            _parameters = // Update the method-specific settings for the current search step.
                parameters; // Use this value for the parameters update.

            int pairCount = // Track the pair count separately from the candidate data.
                checked( // Provide the initial value for the pair count.
                    destroyOperatorCount * // Use the destroy operator count as a factor in the product.
                    repairOperatorCount); // Use the repair operator count as a factor in the product.

            _pairWeights = // Set the pair weights for later work on this path.
                new double[pairCount]; // Use this value for the pair weights update.

            Array.Fill( // Initialize the selected region with a uniform value.
                _pairWeights, // Supply _pairWeights as input 1 to Fill.
                parameters.InitialOperatorWeight); // Use the configured initial operator weight for this operation.

            _pairScores = // Set the pair scores for later work on this path.
                new double[pairCount]; // Use this value for the pair scores update.

            _pairUsage = // Set the pair usage for later work on this path.
                new int[pairCount]; // Use this value for the pair usage update.
        } // Complete Session construction after its initialization steps.

        public string StrategyId => // Expose the strategy id through this member.
            "alns.advanced.selection.pair-coupled-segmented-roulette"; // Resolve the value returned as the strategy id.

        public long SegmentUpdateCount { get; private set; } // Expose the segment update count through this member.

        public AdaptiveLargeNeighborhoodOperatorSelection Select( // Expose the result of select through the AdaptiveLargeNeighborhoodOperatorSelection contract.
            IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            int iteration) // Use the current iteration index supplied by the caller.
        { // Keep the selection criteria and candidate bookkeeping local to this decision.
            ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

            if (iteration <= 0) // Handle the case where the current iteration index has no positive value.
                throw new ArgumentOutOfRangeException(nameof(iteration)); // Stop this path and report the exception instead of returning a partial result.

            int pairIndex = // Record the pair index for later lookup or update.
                AdaptiveLargeNeighborhoodAdaptation.SelectIndex( // Compute pair index from the inputs supplied in the following call.
                    _pairWeights, // Carry the computed pair weights into SelectIndex.
                    random); // Continue sampling from the stream supplied by the caller.

            int destroyIndex = // Record the destroy index for later lookup or update.
                pairIndex / // Use the pair index as the numerator.
                _repairOperatorCount; // Use this denominator to scale the numerator.

            int repairIndex = // Record the repair index for later lookup or update.
                pairIndex % // Provide the initial value for the repair index.
                _repairOperatorCount; // Use this divisor to determine the remainder.

            double pairWeight = // Keep the pair weight local to the operation that uses it below.
                _pairWeights[pairIndex]; // Provide the initial value for the pair weight.

            return new AdaptiveLargeNeighborhoodOperatorSelection( // Package this path's result using AdaptiveLargeNeighborhoodOperatorSelection.
                destroyIndex, // Use the current destroy index for AdaptiveLargeNeighborhoodOperatorSelection.
                repairIndex, // Use the current repair index for AdaptiveLargeNeighborhoodOperatorSelection.
                pairWeight, // Supply pairWeight as input 3 to AdaptiveLargeNeighborhoodOperatorSelection.
                pairWeight); // Supply pairWeight as input 4 to AdaptiveLargeNeighborhoodOperatorSelection.
        } // Return the selected item or outcome before the caller applies the next update.

        public void RecordOutcome( // Perform record outcome using the supplied inputs.
            in AdaptiveLargeNeighborhoodOperatorSelection selection, // Receive the selection through the AdaptiveLargeNeighborhoodOperatorSelection contract.
            double reward) // Receive the reward through the double contract.
        { // Limit intermediate state for RecordOutcome to the current operation.
            if (!double.IsFinite(reward) || reward < 0.0) // Reject the invalid input or state before the remaining operation can use it.
                throw new ArgumentOutOfRangeException(nameof(reward)); // Stop this path and report the exception instead of returning a partial result.

            int pairIndex = // Record the pair index for later lookup or update.
                checked( // Provide the initial value for the pair index.
                    (selection.DestroyIndex * _repairOperatorCount) + // Include this value in the accumulated sum.
                    selection.RepairIndex); // Include this value in the accumulated sum.

            _pairScores[pairIndex] += // Accumulate the contribution in the selected entry of _pairScores.
                reward; // Store the updated value for later work in this operation.

            _pairUsage[pairIndex]++; // Advance the count or index after processing the current entry.
        } // Return control to the caller after RecordOutcome completes.

        public void CompleteIteration( // Perform complete iteration using the supplied inputs.
            int iteration) // Use the current iteration index supplied by the caller.
        { // Resolve the final state and accounting for this operation.
            if (iteration <= 0) // Handle the case where the current iteration index has no positive value.
                throw new ArgumentOutOfRangeException(nameof(iteration)); // Stop this path and report the exception instead of returning a partial result.

            if ((iteration % _parameters.SegmentLength) != 0) // Handle the case where the compared values differ.
                return; // Leave the operation without executing the remaining statements.

            for (int i = 0; i < _pairWeights.Length; i++) // Visit each element of _pairWeights in index order.
            { // Process the current item selected by the i index.
                _pairWeights[i] = // Store this step's value in the selected entry of _pairWeights.
                    AdaptiveLargeNeighborhoodAdaptation.UpdateWeight( // Use the result of UpdateWeight to refresh the selected buffer entry.
                        _pairWeights[i], // Pass the selected entry from _pairWeights to UpdateWeight.
                        _pairScores[i], // Pass the selected entry from _pairScores to UpdateWeight.
                        _pairUsage[i], // Pass the selected entry from _pairUsage to UpdateWeight.
                        _parameters.ReactionFactor); // Use _parameters's reaction factor as an input to UpdateWeight.

                _pairScores[i] = // Store this step's value in the selected entry of _pairScores.
                    0.0; // Store the updated value for later work in this operation.

                _pairUsage[i] = // Store this step's value in the selected entry of _pairUsage.
                    0; // Store the updated value for later work in this operation.
            } // Finish the current indexed update before advancing i.

            SegmentUpdateCount++; // Advance the segment update count before processing the next candidate.
        } // Finish publication of this operation's outcome.

        public AdaptiveLargeNeighborhoodOperatorSelection GetCurrentSelectionMetrics( // Expose the result of get current selection metrics through the AdaptiveLargeNeighborhoodOperatorSelection contract.
            in AdaptiveLargeNeighborhoodOperatorSelection selection, // Receive the selection through the AdaptiveLargeNeighborhoodOperatorSelection contract.
            int iteration) // Use the current iteration index supplied by the caller.
        { // Resolve the requested value from the available inputs and state.
            if (iteration <= 0) // Handle the case where the current iteration index has no positive value.
                throw new ArgumentOutOfRangeException(nameof(iteration)); // Stop this path and report the exception instead of returning a partial result.

            int pairIndex = // Record the pair index for later lookup or update.
                checked( // Provide the initial value for the pair index.
                    (selection.DestroyIndex * _repairOperatorCount) + // Include this value in the accumulated sum.
                    selection.RepairIndex); // Include this value in the accumulated sum.

            double pairWeight = // Keep the pair weight local to the operation that uses it below.
                _pairWeights[pairIndex]; // Provide the initial value for the pair weight.

            return new AdaptiveLargeNeighborhoodOperatorSelection( // Package this path's result using AdaptiveLargeNeighborhoodOperatorSelection.
                selection.DestroyIndex, // Read the destroy index value for AdaptiveLargeNeighborhoodOperatorSelection.
                selection.RepairIndex, // Read the repair index value for AdaptiveLargeNeighborhoodOperatorSelection.
                pairWeight, // Supply pairWeight as input 3 to AdaptiveLargeNeighborhoodOperatorSelection.
                pairWeight); // Supply pairWeight as input 4 to AdaptiveLargeNeighborhoodOperatorSelection.
        } // End the lookup after resolving the requested value or its failure path.
    } // End the scope of the members that make up Session.
} // End the scope of the members that make up PairCoupledSegmentedRouletteOperatorSelectionStrategy.

/// <summary>
/// Hendel (2022) alpha-UCB operator-pair selection adapted to generic ALNS destroy/repair pairs.
/// </summary>
public sealed class AlphaUcbOperatorPairSelectionStrategy : // Keep the state and operations for AlphaUcbOperatorPairSelectionStrategy together.
    IAdaptiveLargeNeighborhoodOperatorSelectionStrategy // Provide the IAdaptiveLargeNeighborhoodOperatorSelectionStrategy contract through this implementation.
{ // Keep the implementation and owned state for AlphaUcbOperatorPairSelectionStrategy within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="alpha">Coefficient supplied to the policy&apos;s update rule.</param>
    /// <param name="initialAverageReward">Initial estimate of an operator pair&apos;s mean reward.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public AlphaUcbOperatorPairSelectionStrategy( // Initializes the component with the supplied settings.
        double alpha = 0.05, // Coefficient supplied to the policy's update rule.
        double initialAverageReward = 1.0) // Initial estimate of an operator pair's mean reward.
    { // Establish the initial state of AlphaUcbOperatorPairSelectionStrategy.
        if (!double.IsFinite(alpha) || // Reject the invalid input or state before the remaining operation can use it.
            alpha < 0.0 || // Allow this condition as an alternative to the preceding predicate.
            alpha > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(alpha)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(initialAverageReward) || // Reject the invalid input or state before the remaining operation can use it.
            initialAverageReward < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(initialAverageReward)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        Alpha = // Set the alpha for later work on this path.
            alpha; // Use this value for the alpha update.

        InitialAverageReward = // Set the initial average reward for later work on this path.
            initialAverageReward; // Use this value for the initial average reward update.
    } // Complete AlphaUcbOperatorPairSelectionStrategy construction after its initialization steps.

    /// <summary>Gets the component identifier reported as <c>alns.advanced.selection.alpha-ucb-hendel-2022</c>.</summary>
    public string Id => // Expose the id through this member.
        "alns.advanced.selection.alpha-ucb-hendel-2022"; // Resolve the value returned as the id.

    /// <summary>The coefficient scaling the exploration bonus.</summary>
    public double Alpha { get; } // The coefficient scaling the exploration bonus.

    /// <summary>The average reward assigned before an operator pair has observations.</summary>
    public double InitialAverageReward { get; } // The average reward assigned before an operator pair has observations.

    /// <summary>Creates a run-local session for adaptive destroy and repair selection.</summary>
    /// <param name="destroyOperatorCount">Number of destroy operators available to the session.</param>
    /// <param name="repairOperatorCount">Number of repair operators available to the session.</param>
    /// <param name="parameters">Settings supplied to the session.</param>
    /// <returns>The session used to select operator pairs during the run.</returns>
    public IAdaptiveLargeNeighborhoodOperatorSelectionSession CreateSession( // Creates a run-local session for adaptive destroy and repair selection.
        int destroyOperatorCount, // Number of destroy operators available to the session.
        int repairOperatorCount, // Number of repair operators available to the session.
        AdaptiveLargeNeighborhoodSearchParameters parameters) // Settings supplied to the session.
    { // Prepare the inputs and configuration assembled by CreateSession.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.

        if (destroyOperatorCount <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(destroyOperatorCount)); // Stop this path and report the exception instead of returning a partial result.

        if (repairOperatorCount <= 0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(repairOperatorCount)); // Stop this path and report the exception instead of returning a partial result.

        return new Session( // Package this path's result using Session.
            destroyOperatorCount, // Use the current destroy operator count for Session.
            repairOperatorCount, // Use the current repair operator count for Session.
            Alpha, // Supply Alpha as input 3 to Session.
            InitialAverageReward); // Supply InitialAverageReward as input 4 to Session.
    } // Finish construction before returning the requested component or value.

    private sealed class Session : // Keep the state and operations for Session together.
        IAdaptiveLargeNeighborhoodOperatorSelectionSession // Provide the IAdaptiveLargeNeighborhoodOperatorSelectionSession contract through this implementation.
    { // Keep the implementation and owned state for Session within this type.
        private readonly int _repairOperatorCount; // Keep the repair operator count as state owned by this type.
        private readonly double _alpha; // Keep the alpha as state owned by this type.
        private readonly double[] _averageReward; // Keep the average reward as state owned by this type.
        private readonly int[] _plays; // Keep the plays as state owned by this type.

        public Session( // Initialize a Session with the state supplied by its caller.
            int destroyOperatorCount, // Use the caller's destroy operator count to scope this operation.
            int repairOperatorCount, // Use the caller's repair operator count to scope this operation.
            double alpha, // Receive the alpha through the double contract.
            double initialAverageReward) // Receive the initial average reward through the double contract.
        { // Establish the initial state of Session.
            _repairOperatorCount = // Set the repair operator count for later work on this path.
                repairOperatorCount; // Use this value for the repair operator count update.

            _alpha = // Set the alpha for later work on this path.
                alpha; // Use this value for the alpha update.

            int pairCount = // Track the pair count separately from the candidate data.
                checked( // Provide the initial value for the pair count.
                    destroyOperatorCount * // Use the destroy operator count as a factor in the product.
                    repairOperatorCount); // Use the repair operator count as a factor in the product.

            _averageReward = // Set the average reward for later work on this path.
                new double[pairCount]; // Use this value for the average reward update.

            Array.Fill( // Initialize the selected region with a uniform value.
                _averageReward, // Supply _averageReward as input 1 to Fill.
                initialAverageReward); // Supply initialAverageReward as input 2 to Fill.

            _plays = // Set the plays for later work on this path.
                new int[pairCount]; // Use this value for the plays update.
        } // Complete Session construction after its initialization steps.

        public string StrategyId => // Expose the strategy id through this member.
            "alns.advanced.selection.alpha-ucb-hendel-2022"; // Resolve the value returned as the strategy id.

        public long SegmentUpdateCount => // Expose the segment update count through this member.
            0L; // Resolve the value returned as the segment update count.

        public AdaptiveLargeNeighborhoodOperatorSelection Select( // Expose the result of select through the AdaptiveLargeNeighborhoodOperatorSelection contract.
            IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            int iteration) // Use the current iteration index supplied by the caller.
        { // Keep the selection criteria and candidate bookkeeping local to this decision.
            ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

            if (iteration <= 0) // Handle the case where the current iteration index has no positive value.
                throw new ArgumentOutOfRangeException(nameof(iteration)); // Stop this path and report the exception instead of returning a partial result.

            int pairIndex = // Record the pair index for later lookup or update.
                SelectPair( // Compute pair index from the inputs supplied in the following call.
                    random, // Continue sampling from the stream supplied by the caller.
                    iteration); // Use the current iteration index when determining the next selection.

            int destroyIndex = // Record the destroy index for later lookup or update.
                pairIndex / // Use the pair index as the numerator.
                _repairOperatorCount; // Use this denominator to scale the numerator.

            int repairIndex = // Record the repair index for later lookup or update.
                pairIndex % // Provide the initial value for the repair index.
                _repairOperatorCount; // Use this divisor to determine the remainder.

            double score = // Keep the score local to the operation that uses it below.
                ComputeScore( // Compute score from the inputs supplied in the following call.
                    pairIndex, // Use the current pair index for ComputeScore.
                    iteration); // Pass the current iteration index to ComputeScore.

            return new AdaptiveLargeNeighborhoodOperatorSelection( // Package this path's result using AdaptiveLargeNeighborhoodOperatorSelection.
                destroyIndex, // Use the current destroy index for AdaptiveLargeNeighborhoodOperatorSelection.
                repairIndex, // Use the current repair index for AdaptiveLargeNeighborhoodOperatorSelection.
                score, // Supply score as input 3 to AdaptiveLargeNeighborhoodOperatorSelection.
                score); // Supply score as input 4 to AdaptiveLargeNeighborhoodOperatorSelection.
        } // Return the selected item or outcome before the caller applies the next update.

        public void RecordOutcome( // Perform record outcome using the supplied inputs.
            in AdaptiveLargeNeighborhoodOperatorSelection selection, // Receive the selection through the AdaptiveLargeNeighborhoodOperatorSelection contract.
            double reward) // Receive the reward through the double contract.
        { // Limit intermediate state for RecordOutcome to the current operation.
            if (!double.IsFinite(reward) || reward < 0.0) // Reject the invalid input or state before the remaining operation can use it.
                throw new ArgumentOutOfRangeException(nameof(reward)); // Stop this path and report the exception instead of returning a partial result.

            int pairIndex = // Record the pair index for later lookup or update.
                checked( // Provide the initial value for the pair index.
                    (selection.DestroyIndex * _repairOperatorCount) + // Include this value in the accumulated sum.
                    selection.RepairIndex); // Include this value in the accumulated sum.

            int previousPlays = // Keep the previous plays local to the operation that uses it below.
                _plays[pairIndex]; // Provide the initial value for the previous plays.

            _averageReward[pairIndex] = // Store this step's value in the selected entry of _averageReward.
                ((previousPlays * _averageReward[pairIndex]) + reward) / // Use this value as the numerator.
                (previousPlays + 1); // Use this denominator to scale the numerator.

            _plays[pairIndex] = // Store this step's value in the selected entry of _plays.
                previousPlays + 1; // Compute the next selected buffer entry from the following expression.
        } // Return control to the caller after RecordOutcome completes.

        public void CompleteIteration( // Perform complete iteration using the supplied inputs.
            int iteration) // Use the current iteration index supplied by the caller.
        { // Resolve the final state and accounting for this operation.
            if (iteration <= 0) // Handle the case where the current iteration index has no positive value.
                throw new ArgumentOutOfRangeException(nameof(iteration)); // Stop this path and report the exception instead of returning a partial result.
        } // Finish publication of this operation's outcome.

        public AdaptiveLargeNeighborhoodOperatorSelection GetCurrentSelectionMetrics( // Expose the result of get current selection metrics through the AdaptiveLargeNeighborhoodOperatorSelection contract.
            in AdaptiveLargeNeighborhoodOperatorSelection selection, // Receive the selection through the AdaptiveLargeNeighborhoodOperatorSelection contract.
            int iteration) // Use the current iteration index supplied by the caller.
        { // Resolve the requested value from the available inputs and state.
            if (iteration <= 0) // Handle the case where the current iteration index has no positive value.
                throw new ArgumentOutOfRangeException(nameof(iteration)); // Stop this path and report the exception instead of returning a partial result.

            int pairIndex = // Record the pair index for later lookup or update.
                checked( // Provide the initial value for the pair index.
                    (selection.DestroyIndex * _repairOperatorCount) + // Include this value in the accumulated sum.
                    selection.RepairIndex); // Include this value in the accumulated sum.

            double score = // Keep the score local to the operation that uses it below.
                ComputeScore( // Compute score from the inputs supplied in the following call.
                    pairIndex, // Use the current pair index for ComputeScore.
                    iteration); // Pass the current iteration index to ComputeScore.

            return new AdaptiveLargeNeighborhoodOperatorSelection( // Package this path's result using AdaptiveLargeNeighborhoodOperatorSelection.
                selection.DestroyIndex, // Read the destroy index value for AdaptiveLargeNeighborhoodOperatorSelection.
                selection.RepairIndex, // Read the repair index value for AdaptiveLargeNeighborhoodOperatorSelection.
                score, // Supply score as input 3 to AdaptiveLargeNeighborhoodOperatorSelection.
                score); // Supply score as input 4 to AdaptiveLargeNeighborhoodOperatorSelection.
        } // End the lookup after resolving the requested value or its failure path.

        private int SelectPair( // Expose the result of select pair through the int contract.
            IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            int iteration) // Use the current iteration index supplied by the caller.
        { // Keep the selection criteria and candidate bookkeeping local to this decision.
            var unseen = // Keep the unseen local to the operation that uses it below.
                new List<int>(); // Construct the value used for unseen before invoking its consumers.

            for (int i = 0; i < _plays.Length; i++) // Visit each element of _plays in index order.
            { // Process the current item selected by the i index.
                if (_plays[i] == 0) // Apply the case that requires these values to match.
                    unseen.Add(i); // Retain the supplied entry in the destination collection.
            } // Finish the current indexed update before advancing i.

            if (unseen.Count > 0) // Enter this case when the value reaches the upper side of the comparison boundary.
            { // Apply the case selected by the size of the inputs or current state.
                return unseen[ // Select the indexed entry using the supplied position.
                    random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                        unseen.Count)]; // Set the exclusive upper endpoint of the integer draw.
            } // Finish processing the size-dependent case.

            int bestIndex = // Keep the best index available while comparing subsequent candidates.
                0; // Provide the initial value for the best index.

            double bestScore = // Keep the best score available while comparing subsequent candidates.
                ComputeScore( // Compute best score from the inputs supplied in the following call.
                    0, // Use this fixed numeric input at argument 1 of ComputeScore.
                    iteration); // Pass the current iteration index to ComputeScore.

            for (int i = 1; i < _plays.Length; i++) // Process the indexed range using i to select the current entry.
            { // Process the current item selected by the i index.
                double score = // Keep the score local to the operation that uses it below.
                    ComputeScore( // Compute score from the inputs supplied in the following call.
                        i, // Supply i as input 1 to ComputeScore.
                        iteration); // Pass the current iteration index to ComputeScore.

                if (score > bestScore) // Enter this case when the value reaches the upper side of the comparison boundary.
                { // Keep the work that depends on this condition within the guarded path.
                    bestScore = // Set the best score for later work on this path.
                        score; // Use this value for the best score update.

                    bestIndex = // Set the best index for later work on this path.
                        i; // Use this value for the best index update.
                } // Rejoin the enclosing operation after handling this condition.
            } // Finish the current indexed update before advancing i.

            return bestIndex; // Pass the resulting best index back to the caller.
        } // Return the selected item or outcome before the caller applies the next update.

        private double ComputeScore( // Calculate the score from the supplied inputs.
            int pairIndex, // Use the caller's pair index to scope this operation.
            int iteration) // Use the current iteration index supplied by the caller.
        { // Perform this calculation using local intermediate values.
            if (_plays[pairIndex] == 0) // Apply the case that requires these values to match.
                return double.PositiveInfinity; // Expose the resulting positive infinity to the caller.

            double exploration = // Keep the exploration local to the operation that uses it below.
                Math.Sqrt( // Take the square root of the expression assembled below.
                    (_alpha * Math.Log(1.0 + iteration)) / // Use this value as the numerator.
                    _plays[pairIndex]); // Use this denominator to scale the numerator.

            return // Return the computed value without retaining local intermediate state.
                _averageReward[pairIndex] + // Include this value in the accumulated sum.
                exploration; // Include the exploration in the accumulated sum.
        } // Complete the calculation before returning to the surrounding algorithm.
    } // End the scope of the members that make up Session.
} // End the scope of the members that make up AlphaUcbOperatorPairSelectionStrategy.
