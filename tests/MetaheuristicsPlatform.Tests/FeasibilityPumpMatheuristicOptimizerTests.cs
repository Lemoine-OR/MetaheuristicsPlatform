using MetaheuristicsPlatform.Algorithms.Matheuristics.FeasibilityPump; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Matheuristics; // Use the shared domain, subproblem, and result contracts for exact repair.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class FeasibilityPumpMatheuristicOptimizerTests // Group the exact-repair and registration checks for this optimizer.
{ // Keep scenario setup and checks for FeasibilityPumpMatheuristicOptimizerTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Optimize_UsesExactRepairDomain_AndFactoryCreatesCanonicalType() // Verify that the optimizer uses exact repair and that the factory resolves its canonical type.
    { // Set up the input and exercise the contract under test.
        TestDomain domain = new(); // Create an independent deterministic domain for this run.

        MatheuristicOptimizationResult result = // Retain the result and repair trace for the outcome checks below.
            new FeasibilityPumpMatheuristicOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                domain, // Supply the fixture that provides the objective and exact subproblem operations.
                new FeasibilityPumpMatheuristicParameters(), // Run with the optimizer's default repair parameters.
                new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
                { // Supply the configuration values before the constructed object is used.
                    Seed = 77553311UL // Fix the random stream for repeatable execution of this fixture.
                }, // Finish the run options with the fixed seed in place.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.True(double.IsFinite(result.BestObjective)); // Require a finite objective from the hybrid search.
        Assert.True(result.Best.IsIntegerFeasible); // Require the returned best point to satisfy the integer feasibility contract.
        Assert.NotEmpty(result.ExactRepairTrace); // Verify that the optimizer recorded at least one repair event.
        Assert.True(result.BestObjective <= 7.0); // Check that the best feasible value reaches the fixture's objective bound.
        Assert.True(result.ExactSolves + result.RelaxationSolves > 0); // Require at least one invocation of the domain's exact or relaxation solver.

        Assert.IsType<FeasibilityPumpMatheuristicOptimizer>( // Verify that the returned instance has the expected concrete implementation type.
            MetaheuristicFactory.Create<FeasibilityPumpMatheuristicOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.FeasibilityPumpMatheuristic)); // Use the stable registry identifier for the algorithm variant under test.
    } // End the scenario after all assertions have been evaluated.


    private sealed class TestDomain : // Keep the deterministic test problem and its solver behavior local to the fixture.
        IExactRepairMatheuristicDomain // Implement the exact subproblem operations required by the hybrid optimizer.
    { // Keep scenario setup and checks for TestDomain together.
        private static readonly MatheuristicVariableKind[] Kinds = // Describe the variable representation accepted by the exact-repair fixture.
        { // List the variable kinds in the same order used to enumerate assignments.
            MatheuristicVariableKind.Binary, // Restrict this decision coordinate to the inactive or active binary value.
            MatheuristicVariableKind.Binary, // Restrict this decision coordinate to the inactive or active binary value.
            MatheuristicVariableKind.Binary, // Restrict this decision coordinate to the inactive or active binary value.
            MatheuristicVariableKind.Binary // Restrict this decision coordinate to the inactive or active binary value.
        }; // Preserve the order of variable kinds for the fixture's dimension and feasibility checks.

        private static readonly double[] Weights = // Define the fixed coefficients used to score binary assignments.
        { // Align these objective coefficients with the fixture's variable indices.
            4.0, // Set the linear objective contribution for the corresponding active variable.
            1.0, // Set the linear objective contribution for the corresponding active variable.
            3.0, // Set the linear objective contribution for the corresponding active variable.
            2.0 // Set the linear objective contribution for the corresponding active variable.
        }; // Keep the coefficients in the same order as the candidate coordinates.

        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.

        public IReadOnlyList<MatheuristicVariableKind> VariableKinds => Kinds; // Expose the fixture representation to the optimizer through the exact-domain contract.

        public MatheuristicPoint CreateInitial( // Construct a feasible starting point for the four-variable fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Assemble the fixture supplied by CreateInitial.
            int choice = random.NextInt32(4); // Select a starting assignment using the supplied random source.

            double[] values = // Hold the resulting coordinates in domain order.
                choice switch // Interpret the draw as one of the prepared assignments.
                { // Keep the candidate patterns together for this fixture.
                    0 => new[] { 1.0, 0.0, 1.0, 0.0 }, // Activate the first and third variables in this initial case.
                    1 => new[] { 1.0, 0.0, 0.0, 1.0 }, // Activate the first and fourth variables in this initial case.
                    2 => new[] { 0.0, 1.0, 1.0, 0.0 }, // Activate the second and third variables in this initial case.
                    _ => new[] { 0.0, 1.0, 0.0, 1.0 } // Activate the second and fourth variables in the remaining case.
                }; // Finish preparing an assignment with two active variables.

            return new MatheuristicPoint( // Return the point together with its objective and feasibility flag.
                values, // Supply the chosen coordinates.
                Evaluate(values), // Compute the objective using the same fixed weights as later evaluations.
                true); // Mark the prepared assignment as integer-feasible.
        } // Keep fixture construction outside the assertions so the test can focus on the outcome.

        public double Evaluate( // Compute the fixture's linear weighted objective.
            IReadOnlyList<double> values) // Receive decision values in the same order as the weights.
        { // Accumulate one contribution per variable.
            double total = 0.0; // Initialize the weighted sum to zero.

            for (int index = 0; index < Weights.Length; index++) // Visit each element of Weights in index order.
                total += // Add the current variable's contribution.
                    Weights[index] * // Use the weight associated with this variable.
                    values[index]; // Multiply it by the corresponding decision value.

            return total; // Return the total objective used to compare feasible points.
        } // End objective evaluation after all coefficients contribute.

        public bool IsIntegerFeasible( // Test the domain's cardinality and binary constraints.
            IReadOnlyList<double> values) // Receive the candidate coordinates in domain order.
        { // Reject dimension mismatches before scanning the variables.
            if (values.Count != Kinds.Length) // Require one coordinate for each declared variable.
                return false; // Report a dimension mismatch as infeasible.

            int selected = 0; // Count the variables set to their active binary value.

            for (int index = 0; index < values.Count; index++) // Process the supplied variables in index order.
            { // Process the current item selected by the index index.
                double rounded = // Compute the nearest integral representative for comparison.
                    Math.Round( // Use the fixture's deterministic midpoint rule.
                        values[index], // Inspect the actual coordinate rather than its clamped representation.
                        MidpointRounding.AwayFromZero); // Resolve midpoint values away from zero consistently.

                if (Math.Abs( // Check that the coordinate is near an admissible integer.
                        values[index] - // Compare the input with the rounded candidate.
                        rounded) > 1e-9 || // Use the fixture's integrality tolerance.
                    (rounded != 0.0 && // Restrict acceptable rounded values to the two binary choices.
                     rounded != 1.0)) // Allow one as the active alternative to zero.
                    return false; // Reject fractional or nonbinary candidate values.

                if (rounded == 1.0) // Count a coordinate only if its accepted binary value is active.
                    selected++; // Accumulate the selected variable count.
            } // Finish the current indexed update before advancing index.

            return selected == 2; // Require exactly two active variables in this fixture.
        } // Return the feasibility result after the cardinality check.

        public MatheuristicSolveResult SolveRelaxation( // Provide the deterministic relaxation used by this small test domain.
            ExactRepairRequest request, // Receive the target and restrictions imposed by the caller.
            CancellationToken cancellationToken) // Allow the enclosing run to cancel this solver call.
        { // Construct the relaxed point from fixed fixture data.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            double[] values = // Start from a deliberately fractional four-variable vector.
            { // Keep the coordinate order aligned with the test domain.
                0.15, // Set the baseline for the first binary variable.
                0.85, // Set the baseline for the second binary variable.
                0.25, // Set the baseline for the third binary variable.
                0.75 // Set the baseline for the fourth binary variable.
            }; // Finish the fractional starting vector before applying the request.

            if (request.TargetValues is not null) // Apply target bias only when the caller supplied target values.
            { // Keep the target blend separate from the domain restrictions below.
                for (int index = 0; index < values.Length; index++) // Visit each element of values in index order.
                    values[index] = // Replace the current coordinate with the target-biased value.
                        0.8 * // Weight the requested target heavily in this fixture.
                        request.TargetValues[index] + // Use the target value associated with this variable.
                        0.2 * // Preserve a smaller contribution from the baseline relaxation.
                        values[index]; // Read the baseline value before replacing it.
            } // Finish target blending before enforcing restrictions.

            HashSet<int>? allowed = // Prepare a membership lookup for the optional active set.
                request.AllowedActiveIndices is null // Distinguish a missing active set from an explicitly empty one.
                    ? null // Leave active indices unrestricted when no set was requested.
                    : new HashSet<int>( // Materialize the set for repeated membership checks.
                        request.AllowedActiveIndices); // Use the indices supplied by the repair request.

            if (allowed is not null) // Restrict activity only on the explicit-active-set path.
            { // Apply the restriction to the relaxed coordinates before bounds.
                for (int index = 0; index < values.Length; index++) // Visit each element of values in index order.
                    if (!allowed.Contains(index)) // Detect coordinates that must remain inactive.
                        values[index] = 0.0; // Reset a forbidden coordinate to the inactive binary value.
            } // Finish applying the active set.

            foreach (KeyValuePair<int, double> fixedValue in // Process the requested fixed coordinates.
                request.FixedValues) // Keep each index associated with its requested value.
                values[fixedValue.Key] = // Overwrite the provisional value at the fixed variable.
                    fixedValue.Value; // Use the exact value the caller supplied.

            foreach (KeyValuePair<int, MatheuristicVariableBound> bound in // Visit each variable with an explicit interval.
                request.Bounds) // Read the interval constraints in the request.
                values[bound.Key] = // Project the provisional value at this index into its interval.
                    Math.Clamp( // Apply the requested bounds after target and fixing adjustments.
                        values[bound.Key], // Project the existing relaxed value.
                        bound.Value.Lower, // Use the lower endpoint of the requested interval.
                        bound.Value.Upper); // Use the upper endpoint of the requested interval.

            double[] reducedCosts = // Provide deterministic reduced costs for downstream ranking.
            { // Keep one reduced-cost entry per decision variable.
                2.0, // Assign the first variable a positive reduced cost.
                -1.0, // Assign the second variable a negative reduced cost.
                1.0, // Assign the third variable a positive reduced cost.
                -0.5 // Assign the fourth variable a smaller negative reduced cost.
            }; // Finish the reduced-cost vector in decision-variable order.

            return MatheuristicSolveResult.FromPoint( // Return a solved relaxation outcome for this deterministic fixture.
                new MatheuristicPoint( // Package the relaxed coordinates together with their metadata.
                    values, // Return the coordinates after imposing the request.
                    Evaluate(values), // Compute the fixture objective on the same returned coordinates.
                    IsIntegerFeasible(values), // Report whether the relaxation already meets integrality.
                    reducedCosts), // Attach the reduced costs used by downstream repair logic.
                exploredNodes: 1); // Report the fixture's single relaxation work unit.
        } // End the relaxation after constructing the result.

        public MatheuristicSolveResult SolveExact( // Implement the exact subproblem by exhaustive enumeration in the small fixture.
            ExactRepairRequest request, // Receive the constraints, reference values, and mode for the repair.
            CancellationToken cancellationToken) // Allow the optimizer or test runner to cancel the solver call.
        { // Set up the input restrictions before enumerating binary candidates.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            HashSet<int>? allowed = // Prepare repeated membership tests for the optional active set.
                request.AllowedActiveIndices is null // Distinguish an unrestricted request from one with a supplied set.
                    ? null // Keep every coordinate eligible when there is no active set.
                    : new HashSet<int>( // Materialize supplied indices for membership queries.
                        request.AllowedActiveIndices); // Respect the exact set received from the request.

            MatheuristicPoint? best = null; // Start without an incumbent feasible candidate.
            double bestKey = // Track the best mode-dependent ranking value separately from the original objective.
                double.PositiveInfinity; // Use an initial bound that admits the first finite candidate.

            for (int mask = 0; mask < 16; mask++) // Enumerate all sixteen assignments of four binary variables.
            { // Process the current item selected by the mask index.
                double[] values = // Hold the coordinates for the current mask.
                    new double[4]; // Allocate four coordinates matching the fixture's representation.

                for (int index = 0; index < values.Length; index++) // Visit each element of values in index order.
                    values[index] = // Set this coordinate from its corresponding bit.
                        (mask & (1 << index)) != 0 // Test the bit representing the current variable.
                            ? 1.0 // Use the active binary value when the bit is set.
                            : 0.0; // Use the inactive binary value when the bit is clear.

                if (!IsIntegerFeasible(values)) // Reject candidates that violate the fixture's integer feasibility rule.
                    continue; // Skip this mask before checking request-specific restrictions.

                if (allowed is not null && // Enforce the optional active-set restriction only when one was supplied.
                    Enumerable.Range(0, values.Length) // Examine all candidate coordinate indices.
                        .Any( // Reject the mask if any forbidden coordinate is active.
                            index => // Test a candidate coordinate by its variable index.
                                values[index] >= 0.5 && // Interpret a binary coordinate at or above the threshold as active.
                                !allowed.Contains(index))) // Require every active index to belong to the allowed set.
                    continue; // Skip assignments with any out-of-set active coordinate.

                bool rejected = false; // Track the first failed fixed-value or bound constraint.

                foreach (KeyValuePair<int, double> fixedValue in // Visit each coordinate constrained to a fixed value.
                    request.FixedValues) // Use the index-value pairs provided in the request.
                    if (Math.Abs( // Compare the candidate coordinate with its requested fixed value.
                            values[fixedValue.Key] - // Read the candidate value at the constrained index.
                            fixedValue.Value) > 1e-9) // Allow a small numerical tolerance around the fixed value.
                    { // Record a fixed-value violation before abandoning this assignment.
                        rejected = true; // Mark the current mask as invalid.
                        break; // Stop checking fixed values after the first violation.
                    } // Finish handling the fixed-value mismatch.

                if (rejected) // Check whether the fixed-value pass rejected this mask.
                    continue; // Skip an assignment that cannot satisfy the requested fixings.

                foreach (KeyValuePair<int, MatheuristicVariableBound> bound in // Inspect each interval restriction on a variable.
                    request.Bounds) // Read the bound pairs supplied by this subproblem.
                    if (values[bound.Key] < // Begin checking whether this coordinate lies below its lower endpoint.
                            bound.Value.Lower - 1e-9 || // Allow a tolerance at the lower endpoint.
                        values[bound.Key] > // Also check the coordinate against the upper endpoint.
                            bound.Value.Upper + 1e-9) // Allow the same tolerance at the upper endpoint.
                    { // Handle a value outside the permitted interval.
                        rejected = true; // Record that the mask cannot satisfy the requested bounds.
                        break; // Stop checking bounds after the first failure.
                    } // Finish handling the bound violation.

                if (rejected) // Check whether the bound pass rejected this mask.
                    continue; // Skip an assignment that cannot satisfy the requested intervals.

                if (request.HammingRadius is not null && // Apply a Hamming neighborhood only when the caller requested one.
                    request.ReferenceValues is not null && // Require a reference point before counting bit differences.
                    Hamming( // Measure the number of differing binary variables.
                        values, // Compare the candidate decoded from this mask.
                        request.ReferenceValues) > // Use the request's reference for the comparison.
                        request.HammingRadius.Value) // Require the Hamming count to stay within the requested radius.
                    continue; // Skip candidates outside the allowed Hamming neighborhood.

                if (request.DistanceLimit is not null && // Apply a distance cap only when one was requested.
                    request.ReferenceValues is not null && // Require a reference point before evaluating the distance.
                    Distance( // Compute the fixture's coordinate distance.
                        values, // Measure the candidate assignment from the current mask.
                        request.ReferenceValues) > // Use the supplied reference assignment.
                        request.DistanceLimit.Value + 1e-9) // Allow a small tolerance around the distance cap.
                    continue; // Skip assignments outside the requested distance neighborhood.

                double objective = // Retain the original objective separately from the repair ranking key.
                    Evaluate(values); // Evaluate the remaining feasible candidate on the fixture objective.

                if (request.ObjectiveCutoff is not null && // Enforce the objective cutoff only when one was requested.
                    objective > // Reject candidates whose original objective exceeds the cutoff.
                        request.ObjectiveCutoff.Value + 1e-9) // Accept values within the numerical comparison tolerance.
                    continue; // Skip masks outside the allowed objective range.

                double key = // Compute a ranking value for the requested subproblem mode.
                    request.Mode switch // Dispatch ranking according to the repair objective.
                    { // Keep the possible ranking objectives in one selection.
                        MatheuristicSolveMode.DistanceToTarget // Use target distance for a projection request.
                            when request.TargetValues is not null => // Require target values to compute the projection distance.
                            Distance( // Measure how far this assignment lies from the target.
                                values, // Supply the candidate coordinates for the distance.
                                request.TargetValues), // Compare with the caller's target vector.

                        MatheuristicSolveMode.WeightedDistanceAndObjective // Allow the caller to balance target distance and the original objective.
                            when request.TargetValues is not null => // Use weighted ranking only when the target is present.
                            (1.0 - request.OriginalObjectiveWeight) * // Assign the remaining weight to the distance term.
                            Distance( // Compute this assignment's distance contribution.
                                values, // Supply the current binary assignment.
                                request.TargetValues) + // Compare with the target provided for this subproblem.
                            request.OriginalObjectiveWeight * // Apply the requested original-objective weight.
                            objective, // Use the original objective value already evaluated for this assignment.

                        MatheuristicSolveMode.ProximityToReference // Rank proximity requests by the number of changed variables.
                            when request.ReferenceValues is not null => // Require the reference assignment before measuring proximity.
                            Hamming( // Compute the number of differing bits.
                                values, // Supply the binary assignment decoded from the current mask.
                                request.ReferenceValues), // Compare with the requested reference point.

                        _ => objective // Use the original objective when no special ranking case applies.
                    }; // Finish computing one comparable ranking key.

                if (key < bestKey - 1e-12 || // Replace the incumbent when the key is strictly better beyond tolerance.
                    (Math.Abs(key - bestKey) <= 1e-12 && // For near-equal keys, consult the original objective as a tie-breaker.
                     (best is null || // Allow an initial feasible assignment to establish the incumbent.
                      objective < best.Objective))) // Prefer the smaller original objective when ranking keys tie.
                { // Store the improved assignment together with its original objective.
                    bestKey = key; // Update the threshold used by subsequent comparisons.
                    best = // Replace the best point for this exact subproblem.
                        new MatheuristicPoint( // Package the selected assignment.
                            values, // Store the coordinates that passed every restriction.
                            objective, // Retain their original objective rather than the mode-dependent key.
                            true); // Mark the stored point as integer-feasible.
                } // Finish committing the new incumbent.
            } // Finish the current indexed update before advancing mask.

            return best is null // Return an exact-search outcome after visiting all masks.
                ? MatheuristicSolveResult.NoSolution(16) // Report that no feasible point was found if the incumbent is still absent.
                : MatheuristicSolveResult.FromPoint( // Otherwise return the selected feasible point.
                    best, // Supply the point with the best ranking key and tie-break value.
                    16); // Report the complete sixteen-mask search effort.
        } // End the exact subproblem after packaging its outcome.

        private static int Hamming( // Count variables whose interpreted binary states differ.
            IReadOnlyList<double> first, // Supply the first assignment.
            IReadOnlyList<double> second) // Supply the second assignment in the same variable order.
        { // Compare the assignments at matching indices.
            int distance = 0; // Start with no disagreements.

            for (int index = 0; index < first.Count; index++) // Visit each position of the first assignment.
                if ((first[index] >= 0.5) != // Use the shared binary threshold for the first coordinate.
                    (second[index] >= 0.5)) // Apply the same threshold to the corresponding second coordinate.
                    distance++; // Count a difference only when the interpreted states disagree.

            return distance; // Return the number of differing positions.
        } // Finish the binary proximity calculation.

        private static double Distance( // Compute the fixture's sum of absolute coordinate differences.
            IReadOnlyList<double> first, // Supply the first point in domain order.
            IReadOnlyList<double> second) // Supply the second point in the same coordinate order.
        { // Accumulate distance over matching coordinates.
            double distance = 0.0; // Initialize the nonnegative distance to zero.

            for (int index = 0; index < first.Count; index++) // Visit each coordinate of the first point.
                distance += // Add the difference from this coordinate.
                    Math.Abs( // Remove the sign so opposite deviations cannot cancel.
                        first[index] - // Use the first point's value at this index.
                        second[index]); // Subtract the second point's value at the same index.

            return distance; // Return the distance after accumulating the contributions from the compared inputs.
        } // Finish the comparison after accounting for every coordinate.
    } // End the fixture scope for TestDomain.

} // End the fixture scope for FeasibilityPumpMatheuristicOptimizerTests.
