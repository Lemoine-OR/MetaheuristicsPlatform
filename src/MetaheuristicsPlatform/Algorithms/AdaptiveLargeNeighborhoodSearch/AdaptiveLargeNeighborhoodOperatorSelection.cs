using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch namespace.

/// <summary>One destroy/repair choice emitted by an ALNS operator-selection session.</summary>
public readonly record struct AdaptiveLargeNeighborhoodOperatorSelection( // Keep the supplied values together in the AdaptiveLargeNeighborhoodOperatorSelection record.
    int DestroyIndex, // Use the caller's destroy index to scope this operation.
    int RepairIndex, // Use the caller's repair index to scope this operation.
    double DestroySelectionMetric, // Receive the destroy selection metric through the double contract.
    double RepairSelectionMetric); // Receive the repair selection metric through the double contract.

/// <summary>
/// Stateless factory for one run-local ALNS operator-selection session.
/// </summary>
public interface IAdaptiveLargeNeighborhoodOperatorSelectionStrategy // Define the contract that implementations of IAdaptiveLargeNeighborhoodOperatorSelectionStrategy must supply.
{ // Keep the implementation and owned state for IAdaptiveLargeNeighborhoodOperatorSelectionStrategy within this type.
    /// <summary>Identifier exposed by the component for lookup and reporting.</summary>
    string Id { get; } // Identifier exposed by the component for lookup and reporting.

    /// <summary>Creates a run-local session for adaptive destroy and repair selection.</summary>
    /// <param name="destroyOperatorCount">Number of destroy operators available to the session.</param>
    /// <param name="repairOperatorCount">Number of repair operators available to the session.</param>
    /// <param name="parameters">Settings supplied to the session.</param>
    /// <returns>The session used to select operator pairs during the run.</returns>
    IAdaptiveLargeNeighborhoodOperatorSelectionSession CreateSession( // Creates a run-local session for adaptive destroy and repair selection.
        int destroyOperatorCount, // Number of destroy operators available to the session.
        int repairOperatorCount, // Number of repair operators available to the session.
        AdaptiveLargeNeighborhoodSearchParameters parameters); // Settings supplied to the session.
} // End the scope of the members that make up IAdaptiveLargeNeighborhoodOperatorSelectionStrategy.

/// <summary>
/// Run-local mutable state of an ALNS operator-selection strategy.
/// </summary>
public interface IAdaptiveLargeNeighborhoodOperatorSelectionSession // Define the contract that implementations of IAdaptiveLargeNeighborhoodOperatorSelectionSession must supply.
{ // Keep the implementation and owned state for IAdaptiveLargeNeighborhoodOperatorSelectionSession within this type.
    /// <summary>Identifier of the selection or adaptation strategy.</summary>
    string StrategyId { get; } // Identifier of the selection or adaptation strategy.

    /// <summary>Number of recorded segment-level updates.</summary>
    long SegmentUpdateCount { get; } // Number of recorded segment-level updates.

    /// <summary>Chooses the destroy and repair operators for the current iteration.</summary>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <param name="iteration">Search iteration at which this operation is invoked.</param>
    /// <returns>The selected pair and its selection metadata.</returns>
    AdaptiveLargeNeighborhoodOperatorSelection Select( // Chooses the destroy and repair operators for the current iteration.
        IRandomSource random, // Run-owned random source available to the operation.
        int iteration); // Search iteration at which this operation is invoked.

    /// <summary>Credits an observed reward to the selected operator pair.</summary>
    /// <param name="selection">The selected destroy and repair operator pair and its metadata.</param>
    /// <param name="reward">The observed reward for the selected pair.</param>
    void RecordOutcome( // Credits an observed reward to the selected operator pair.
        in AdaptiveLargeNeighborhoodOperatorSelection selection, // The selected destroy and repair operator pair and its metadata.
        double reward); // The observed reward for the selected pair.

    /// <summary>Finalizes selection bookkeeping for the iteration.</summary>
    /// <param name="iteration">Search iteration at which this operation is invoked.</param>
    void CompleteIteration( // Finalizes selection bookkeeping for the iteration.
        int iteration); // Search iteration at which this operation is invoked.

