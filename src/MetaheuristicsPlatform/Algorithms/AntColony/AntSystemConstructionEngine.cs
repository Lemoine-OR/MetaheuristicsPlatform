using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.AntColony; // Keep the following types in the MetaheuristicsPlatform.Algorithms.AntColony namespace.

/// <summary>
/// Shared constructive transition engine for Ant System descendants.
/// Canonical Ant System uses q0=0 and therefore keeps pure proportional
/// selection. ACS uses the pseudo-random proportional rule with q0>0.
/// </summary>
internal sealed class AntSystemConstructionEngine<
    TSolution,
    TComponent,
    TPheromoneKey,
    TEnumerator>
    where TPheromoneKey : notnull // Require TPheromoneKey to satisfy the operations used by this generic implementation.
    where TEnumerator : struct, IAntColonyCandidateEnumerator<TComponent> // Require TEnumerator to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for AntSystemConstructionEngine within this type.
    private readonly IAntColonyConstructionModel<
        TSolution,
        TComponent,
        TPheromoneKey,
        TEnumerator> _model;

    public AntSystemConstructionEngine(
        IAntColonyConstructionModel<
            TSolution,
            TComponent,
            TPheromoneKey,
            TEnumerator> model)
    { // Establish the initial state of AntSystemConstructionEngine.
        _model = model ?? throw new ArgumentNullException(nameof(model)); // Set the model for later work on this path.
    } // Complete AntSystemConstructionEngine construction after its initialization steps.

    public AntColonyConstructionResult<TSolution, TPheromoneKey> Construct(
        IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        AntSystemPheromoneMemory<TPheromoneKey> pheromones, // Receive the pheromones through the AntSystemPheromoneMemory<TPheromoneKey> contract.
        double alpha, // Receive the alpha through the double contract.
        double beta, // Receive the beta through the double contract.
        int maximumConstructionSteps, // Receive the maximum construction steps through the int contract.
        CancellationToken cancellationToken, // Receive the cancellation signal owned by the caller.
        double exploitationProbability = 0.0, // Receive the exploitation probability through the double contract.
        Action<TPheromoneKey>? selectedKeyUpdate = null) // Receive the selected key update through the Action<TPheromoneKey>? contract.
    { // Prepare the local state needed to produce the result of Construct.
        if (!double.IsFinite(exploitationProbability) || // Reject the invalid input or state before the remaining operation can use it.
            exploitationProbability < 0.0 ||
            exploitationProbability > 1.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(exploitationProbability)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        TSolution solution = // Compute the solution representation once for the operations that follow.
            _model.CreateInitialSolution(problem, random); // Compute the solution representation using the operation and inputs below.

        var path =
            new List<TPheromoneKey>(); // Construct the value used for path before invoking its consumers.

        int steps = 0;
        long transitionEvaluations = 0;

        while (!_model.IsComplete(in solution, problem)) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            if (steps >= maximumConstructionSteps) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Ant construction exceeded MaximumConstructionSteps before producing a complete solution."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Continue into the operation only when the guard permits it.

            TEnumerator enumerator =
                _model.GetCandidateEnumerator(in solution, problem); // Use the result of GetCandidateEnumerator as the enumerator for subsequent work.

            var components = new List<TComponent>();
            var keys = new List<TPheromoneKey>();
            var logWeights = new List<double>();

            while (enumerator.MoveNext(out TComponent component)) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

                TPheromoneKey key =
                    _model.GetPheromoneKey( // Compute key from the inputs supplied in the following call.
                        in solution, // Pass the solution representation to GetPheromoneKey.
                        in component, // Pass component by read-only reference to GetPheromoneKey.
                        problem); // Pass the problem definition to GetPheromoneKey.

                double tau =
                    pheromones.Get(key); // Use the result of Get as the tau for subsequent work.

                if (!double.IsFinite(tau) || tau <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                        "Ant Colony Optimization requires finite strictly-positive pheromone values."); // Supply this fixed value at argument 1 of InvalidOperationException.
                } // Keep the validation failure inside the guard condition.

                double logWeight =
                    alpha == 0.0 // Resolve log weight using the condition that selects the appropriate value.
                        ? 0.0 // Use this value when the preceding condition holds.
                        : alpha * Math.Log(tau); // Use this alternative when the preceding condition fails.

                if (beta > 0.0) // Enter this case when the value reaches the upper side of the comparison boundary.
                { // Keep the work that depends on this condition within the guarded path.
                    double eta =
                        _model.EvaluateHeuristic( // Compute eta from the inputs supplied in the following call.
                            in solution, // Supply the solution representation to the evaluation operation.
                            in component, // Pass component by read-only reference to EvaluateHeuristic.
                            problem); // Supply the problem definition to the evaluation operation.

                    if (!double.IsFinite(eta) || eta <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
                    { // Reject values that fail the numeric validity check before further arithmetic.
                        throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                            "Ant Colony Optimization requires finite strictly-positive heuristic information when Beta is positive."); // Supply this fixed value at argument 1 of InvalidOperationException.
                    } // Keep the validation failure inside the guard condition.

                    logWeight += // Accumulate this contribution in the log weight.
                        beta * Math.Log(eta); // Compute the next log weight from the following expression.
                } // Rejoin the enclosing operation after handling this condition.

                components.Add(component);
                keys.Add(key);
                logWeights.Add(logWeight);
                transitionEvaluations++;
            } // Return to the condition before attempting another pass.

            if (components.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Ant construction reached an incomplete solution with no feasible candidate."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Continue into the operation only when the guard permits it.

            int selectedIndex;

            if (exploitationProbability > 0.0 && // Require all the stated predicates before taking this branch.
                random.NextDouble() < exploitationProbability) // Draw the stochastic input from the current random source.
            { // Keep the work that requires this condition separate from its alternative.
                selectedIndex = 0; // Set the selected index for later work on this path.

                for (int i = 1; i < logWeights.Count; i++) // Process the indexed range using i to select the current entry.
                { // Process the current item selected by the i index.
                    if (logWeights[i] > logWeights[selectedIndex]) // Enter this case when the value reaches the upper side of the comparison boundary.
                    { // Keep the work that depends on this condition within the guarded path.
                        selectedIndex = i; // Set the selected index for later work on this path.
                    } // Rejoin the enclosing operation after handling this condition.
                } // Finish the current indexed update before advancing i.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                // Gumbel-max is exactly equivalent to proportional categorical
                // sampling while remaining numerically stable in log space.
                selectedIndex = 0; // Set the selected index for later work on this path.
                double selectedScore = double.NegativeInfinity;

                for (int i = 0; i < logWeights.Count; i++) // Process the indexed range using i to select the current entry.
                { // Process the current item selected by the i index.
                    double u = random.NextDouble();

                    if (!double.IsFinite(u) || u < 0.0 || u >= 1.0) // Reject the invalid input or state before the remaining operation can use it.
                    { // Reject values that fail the numeric validity check before further arithmetic.
                        throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                            "The random source returned a value outside [0,1)."); // Supply this fixed value at argument 1 of InvalidOperationException.
                    } // Keep the validation failure inside the guard condition.

                    u = Math.Max(double.Epsilon, u); // Replace the u with the value returned by Max.

                    double gumbel =
                        -Math.Log(-Math.Log(u)); // Compute the initial gumbel with the indicated sign or logical test.

                    double score =
                        logWeights[i] + gumbel;

                    if (score > selectedScore) // Enter this case when the value reaches the upper side of the comparison boundary.
                    { // Keep the work that depends on this condition within the guarded path.
                        selectedScore = score; // Set the selected score for later work on this path.
                        selectedIndex = i; // Set the selected index for later work on this path.
                    } // Rejoin the enclosing operation after handling this condition.
                } // Finish the current indexed update before advancing i.
            } // Finish the alternative path before continuing.

            TComponent selectedComponent =
                components[selectedIndex];

            TPheromoneKey selectedKey =
                keys[selectedIndex];

            _model.ApplyComponent( // Apply the prepared operation through ApplyComponent at this point.
                ref solution, // Pass the solution representation to the update or repair operation.
                in selectedComponent, // Pass selectedComponent by read-only reference to ApplyComponent.
                problem); // Pass the problem definition to the update or repair operation.

            path.Add(selectedKey);
            selectedKeyUpdate?.Invoke(selectedKey);
            steps++;
        } // Return to the condition before attempting another pass.

        return new AntColonyConstructionResult<TSolution, TPheromoneKey>( // Package this path's result using AntColonyConstructionResult<TSolution, TPheromoneKey>.
            solution, // Pass the solution representation to AntColonyConstructionResult<TSolution, TPheromoneKey>.
            path, // Supply path as input 2 to AntColonyConstructionResult<TSolution, TPheromoneKey>.
            steps, // Supply steps as input 3 to AntColonyConstructionResult<TSolution, TPheromoneKey>.
            transitionEvaluations); // Supply transitionEvaluations as input 4 to AntColonyConstructionResult<TSolution, TPheromoneKey>.
    } // End Construct after resolving its result or failure path.
} // End the scope of the members that make up AntSystemConstructionEngine.
