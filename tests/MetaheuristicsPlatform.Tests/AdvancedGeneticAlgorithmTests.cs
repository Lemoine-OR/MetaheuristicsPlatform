using MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class AdvancedGeneticAlgorithmTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for AdvancedGeneticAlgorithmTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ComponentIdsAreStableAndDistinct() // Verify the scenario for component ids are stable and distinct.
    { // Set up the input and exercise the contract under test.
        string[] ids = // Keep the ids local to the operation that uses it below.
        [ // Provide the following sequence in the order expected by its consumer.
            GeneticAlgorithmComponentIds.TournamentSelection, // Include this entry in the order expected by the collection's consumer.
            GeneticAlgorithmComponentIds.TruncationSelection, // Include this entry in the order expected by the collection's consumer.
            GeneticAlgorithmComponentIds.LinearRankingSelection, // Include this entry in the order expected by the collection's consumer.
            GeneticAlgorithmComponentIds.ExponentialRankingSelection, // Include this entry in the order expected by the collection's consumer.
            GeneticAlgorithmComponentIds.ExplicitFitnessProportionateSelection, // Include this entry in the order expected by the collection's consumer.
            GeneticAlgorithmComponentIds.OnePointCrossover, // Include this entry in the order expected by the collection's consumer.
            GeneticAlgorithmComponentIds.TwoPointCrossover, // Include this entry in the order expected by the collection's consumer.
            GeneticAlgorithmComponentIds.UniformCrossover, // Include this entry in the order expected by the collection's consumer.
            GeneticAlgorithmComponentIds.PartiallyMappedCrossover, // Include this entry in the order expected by the collection's consumer.
            GeneticAlgorithmComponentIds.OrderCrossover, // Include this entry in the order expected by the collection's consumer.
            GeneticAlgorithmComponentIds.BoundedSimulatedBinaryCrossover, // Include this entry in the order expected by the collection's consumer.
            GeneticAlgorithmComponentIds.BitFlipMutation, // Include this entry in the order expected by the collection's consumer.
            GeneticAlgorithmComponentIds.IntegerRandomResetMutation, // Include this entry in the order expected by the collection's consumer.
            GeneticAlgorithmComponentIds.SwapMutation, // Include this entry in the order expected by the collection's consumer.
            GeneticAlgorithmComponentIds.InversionMutation, // Include this entry in the order expected by the collection's consumer.
            GeneticAlgorithmComponentIds.BoundedGaussianMutation, // Include this entry in the order expected by the collection's consumer.
            GeneticAlgorithmComponentIds.BoundedPolynomialMutation, // Include this entry in the order expected by the collection's consumer.
            GeneticAlgorithmComponentIds.GenerationalElitistReplacement, // Include this entry in the order expected by the collection's consumer.
            GeneticAlgorithmComponentIds.SteadyStateReplacement // Include this entry in the order expected by the collection's consumer.
        ]; // Complete the sequence of values supplied as this input.

        Assert.Equal(ids.Length, ids.Distinct().Count()); // Compare the observed result with the fixture's expectation.
        Assert.All(ids, id => Assert.StartsWith("ga.", id)); // Require every entry to satisfy the supplied condition.
        Assert.Equal("ga.crossover.pmx", GeneticAlgorithmComponentIds.PartiallyMappedCrossover); // Compare the observed result with the fixture's expectation.
        Assert.Equal("ga.crossover.ox1", GeneticAlgorithmComponentIds.OrderCrossover); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TruncationSelectionHonorsMinimization() // Verify the scenario for truncation selection honors minimization.
    { // Set up the input and exercise the contract under test.
        var selector = // Keep the selector local to the operation that uses it below.
            new TruncationGeneticParentSelectionMethod<int>(0.5); // Construct the value used for selector before invoking its consumers.

        int selected = // Keep the selected local to the operation that uses it below.
            selector.SelectParent( // Compute selected from the inputs supplied in the following call.
                Population(9.0, 1.0, 5.0, 2.0), // Use the value computed by Population as an input to SelectParent.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ScriptedRandomSource(ints: [1])); // Construct the value consumed as input 3 to SelectParent.

        Assert.Equal(3, selected); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TruncationSelectionHonorsMaximization() // Verify the scenario for truncation selection honors maximization.
    { // Set up the input and exercise the contract under test.
        var selector = // Keep the selector local to the operation that uses it below.
            new TruncationGeneticParentSelectionMethod<int>(0.5); // Construct the value used for selector before invoking its consumers.

        int selected = // Keep the selected local to the operation that uses it below.
            selector.SelectParent( // Compute selected from the inputs supplied in the following call.
                Population(9.0, 1.0, 5.0, 2.0), // Use the value computed by Population as an input to SelectParent.
                OptimizationSense.Maximize, // Treat higher objective values as preferable.
                new ScriptedRandomSource(ints: [0])); // Construct the value consumed as input 3 to SelectParent.

        Assert.Equal(0, selected); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LinearRankingPrefersBestAtLowThreshold() // Verify the scenario for linear ranking prefers best at low threshold.
    { // Set up the input and exercise the contract under test.
        var selector = // Keep the selector local to the operation that uses it below.
            new LinearRankingGeneticParentSelectionMethod<int>(2.0); // Construct the value used for selector before invoking its consumers.

        int selected = // Keep the selected local to the operation that uses it below.
            selector.SelectParent( // Compute selected from the inputs supplied in the following call.
                Population(10.0, 1.0, 5.0), // Use the value computed by Population as an input to SelectParent.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ScriptedRandomSource(doubles: [0.0])); // Construct the value consumed as input 3 to SelectParent.

        Assert.Equal(1, selected); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LinearRankingSupportsMaximization() // Verify the scenario for linear ranking supports maximization.
    { // Set up the input and exercise the contract under test.
        var selector = // Keep the selector local to the operation that uses it below.
            new LinearRankingGeneticParentSelectionMethod<int>(2.0); // Construct the value used for selector before invoking its consumers.

        int selected = // Keep the selected local to the operation that uses it below.
            selector.SelectParent( // Compute selected from the inputs supplied in the following call.
                Population(10.0, 1.0, 5.0), // Use the value computed by Population as an input to SelectParent.
                OptimizationSense.Maximize, // Treat higher objective values as preferable.
                new ScriptedRandomSource(doubles: [0.0])); // Construct the value consumed as input 3 to SelectParent.

        Assert.Equal(0, selected); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExponentialRankingUsesObjectiveRankNotRawMagnitude() // Verify the scenario for exponential ranking uses objective rank not raw magnitude.
    { // Set up the input and exercise the contract under test.
        var selector = // Keep the selector local to the operation that uses it below.
            new ExponentialRankingGeneticParentSelectionMethod<int>(1.0); // Construct the value used for selector before invoking its consumers.

        int selected = // Keep the selected local to the operation that uses it below.
            selector.SelectParent( // Compute selected from the inputs supplied in the following call.
                Population(-1000000.0, -2.0, -1.0), // Use the value computed by Population as an input to SelectParent.
                OptimizationSense.Maximize, // Treat higher objective values as preferable.
                new ScriptedRandomSource(doubles: [0.0])); // Construct the value consumed as input 3 to SelectParent.

        Assert.Equal(2, selected); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExplicitFitnessProportionateUsesSuppliedWeights() // Verify the scenario for explicit fitness proportionate uses supplied weights.
    { // Set up the input and exercise the contract under test.
        var selector = // Keep the selector local to the operation that uses it below.
            new ExplicitFitnessProportionateGeneticParentSelectionMethod<int>( // Construct the value used for selector before invoking its consumers.
                (member, sense) => member.Solution == 2 ? 10.0 : 0.0); // Provide the callback that supplies this argument's behavior when invoked.

        int selected = // Keep the selected local to the operation that uses it below.
            selector.SelectParent( // Compute selected from the inputs supplied in the following call.
                Population(100.0, -100.0, 0.0), // Use the value computed by Population as an input to SelectParent.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ScriptedRandomSource(doubles: [0.9])); // Construct the value consumed as input 3 to SelectParent.

        Assert.Equal(2, selected); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExplicitFitnessProportionateRejectsInvalidWeights() // Verify the scenario for explicit fitness proportionate rejects invalid weights.
    { // Set up the input and exercise the contract under test.
        var selector = // Keep the selector local to the operation that uses it below.
            new ExplicitFitnessProportionateGeneticParentSelectionMethod<int>( // Construct the value used for selector before invoking its consumers.
                (member, sense) => -1.0); // Provide the callback that supplies this argument's behavior when invoked.

        Assert.Throws<InvalidOperationException>(() => // Check how the operation rejects this invalid input or state.
            selector.SelectParent( // Supply the final input to SelectParent before using its outcome.
                Population(1.0, 2.0), // Use the value computed by Population as an input to SelectParent.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ScriptedRandomSource())); // Construct the value consumed as input 3 to SelectParent.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OnePointCrossoverExchangesSuffix() // Verify the scenario for one point crossover exchanges suffix.
    { // Set up the input and exercise the contract under test.
        var method = new OnePointGeneticCrossoverMethod<int>(); // Keep the method local to the operation that uses it below.

        GeneticOffspringPair<int[]> pair = // Keep the pair local to the operation that uses it below.
            method.Crossover( // Compute pair from the inputs supplied in the following call.
                [1, 2, 3, 4], // Supply the ordered entries as one input to the enclosing operation.
                [9, 8, 7, 6], // Supply the ordered entries as one input to the enclosing operation.
                new ArrayProblem<int>(), // Construct the value consumed as input 3 to Crossover.
                new ScriptedRandomSource(ints: [1])); // Construct the value consumed as input 4 to Crossover.

        Assert.Equal(new[] {1, 2, 7, 6}, pair.First); // Compare the observed result with the fixture's expectation.
        Assert.Equal(new[] {9, 8, 3, 4}, pair.Second); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TwoPointCrossoverExchangesSelectedSegment() // Verify the scenario for two point crossover exchanges selected segment.
    { // Set up the input and exercise the contract under test.
        var method = new TwoPointGeneticCrossoverMethod<int>(); // Keep the method local to the operation that uses it below.

        GeneticOffspringPair<int[]> pair = // Keep the pair local to the operation that uses it below.
            method.Crossover( // Compute pair from the inputs supplied in the following call.
                [1, 2, 3, 4, 5], // Supply the ordered entries as one input to the enclosing operation.
                [9, 8, 7, 6, 0], // Supply the ordered entries as one input to the enclosing operation.
                new ArrayProblem<int>(), // Construct the value consumed as input 3 to Crossover.
                new ScriptedRandomSource(ints: [1, 2])); // Construct the value consumed as input 4 to Crossover.

        Assert.Equal(new[] {1, 8, 7, 6, 5}, pair.First); // Compare the observed result with the fixture's expectation.
        Assert.Equal(new[] {9, 2, 3, 4, 0}, pair.Second); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void UniformCrossoverWithUnitProbabilitySwapsEveryLocus() // Verify the scenario for uniform crossover with unit probability swaps every locus.
    { // Set up the input and exercise the contract under test.
        var method = // Keep the method local to the operation that uses it below.
            new UniformGeneticCrossoverMethod<int>(1.0); // Construct the value used for method before invoking its consumers.

        GeneticOffspringPair<int[]> pair = // Keep the pair local to the operation that uses it below.
            method.Crossover( // Compute pair from the inputs supplied in the following call.
                [1, 2, 3], // Supply the ordered entries as one input to the enclosing operation.
                [4, 5, 6], // Supply the ordered entries as one input to the enclosing operation.
                new ArrayProblem<int>(), // Construct the value consumed as input 3 to Crossover.
                new ScriptedRandomSource(doubles: [0.9, 0.9, 0.9])); // Construct the value consumed as input 4 to Crossover.

        Assert.Equal(new[] {4, 5, 6}, pair.First); // Compare the observed result with the fixture's expectation.
        Assert.Equal(new[] {1, 2, 3}, pair.Second); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void UniformCrossoverWithZeroProbabilityCopiesParents() // Verify the scenario for uniform crossover with zero probability copies parents.
    { // Set up the input and exercise the contract under test.
        var method = // Keep the method local to the operation that uses it below.
            new UniformGeneticCrossoverMethod<int>(0.0); // Construct the value used for method before invoking its consumers.

        GeneticOffspringPair<int[]> pair = // Keep the pair local to the operation that uses it below.
            method.Crossover( // Compute pair from the inputs supplied in the following call.
                [1, 2], // Supply the ordered entries as one input to the enclosing operation.
                [3, 4], // Supply the ordered entries as one input to the enclosing operation.
                new ArrayProblem<int>(), // Construct the value consumed as input 3 to Crossover.
                new ScriptedRandomSource(doubles: [0.0, 0.0])); // Construct the value consumed as input 4 to Crossover.

        Assert.Equal(new[] {1, 2}, pair.First); // Compare the observed result with the fixture's expectation.
        Assert.Equal(new[] {3, 4}, pair.Second); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SequenceCrossoverRejectsLengthMismatch() // Verify the scenario for sequence crossover rejects length mismatch.
    { // Set up the input and exercise the contract under test.
        var method = new OnePointGeneticCrossoverMethod<int>(); // Keep the method local to the operation that uses it below.

        Assert.Throws<ArgumentException>(() => // Check how the operation rejects this invalid input or state.
            method.Crossover( // Supply the final input to Crossover before using its outcome.
                [1, 2], // Supply the ordered entries as one input to the enclosing operation.
                [1], // Supply the ordered entries as one input to the enclosing operation.
                new ArrayProblem<int>(), // Construct the value consumed as input 3 to Crossover.
                new ScriptedRandomSource())); // Construct the value consumed as input 4 to Crossover.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PmxPreservesPermutationAndCopiedSegment() // Verify the scenario for pmx preserves permutation and copied segment.
    { // Set up the input and exercise the contract under test.
        var method = // Keep the method local to the operation that uses it below.
            new PartiallyMappedGeneticCrossoverMethod<int>(); // Construct the value used for method before invoking its consumers.

        int[] first = [1, 2, 3, 4, 5, 6]; // Keep the first local to the operation that uses it below.
        int[] second = [4, 1, 2, 6, 5, 3]; // Keep the second local to the operation that uses it below.

        GeneticOffspringPair<int[]> pair = // Keep the pair local to the operation that uses it below.
            method.Crossover( // Compute pair from the inputs supplied in the following call.
                first, // Supply first as input 1 to Crossover.
                second, // Supply second as input 2 to Crossover.
                new ArrayProblem<int>(), // Construct the value consumed as input 3 to Crossover.
                new ScriptedRandomSource(ints: [1, 2])); // Construct the value consumed as input 4 to Crossover.

        Assert.Equal(first.OrderBy(value => value).ToArray(), pair.First.OrderBy(value => value).ToArray()); // Compare the observed result with the fixture's expectation.
        Assert.Equal(second.OrderBy(value => value).ToArray(), pair.Second.OrderBy(value => value).ToArray()); // Compare the observed result with the fixture's expectation.
        Assert.Equal(first[1], pair.First[1]); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PmxRejectsDuplicateAlleles() // Verify the scenario for pmx rejects duplicate alleles.
    { // Set up the input and exercise the contract under test.
        var method = // Keep the method local to the operation that uses it below.
            new PartiallyMappedGeneticCrossoverMethod<int>(); // Construct the value used for method before invoking its consumers.

        Assert.Throws<ArgumentException>(() => // Check how the operation rejects this invalid input or state.
            method.Crossover( // Supply the final input to Crossover before using its outcome.
                [1, 1, 2], // Supply the ordered entries as one input to the enclosing operation.
                [1, 2, 3], // Supply the ordered entries as one input to the enclosing operation.
                new ArrayProblem<int>(), // Construct the value consumed as input 3 to Crossover.
                new ScriptedRandomSource())); // Construct the value consumed as input 4 to Crossover.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PmxRejectsDifferentAlleleSets() // Verify the scenario for pmx rejects different allele sets.
    { // Set up the input and exercise the contract under test.
        var method = // Keep the method local to the operation that uses it below.
            new PartiallyMappedGeneticCrossoverMethod<int>(); // Construct the value used for method before invoking its consumers.

        Assert.Throws<ArgumentException>(() => // Check how the operation rejects this invalid input or state.
            method.Crossover( // Supply the final input to Crossover before using its outcome.
                [1, 2, 3], // Supply the ordered entries as one input to the enclosing operation.
                [1, 2, 4], // Supply the ordered entries as one input to the enclosing operation.
                new ArrayProblem<int>(), // Construct the value consumed as input 3 to Crossover.
                new ScriptedRandomSource())); // Construct the value consumed as input 4 to Crossover.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OrderCrossoverPreservesPermutationAndSegment() // Verify the scenario for order crossover preserves permutation and segment.
    { // Set up the input and exercise the contract under test.
        var method = // Keep the method local to the operation that uses it below.
            new OrderGeneticCrossoverMethod<int>(); // Construct the value used for method before invoking its consumers.

        int[] first = [1, 2, 3, 4, 5, 6]; // Keep the first local to the operation that uses it below.
        int[] second = [4, 1, 2, 6, 5, 3]; // Keep the second local to the operation that uses it below.

        GeneticOffspringPair<int[]> pair = // Keep the pair local to the operation that uses it below.
            method.Crossover( // Compute pair from the inputs supplied in the following call.
                first, // Supply first as input 1 to Crossover.
                second, // Supply second as input 2 to Crossover.
                new ArrayProblem<int>(), // Construct the value consumed as input 3 to Crossover.
                new ScriptedRandomSource(ints: [1, 2])); // Construct the value consumed as input 4 to Crossover.

        Assert.Equal(first.OrderBy(value => value).ToArray(), pair.First.OrderBy(value => value).ToArray()); // Compare the observed result with the fixture's expectation.
        Assert.Equal(first[1], pair.First[1]); // Compare the observed result with the fixture's expectation.
        Assert.Equal(first[2], pair.First[2]); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BoundedSbxKeepsChildrenInsideBounds() // Verify the scenario for bounded sbx keeps children inside bounds.
    { // Set up the input and exercise the contract under test.
        var method = // Keep the method local to the operation that uses it below.
            new BoundedSimulatedBinaryGeneticCrossoverMethod( // Construct the value used for method before invoking its consumers.
                [-1.0, -1.0], // Supply the ordered entries as one input to the enclosing operation.
                [1.0, 1.0], // Supply the ordered entries as one input to the enclosing operation.
                distributionIndex: 10.0, // Set the distribution index input explicitly for BoundedSimulatedBinaryGeneticCrossoverMethod.
                perVariableCrossoverProbability: 1.0); // Set the per variable crossover probability input explicitly for BoundedSimulatedBinaryGeneticCrossoverMethod.

        GeneticOffspringPair<double[]> pair = // Keep the pair local to the operation that uses it below.
            method.Crossover( // Compute pair from the inputs supplied in the following call.
                [-0.9, -0.2], // Supply the ordered entries as one input to the enclosing operation.
                [0.9, 0.8], // Supply the ordered entries as one input to the enclosing operation.
                new DoubleArrayProblem(), // Construct the value consumed as input 3 to Crossover.
                new ScriptedRandomSource( // Construct the value consumed as input 4 to Crossover.
                    doubles: [0.0, 0.25, 0.75, 0.0, 0.5, 0.25])); // Set the doubles input explicitly for ScriptedRandomSource.

        Assert.All(pair.First, value => Assert.InRange(value, -1.0, 1.0)); // Require every entry to satisfy the supplied condition.
        Assert.All(pair.Second, value => Assert.InRange(value, -1.0, 1.0)); // Require every entry to satisfy the supplied condition.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BoundedSbxLeavesEqualParentsEqual() // Verify the scenario for bounded sbx leaves equal parents equal.
    { // Set up the input and exercise the contract under test.
        var method = // Keep the method local to the operation that uses it below.
            new BoundedSimulatedBinaryGeneticCrossoverMethod( // Construct the value used for method before invoking its consumers.
                [0.0], // Supply the ordered entries as one input to the enclosing operation.
                [1.0], // Supply the ordered entries as one input to the enclosing operation.
                perVariableCrossoverProbability: 1.0); // Set the per variable crossover probability input explicitly for BoundedSimulatedBinaryGeneticCrossoverMethod.

        GeneticOffspringPair<double[]> pair = // Keep the pair local to the operation that uses it below.
            method.Crossover( // Compute pair from the inputs supplied in the following call.
                [0.25], // Supply the ordered entries as one input to the enclosing operation.
                [0.25], // Supply the ordered entries as one input to the enclosing operation.
                new DoubleArrayProblem(), // Construct the value consumed as input 3 to Crossover.
                new ScriptedRandomSource(doubles: [0.0])); // Construct the value consumed as input 4 to Crossover.

        Assert.Equal(0.25, pair.First[0]); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.25, pair.Second[0]); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BoundedSbxRejectsParentOutsideBounds() // Verify the scenario for bounded sbx rejects parent outside bounds.
    { // Set up the input and exercise the contract under test.
        var method = // Keep the method local to the operation that uses it below.
            new BoundedSimulatedBinaryGeneticCrossoverMethod( // Construct the value used for method before invoking its consumers.
                [0.0], // Supply the ordered entries as one input to the enclosing operation.
                [1.0]); // Supply the ordered entries as one input to the enclosing operation.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            method.Crossover( // Supply the final input to Crossover before using its outcome.
                [-0.1], // Supply the ordered entries as one input to the enclosing operation.
                [0.5], // Supply the ordered entries as one input to the enclosing operation.
                new DoubleArrayProblem(), // Construct the value consumed as input 3 to Crossover.
                new ScriptedRandomSource())); // Construct the value consumed as input 4 to Crossover.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BitFlipMutationUsesPerBitProbability() // Verify the scenario for bit flip mutation uses per bit probability.
    { // Set up the input and exercise the contract under test.
        var method = // Keep the method local to the operation that uses it below.
            new BitFlipGeneticMutationMethod(0.5); // Construct the value used for method before invoking its consumers.

        bool[] solution = [false, false, true, true]; // Keep the solution local to the operation that uses it below.

        method.Mutate( // Perform the mutate operation before continuing with this path.
            solution, // Pass the solution representation to Mutate.
            new BoolArrayProblem(), // Construct the value consumed as input 2 to Mutate.
            new ScriptedRandomSource( // Construct the value consumed as input 3 to Mutate.
                doubles: [0.1, 0.9, 0.2, 0.8])); // Set the doubles input explicitly for ScriptedRandomSource.

        Assert.Equal(new[] {true, false, false, true}, solution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void IntegerRandomResetStaysInsideBoundsAndChangesSelectedGene() // Verify the scenario for integer random reset stays inside bounds and changes selected gene.
    { // Set up the input and exercise the contract under test.
        var method = // Keep the method local to the operation that uses it below.
            new IntegerRandomResetGeneticMutationMethod( // Construct the value used for method before invoking its consumers.
                [0, 10], // Supply the ordered entries as one input to the enclosing operation.
                [3, 13], // Supply the ordered entries as one input to the enclosing operation.
                perGeneProbability: 1.0); // Set the per gene probability input explicitly for IntegerRandomResetGeneticMutationMethod.

        int[] solution = [1, 11]; // Keep the solution local to the operation that uses it below.

        method.Mutate( // Perform the mutate operation before continuing with this path.
            solution, // Pass the solution representation to Mutate.
            new IntArrayProblem(), // Construct the value consumed as input 2 to Mutate.
            new ScriptedRandomSource( // Construct the value consumed as input 3 to Mutate.
                doubles: [0.0, 0.0], // Set the doubles input explicitly for ScriptedRandomSource.
                ints: [0, 1])); // Set the ints input explicitly for ScriptedRandomSource.

        Assert.InRange(solution[0], 0, 2); // Verify that the observed value lies within the specified interval.
        Assert.InRange(solution[1], 10, 12); // Verify that the observed value lies within the specified interval.
        Assert.NotEqual(1, solution[0]); // Check that the result differs from the excluded value.
        Assert.NotEqual(11, solution[1]); // Check that the result differs from the excluded value.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void IntegerRandomResetRejectsIntervalWiderThanRandomContract() // Verify the scenario for integer random reset rejects interval wider than random contract.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentException>(() => // Check how the operation rejects this invalid input or state.
            new IntegerRandomResetGeneticMutationMethod( // Construct the IntegerRandomResetGeneticMutationMethod value consumed at this point.
                [int.MinValue], // Supply the ordered entries as one input to the enclosing operation.
                [int.MaxValue], // Supply the ordered entries as one input to the enclosing operation.
                perGeneProbability: 1.0)); // Set the per gene probability input explicitly for IntegerRandomResetGeneticMutationMethod.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SwapMutationExchangesTwoDistinctPositions() // Verify the scenario for swap mutation exchanges two distinct positions.
    { // Set up the input and exercise the contract under test.
        var method = // Keep the method local to the operation that uses it below.
            new SwapGeneticMutationMethod<int>(); // Construct the value used for method before invoking its consumers.

        int[] solution = [1, 2, 3, 4]; // Keep the solution local to the operation that uses it below.

        method.Mutate( // Perform the mutate operation before continuing with this path.
            solution, // Pass the solution representation to Mutate.
            new IntArrayProblem(), // Construct the value consumed as input 2 to Mutate.
            new ScriptedRandomSource(ints: [1, 1])); // Construct the value consumed as input 3 to Mutate.

        Assert.Equal(new[] {1, 3, 2, 4}, solution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InversionMutationReversesSelectedSegment() // Verify the scenario for inversion mutation reverses selected segment.
    { // Set up the input and exercise the contract under test.
        var method = // Keep the method local to the operation that uses it below.
            new InversionGeneticMutationMethod<int>(); // Construct the value used for method before invoking its consumers.

        int[] solution = [1, 2, 3, 4, 5]; // Keep the solution local to the operation that uses it below.

        method.Mutate( // Perform the mutate operation before continuing with this path.
            solution, // Pass the solution representation to Mutate.
            new IntArrayProblem(), // Construct the value consumed as input 2 to Mutate.
            new ScriptedRandomSource(ints: [1, 2])); // Construct the value consumed as input 3 to Mutate.

        Assert.Equal(5, solution.Length); // Compare the observed result with the fixture's expectation.
        Assert.Equal(new[] {1, 4, 3, 2, 5}, solution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BoundedGaussianMutationProjectsToBounds() // Verify the scenario for bounded gaussian mutation projects to bounds.
    { // Set up the input and exercise the contract under test.
        var method = // Keep the method local to the operation that uses it below.
            new BoundedGaussianGeneticMutationMethod( // Construct the value used for method before invoking its consumers.
                [0.0], // Supply the ordered entries as one input to the enclosing operation.
                [1.0], // Supply the ordered entries as one input to the enclosing operation.
                standardDeviation: 100.0, // Set the standard deviation input explicitly for BoundedGaussianGeneticMutationMethod.
                perGeneProbability: 1.0); // Set the per gene probability input explicitly for BoundedGaussianGeneticMutationMethod.

        double[] solution = [0.5]; // Keep the solution local to the operation that uses it below.

        method.Mutate( // Perform the mutate operation before continuing with this path.
            solution, // Pass the solution representation to Mutate.
            new DoubleArrayProblem(), // Construct the value consumed as input 2 to Mutate.
            new ScriptedRandomSource( // Construct the value consumed as input 3 to Mutate.
                doubles: [0.0, 0.5, 0.0])); // Set the doubles input explicitly for ScriptedRandomSource.

        Assert.InRange(solution[0], 0.0, 1.0); // Verify that the observed value lies within the specified interval.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BoundedPolynomialMutationStaysInsideBounds() // Verify the scenario for bounded polynomial mutation stays inside bounds.
    { // Set up the input and exercise the contract under test.
        var method = // Keep the method local to the operation that uses it below.
            new BoundedPolynomialGeneticMutationMethod( // Construct the value used for method before invoking its consumers.
                [0.0, -2.0], // Supply the ordered entries as one input to the enclosing operation.
                [1.0, 2.0], // Supply the ordered entries as one input to the enclosing operation.
                distributionIndex: 20.0, // Set the distribution index input explicitly for BoundedPolynomialGeneticMutationMethod.
                perGeneProbability: 1.0); // Set the per gene probability input explicitly for BoundedPolynomialGeneticMutationMethod.

        double[] solution = [0.5, 0.0]; // Keep the solution local to the operation that uses it below.

        method.Mutate( // Perform the mutate operation before continuing with this path.
            solution, // Pass the solution representation to Mutate.
            new DoubleArrayProblem(), // Construct the value consumed as input 2 to Mutate.
            new ScriptedRandomSource( // Construct the value consumed as input 3 to Mutate.
                doubles: [0.0, 0.1, 0.0, 0.9])); // Set the doubles input explicitly for ScriptedRandomSource.

        Assert.InRange(solution[0], 0.0, 1.0); // Verify that the observed value lies within the specified interval.
        Assert.InRange(solution[1], -2.0, 2.0); // Verify that the observed value lies within the specified interval.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BoundedPolynomialMutationWithZeroProbabilityIsNoOp() // Verify the scenario for bounded polynomial mutation with zero probability is no op.
    { // Set up the input and exercise the contract under test.
        var method = // Keep the method local to the operation that uses it below.
            new BoundedPolynomialGeneticMutationMethod( // Construct the value used for method before invoking its consumers.
                [0.0], // Supply the ordered entries as one input to the enclosing operation.
                [1.0], // Supply the ordered entries as one input to the enclosing operation.
                perGeneProbability: 0.0); // Set the per gene probability input explicitly for BoundedPolynomialGeneticMutationMethod.

        double[] solution = [0.25]; // Keep the solution local to the operation that uses it below.

        method.Mutate( // Perform the mutate operation before continuing with this path.
            solution, // Pass the solution representation to Mutate.
            new DoubleArrayProblem(), // Construct the value consumed as input 2 to Mutate.
            new ScriptedRandomSource(doubles: [0.0])); // Construct the value consumed as input 3 to Mutate.

        Assert.Equal(0.25, solution[0]); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RealMutationsRejectSolutionOutsideBounds() // Verify the scenario for real mutations reject solution outside bounds.
    { // Set up the input and exercise the contract under test.
        var gaussian = // Keep the gaussian local to the operation that uses it below.
            new BoundedGaussianGeneticMutationMethod( // Construct the value used for gaussian before invoking its consumers.
                [0.0], // Supply the ordered entries as one input to the enclosing operation.
                [1.0], // Supply the ordered entries as one input to the enclosing operation.
                standardDeviation: 1.0, // Set the standard deviation input explicitly for BoundedGaussianGeneticMutationMethod.
                perGeneProbability: 1.0); // Set the per gene probability input explicitly for BoundedGaussianGeneticMutationMethod.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            gaussian.Mutate( // Supply the final input to Mutate before using its outcome.
                [2.0], // Supply the ordered entries as one input to the enclosing operation.
                new DoubleArrayProblem(), // Construct the value consumed as input 2 to Mutate.
                new ScriptedRandomSource())); // Construct the value consumed as input 3 to Mutate.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AdvancedReferencesKeepVerifiedDoisAndExplicitNulls() // Verify the scenario for advanced references keep verified dois and explicit nulls.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "10.1016/B978-0-08-050684-5.50008-2", // Supply the expected value from the fixture's contract.
            AdvancedGeneticAlgorithmReferences.GoldbergDeb1991.Doi); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "10.5555/645512.657265", // Supply the expected value from the fixture's contract.
            AdvancedGeneticAlgorithmReferences.Syswerda1989.Doi); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "10.1016/B978-0-08-050684-5.50009-4", // Supply the expected value from the fixture's contract.
            AdvancedGeneticAlgorithmReferences.Syswerda1991.Doi); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "10.5555/645511.657095", // Supply the expected value from the fixture's contract.
            AdvancedGeneticAlgorithmReferences.GoldbergLingle1985.Doi); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "10.5555/1625135.1625164", // Supply the expected value from the fixture's contract.
            AdvancedGeneticAlgorithmReferences.Davis1985.Doi); // Read the observed result to compare against the expectation.

        Assert.Null( // Verify that this path produces no value.
            AdvancedGeneticAlgorithmReferences.DebAgrawal1995.Doi); // Read the doi value for Null.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "10.1109/4235.996017", // Supply the expected value from the fixture's contract.
            AdvancedGeneticAlgorithmReferences.DebPratapAgarwalMeyarivan2002.Doi); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "10.1504/IJAISC.2014.059280", // Supply the expected value from the fixture's contract.
            AdvancedGeneticAlgorithmReferences.DebDeb2014.Doi); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    private static GeneticPopulationMember<int>[] Population( // Expose the result of population through the GeneticPopulationMember<int>[] contract.
        params double[] objectives) => // Use the objective coordinates supplied by the caller.
        objectives // Produce the result of Population from this expression.
            .Select( // Project each input entry to the form consumed by the next stage.
                (objective, index) => // Supply a callback that the enclosing operation invokes with its current input.
                    new GeneticPopulationMember<int>( // Construct the GeneticPopulationMember<int> value consumed at this point.
                        index, // Supply index as input 1 to GeneticPopulationMember<int>.
                        objective)) // Pass the objective value to GeneticPopulationMember<int>.
            .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

    private sealed class ArrayProblem<T> : // Keep the fixture inputs and operations supplied by ArrayProblem together.
        IOptimizationProblem<T[]> // Provide the IOptimizationProblem<T[]> contract through this implementation.
    { // Keep scenario setup and checks for ArrayProblem together.
        public OptimizationSense Sense => // Expose the sense through this member.
            OptimizationSense.Minimize; // Resolve the value returned as the sense.

        public double Evaluate(T[] solution) => 0.0; // Compute the objective or decision for the state supplied by the caller.
    } // End the fixture scope for ArrayProblem.

    private sealed class IntArrayProblem : // Keep the fixture inputs and operations supplied by IntArrayProblem together.
        IOptimizationProblem<int[]> // Provide the IOptimizationProblem<int[]> contract through this implementation.
    { // Keep scenario setup and checks for IntArrayProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.
        public double Evaluate(int[] solution) => solution.Sum(); // Compute the objective or decision for the state supplied by the caller.
    } // End the fixture scope for IntArrayProblem.

    private sealed class BoolArrayProblem : // Keep the fixture inputs and operations supplied by BoolArrayProblem together.
        IOptimizationProblem<bool[]> // Provide the IOptimizationProblem<bool[]> contract through this implementation.
    { // Keep scenario setup and checks for BoolArrayProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.
        public double Evaluate(bool[] solution) => solution.Count(value => value); // Compute the objective or decision for the state supplied by the caller.
    } // End the fixture scope for BoolArrayProblem.

    private sealed class DoubleArrayProblem : // Keep the fixture inputs and operations supplied by DoubleArrayProblem together.
        IOptimizationProblem<double[]> // Provide the IOptimizationProblem<double[]> contract through this implementation.
    { // Keep scenario setup and checks for DoubleArrayProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.
        public double Evaluate(double[] solution) => solution.Sum(); // Compute the objective or decision for the state supplied by the caller.
    } // End the fixture scope for DoubleArrayProblem.

    private sealed class ScriptedRandomSource : // Keep the fixture inputs and operations supplied by ScriptedRandomSource together.
        IRandomSource // Provide the IRandomSource contract through this implementation.
    { // Keep scenario setup and checks for ScriptedRandomSource together.
        private readonly int[] _ints; // Retain the fixture's ints for use across its operations.
        private readonly double[] _doubles; // Retain the fixture's doubles for use across its operations.
        private int _intIndex; // Retain the fixture's int index for use across its operations.
        private int _doubleIndex; // Retain the fixture's double index for use across its operations.

        public ScriptedRandomSource( // Initialize a ScriptedRandomSource with the state supplied by its caller.
            int[]? ints = null, // Receive the ints through the int[]? contract.
            double[]? doubles = null) // Receive the doubles through the double[]? contract.
        { // Establish the initial state of ScriptedRandomSource.
            _ints = ints ?? [0]; // Set the ints for later work on this path.
            _doubles = doubles ?? [0.0]; // Set the doubles for later work on this path.
        } // Complete ScriptedRandomSource construction after its initialization steps.

        public ulong Seed => 0UL; // Expose the seed through this member.

        public ulong NextUInt64() => // Expose the result of next uint64 through the ulong contract.
            (ulong)NextInt32(int.MaxValue); // Produce the result of NextUInt64 from this expression.

        public double NextDouble() // Supply controlled floating-point draws for the scenario.
        { // Prepare the local state needed to produce the result of NextDouble.
            double value = // Keep the value local to the operation that uses it below.
                _doubles[_doubleIndex % _doubles.Length]; // Provide the initial value for the value.

            _doubleIndex++; // Advance the double index before processing the next candidate.

            if (value < 0.0 || value >= 1.0) // Reject the invalid input or state before the remaining operation can use it.
                throw new InvalidOperationException("Scripted double must be in [0,1)."); // Stop this path and report the exception instead of returning a partial result.

            return value; // Pass the resulting value back to the caller.
        } // End NextDouble after resolving its result or failure path.

        public int NextInt32( // Implement the integer draw contract used by the controlled random fixture.
            int exclusiveMax) // Receive the exclusive max through the int contract.
        { // Prepare the local state needed to produce the result of NextInt32.
            if (exclusiveMax <= 0) // Reject the invalid input or state before the remaining operation can use it.
                throw new ArgumentOutOfRangeException(nameof(exclusiveMax)); // Stop this path and report the exception instead of returning a partial result.

            int raw = // Keep the raw local to the operation that uses it below.
                _ints[_intIndex % _ints.Length]; // Provide the initial value for the raw.

            _intIndex++; // Advance the int index before processing the next candidate.

            int value = raw % exclusiveMax; // Keep the value local to the operation that uses it below.
            if (value < 0) // Enter this case when the value reaches the lower side of the comparison boundary.
                value += exclusiveMax; // Accumulate this contribution in the value.

            return value; // Pass the resulting value back to the caller.
        } // End NextInt32 after resolving its result or failure path.

        public int NextInt32( // Implement the integer draw contract used by the controlled random fixture.
            int inclusiveMin, // Receive the inclusive min through the int contract.
            int exclusiveMax) // Receive the exclusive max through the int contract.
        { // Prepare the local state needed to produce the result of NextInt32.
            if (exclusiveMax <= inclusiveMin) // Reject the invalid input or state before the remaining operation can use it.
                throw new ArgumentOutOfRangeException(nameof(exclusiveMax)); // Stop this path and report the exception instead of returning a partial result.

            return inclusiveMin + // Return the computed value without retaining local intermediate state.
                NextInt32(exclusiveMax - inclusiveMin); // Draw an integer from the current random source.
        } // End NextInt32 after resolving its result or failure path.

        public void Fill(Span<byte> buffer) => // Perform fill using the supplied inputs.
            buffer.Clear(); // Discard the previous contents before this storage is reused.
    } // End the fixture scope for ScriptedRandomSource.
} // End the fixture scope for AdvancedGeneticAlgorithmTests.