    /// <summary>Collects the current metrics for the selected pair.</summary>
    /// <param name="selection">The selected destroy and repair operator pair and its metadata.</param>
    /// <param name="iteration">Search iteration at which this operation is invoked.</param>
    /// <returns>The selection metrics exposed to observers.</returns>
    AdaptiveLargeNeighborhoodOperatorSelection GetCurrentSelectionMetrics( // Collects the current metrics for the selected pair.
        in AdaptiveLargeNeighborhoodOperatorSelection selection, // The selected destroy and repair operator pair and its metadata.
        int iteration); // Search iteration at which this operation is invoked.
} // End the scope of the members that make up IAdaptiveLargeNeighborhoodOperatorSelectionSession.

/// <summary>
/// Canonical Ropke-Pisinger independently weighted segmented roulette selection.
/// </summary>
public sealed class IndependentSegmentedRouletteOperatorSelectionStrategy : // Keep the state and operations for IndependentSegmentedRouletteOperatorSelectionStrategy together.
    IAdaptiveLargeNeighborhoodOperatorSelectionStrategy // Provide the IAdaptiveLargeNeighborhoodOperatorSelectionStrategy contract through this implementation.
{ // Keep the implementation and owned state for IndependentSegmentedRouletteOperatorSelectionStrategy within this type.
    /// <summary>Shared instance exposed by the component.</summary>
    public static IndependentSegmentedRouletteOperatorSelectionStrategy Instance { get; } = // Expose the instance through this member.
        new(); // Start with a freshly constructed value using its default configuration.

    private IndependentSegmentedRouletteOperatorSelectionStrategy() // Initialize a IndependentSegmentedRouletteOperatorSelectionStrategy with the state supplied by its caller.
    { // Establish the initial state of IndependentSegmentedRouletteOperatorSelectionStrategy.
    } // Complete IndependentSegmentedRouletteOperatorSelectionStrategy construction after its initialization steps.

    /// <summary>Gets the component identifier reported as <c>alns.selection.roulette-independent</c>.</summary>
    public string Id => // Expose the id through this member.
        "alns.selection.roulette-independent"; // Resolve the value returned as the id.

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
        private readonly AdaptiveLargeNeighborhoodSearchParameters _parameters; // Keep the parameters as state owned by this type.
        private readonly double[] _destroyWeights; // Keep the destroy weights as state owned by this type.
        private readonly double[] _repairWeights; // Keep the repair weights as state owned by this type.
        private readonly double[] _destroyScores; // Keep the destroy scores as state owned by this type.
        private readonly double[] _repairScores; // Keep the repair scores as state owned by this type.
        private readonly int[] _destroyUsage; // Keep the destroy usage as state owned by this type.
        private readonly int[] _repairUsage; // Keep the repair usage as state owned by this type.

        public Session( // Initialize a Session with the state supplied by its caller.
            int destroyOperatorCount, // Use the caller's destroy operator count to scope this operation.
            int repairOperatorCount, // Use the caller's repair operator count to scope this operation.
            AdaptiveLargeNeighborhoodSearchParameters parameters) // Use the method-specific settings supplied by the caller.
        { // Establish the initial state of Session.
            _parameters = // Update the method-specific settings for the current search step.
                parameters; // Use this value for the parameters update.

            _destroyWeights = // Replace the destroy weights with the value returned by CreateUniform.
                CreateUniform( // Use the result of CreateUniform to refresh the destroy weights.
                    destroyOperatorCount, // Use the current destroy operator count for CreateUniform.
                    parameters.InitialOperatorWeight); // Use the configured initial operator weight for this operation.

            _repairWeights = // Replace the repair weights with the value returned by CreateUniform.
                CreateUniform( // Use the result of CreateUniform to refresh the repair weights.
                    repairOperatorCount, // Use the current repair operator count for CreateUniform.
                    parameters.InitialOperatorWeight); // Use the configured initial operator weight for this operation.

            _destroyScores = // Set the destroy scores for later work on this path.
                new double[destroyOperatorCount]; // Use this value for the destroy scores update.

            _repairScores = // Set the repair scores for later work on this path.
                new double[repairOperatorCount]; // Use this value for the repair scores update.

            _destroyUsage = // Set the destroy usage for later work on this path.
                new int[destroyOperatorCount]; // Use this value for the destroy usage update.

            _repairUsage = // Set the repair usage for later work on this path.
                new int[repairOperatorCount]; // Use this value for the repair usage update.
        } // Complete Session construction after its initialization steps.

        public string StrategyId => // Expose the strategy id through this member.
            IndependentSegmentedRouletteOperatorSelectionStrategy.Instance.Id; // Resolve the value returned as the strategy id.

        public long SegmentUpdateCount { get; private set; } // Expose the segment update count through this member.

        public AdaptiveLargeNeighborhoodOperatorSelection Select( // Expose the result of select through the AdaptiveLargeNeighborhoodOperatorSelection contract.
            IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            int iteration) // Use the current iteration index supplied by the caller.
        { // Keep the selection criteria and candidate bookkeeping local to this decision.
            ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

            if (iteration <= 0) // Handle the case where the current iteration index has no positive value.
                throw new ArgumentOutOfRangeException(nameof(iteration)); // Stop this path and report the exception instead of returning a partial result.

            int destroyIndex = // Record the destroy index for later lookup or update.
                AdaptiveLargeNeighborhoodAdaptation.SelectIndex( // Compute destroy index from the inputs supplied in the following call.
                    _destroyWeights, // Carry the computed destroy weights into SelectIndex.
                    random); // Continue sampling from the stream supplied by the caller.

            int repairIndex = // Record the repair index for later lookup or update.
                AdaptiveLargeNeighborhoodAdaptation.SelectIndex( // Compute repair index from the inputs supplied in the following call.
                    _repairWeights, // Carry the computed repair weights into SelectIndex.
                    random); // Continue sampling from the stream supplied by the caller.

            return new AdaptiveLargeNeighborhoodOperatorSelection( // Package this path's result using AdaptiveLargeNeighborhoodOperatorSelection.
                destroyIndex, // Use the current destroy index for AdaptiveLargeNeighborhoodOperatorSelection.
                repairIndex, // Use the current repair index for AdaptiveLargeNeighborhoodOperatorSelection.
                _destroyWeights[destroyIndex], // Read the selected entry for input 3 to AdaptiveLargeNeighborhoodOperatorSelection.
                _repairWeights[repairIndex]); // Read the selected entry for input 4 to AdaptiveLargeNeighborhoodOperatorSelection.
        } // Return the selected item or outcome before the caller applies the next update.

        public void RecordOutcome( // Perform record outcome using the supplied inputs.
            in AdaptiveLargeNeighborhoodOperatorSelection selection, // Receive the selection through the AdaptiveLargeNeighborhoodOperatorSelection contract.
            double reward) // Receive the reward through the double contract.
        { // Limit intermediate state for RecordOutcome to the current operation.
            if (!double.IsFinite(reward) || reward < 0.0) // Reject the invalid input or state before the remaining operation can use it.
                throw new ArgumentOutOfRangeException(nameof(reward)); // Stop this path and report the exception instead of returning a partial result.

            _destroyScores[selection.DestroyIndex] += // Accumulate the contribution in the selected entry of _destroyScores.
                reward; // Store the updated value for later work in this operation.

            _repairScores[selection.RepairIndex] += // Accumulate the contribution in the selected entry of _repairScores.
                reward; // Store the updated value for later work in this operation.

            _destroyUsage[selection.DestroyIndex]++; // Advance the count or index after processing the current entry.
            _repairUsage[selection.RepairIndex]++; // Advance the count or index after processing the current entry.
        } // Return control to the caller after RecordOutcome completes.

        public void CompleteIteration( // Perform complete iteration using the supplied inputs.
            int iteration) // Use the current iteration index supplied by the caller.
        { // Resolve the final state and accounting for this operation.
            if (iteration <= 0) // Handle the case where the current iteration index has no positive value.
                throw new ArgumentOutOfRangeException(nameof(iteration)); // Stop this path and report the exception instead of returning a partial result.

            if ((iteration % _parameters.SegmentLength) != 0) // Handle the case where the compared values differ.
                return; // Leave the operation without executing the remaining statements.

            Update( // Apply the change through Update before the following search work.
                _destroyWeights, // Carry the computed destroy weights into Update.
                _destroyScores, // Carry the computed destroy scores into Update.
                _destroyUsage, // Carry the computed destroy usage into Update.
                _parameters.ReactionFactor); // Use _parameters's reaction factor as an input to Update.

            Update( // Apply the change through Update before the following search work.
                _repairWeights, // Carry the computed repair weights into Update.
                _repairScores, // Carry the computed repair scores into Update.
                _repairUsage, // Carry the computed repair usage into Update.
                _parameters.ReactionFactor); // Use _parameters's reaction factor as an input to Update.

            SegmentUpdateCount++; // Advance the segment update count before processing the next candidate.
        } // Finish publication of this operation's outcome.

        public AdaptiveLargeNeighborhoodOperatorSelection GetCurrentSelectionMetrics( // Expose the result of get current selection metrics through the AdaptiveLargeNeighborhoodOperatorSelection contract.
            in AdaptiveLargeNeighborhoodOperatorSelection selection, // Receive the selection through the AdaptiveLargeNeighborhoodOperatorSelection contract.
            int iteration) // Use the current iteration index supplied by the caller.
        { // Resolve the requested value from the available inputs and state.
            if (iteration <= 0) // Handle the case where the current iteration index has no positive value.
                throw new ArgumentOutOfRangeException(nameof(iteration)); // Stop this path and report the exception instead of returning a partial result.

            return new AdaptiveLargeNeighborhoodOperatorSelection( // Package this path's result using AdaptiveLargeNeighborhoodOperatorSelection.
                selection.DestroyIndex, // Read the destroy index value for AdaptiveLargeNeighborhoodOperatorSelection.
                selection.RepairIndex, // Read the repair index value for AdaptiveLargeNeighborhoodOperatorSelection.
                _destroyWeights[selection.DestroyIndex], // Read the selected entry for input 3 to AdaptiveLargeNeighborhoodOperatorSelection.
                _repairWeights[selection.RepairIndex]); // Read the selected entry for input 4 to AdaptiveLargeNeighborhoodOperatorSelection.
        } // End the lookup after resolving the requested value or its failure path.

        private static double[] CreateUniform( // Construct the uniform consumed by the caller.
            int length, // Receive the length through the int contract.
            double value) // Receive the value through the double contract.
        { // Prepare the inputs and configuration assembled by CreateUniform.
            var result = // Keep the result local to the operation that uses it below.
                new double[length]; // Reserve the ordered storage for result before its entries are used.

            Array.Fill( // Initialize the selected region with a uniform value.
                result, // Supply result as input 1 to Fill.
                value); // Supply value as input 2 to Fill.

            return result; // Pass the resulting result back to the caller.
        } // Finish construction before returning the requested component or value.

        private static void Update( // Apply the next  update within this operation.
            double[] weights, // Use the configured weight data supplied by the caller.
            double[] scores, // Receive the scores through the double[] contract.
            int[] usage, // Receive the usage through the int[] contract.
            double reactionFactor) // Receive the reaction factor through the double contract.
        { // Keep the intermediate state for Update local to this update.
            for (int i = 0; i < weights.Length; i++) // Visit each element of weights in index order.
            { // Process the current item selected by the i index.
                weights[i] = // Write the indexed entry from the configured weight data into its indexed slot.
                    AdaptiveLargeNeighborhoodAdaptation.UpdateWeight( // Use the result of UpdateWeight to refresh the selected buffer entry.
                        weights[i], // Pass the selected entry from weights to UpdateWeight.
                        scores[i], // Pass the selected entry from scores to UpdateWeight.
                        usage[i], // Pass the selected entry from usage to UpdateWeight.
                        reactionFactor); // Carry the computed reaction factor into UpdateWeight.

                scores[i] = // Store this step's value in the selected entry of scores.
                    0.0; // Store the updated value for later work in this operation.

                usage[i] = // Store this step's value in the selected entry of usage.
                    0; // Store the updated value for later work in this operation.
            } // Finish the current indexed update before advancing i.
        } // Finish the update before the next search step observes the resulting state.
    } // End the scope of the members that make up Session.
} // End the scope of the members that make up IndependentSegmentedRouletteOperatorSelectionStrategy.
