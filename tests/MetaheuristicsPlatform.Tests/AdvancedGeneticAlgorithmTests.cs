using MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class AdvancedGeneticAlgorithmTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for AdvancedGeneticAlgorithmTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ComponentIdsAreStableAndDistinct()
    { // Set up the input and exercise the contract under test.
        string[] ids =
        [ // Provide the following sequence in the order expected by its consumer.
            GeneticAlgorithmComponentIds.TournamentSelection,
            GeneticAlgorithmComponentIds.TruncationSelection,
            GeneticAlgorithmComponentIds.LinearRankingSelection,
            GeneticAlgorithmComponentIds.ExponentialRankingSelection,
            GeneticAlgorithmComponentIds.ExplicitFitnessProportionateSelection,
            GeneticAlgorithmComponentIds.OnePointCrossover,
            GeneticAlgorithmComponentIds.TwoPointCrossover,
            GeneticAlgorithmComponentIds.UniformCrossover,
            GeneticAlgorithmComponentIds.PartiallyMappedCrossover,
            GeneticAlgorithmComponentIds.OrderCrossover,
            GeneticAlgorithmComponentIds.BoundedSimulatedBinaryCrossover,
            GeneticAlgorithmComponentIds.BitFlipMutation,
            GeneticAlgorithmComponentIds.IntegerRandomResetMutation,
            GeneticAlgorithmComponentIds.SwapMutation,
            GeneticAlgorithmComponentIds.InversionMutation,
            GeneticAlgorithmComponentIds.BoundedGaussianMutation,
            GeneticAlgorithmComponentIds.BoundedPolynomialMutation,
            GeneticAlgorithmComponentIds.GenerationalElitistReplacement,
            GeneticAlgorithmComponentIds.SteadyStateReplacement
        ];

        Assert.Equal(ids.Length, ids.Distinct().Count()); // Compare the observed result with the fixture's expectation.
        Assert.All(ids, id => Assert.StartsWith("ga.", id));
        Assert.Equal("ga.crossover.pmx", GeneticAlgorithmComponentIds.PartiallyMappedCrossover); // Compare the observed result with the fixture's expectation.
        Assert.Equal("ga.crossover.ox1", GeneticAlgorithmComponentIds.OrderCrossover); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TruncationSelectionHonorsMinimization()
    { // Set up the input and exercise the contract under test.
        var selector =
            new TruncationGeneticParentSelectionMethod<int>(0.5); // Construct the value used for selector before invoking its consumers.

        int selected =
            selector.SelectParent( // Compute selected from the inputs supplied in the following call.
                Population(9.0, 1.0, 5.0, 2.0), // Use the value computed by Population as an input to SelectParent.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ScriptedRandomSource(ints: [1])); // Construct the value consumed as input 3 to SelectParent.

        Assert.Equal(3, selected); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TruncationSelectionHonorsMaximization()
    { // Set up the input and exercise the contract under test.
        var selector =
            new TruncationGeneticParentSelectionMethod<int>(0.5); // Construct the value used for selector before invoking its consumers.

        int selected =
            selector.SelectParent( // Compute selected from the inputs supplied in the following call.
                Population(9.0, 1.0, 5.0, 2.0), // Use the value computed by Population as an input to SelectParent.
                OptimizationSense.Maximize, // Treat higher objective values as preferable.
                new ScriptedRandomSource(ints: [0])); // Construct the value consumed as input 3 to SelectParent.

        Assert.Equal(0, selected); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LinearRankingPrefersBestAtLowThreshold()
    { // Set up the input and exercise the contract under test.
        var selector =
            new LinearRankingGeneticParentSelectionMethod<int>(2.0); // Construct the value used for selector before invoking its consumers.

        int selected =
            selector.SelectParent( // Compute selected from the inputs supplied in the following call.
                Population(10.0, 1.0, 5.0), // Use the value computed by Population as an input to SelectParent.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ScriptedRandomSource(doubles: [0.0])); // Construct the value consumed as input 3 to SelectParent.

        Assert.Equal(1, selected); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LinearRankingSupportsMaximization()
    { // Set up the input and exercise the contract under test.
        var selector =
            new LinearRankingGeneticParentSelectionMethod<int>(2.0); // Construct the value used for selector before invoking its consumers.

        int selected =
            selector.SelectParent( // Compute selected from the inputs supplied in the following call.
                Population(10.0, 1.0, 5.0), // Use the value computed by Population as an input to SelectParent.
                OptimizationSense.Maximize, // Treat higher objective values as preferable.
                new ScriptedRandomSource(doubles: [0.0])); // Construct the value consumed as input 3 to SelectParent.

        Assert.Equal(0, selected); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExponentialRankingUsesObjectiveRankNotRawMagnitude()
    { // Set up the input and exercise the contract under test.
        var selector =
            new ExponentialRankingGeneticParentSelectionMethod<int>(1.0); // Construct the value used for selector before invoking its consumers.

        int selected =
            selector.SelectParent( // Compute selected from the inputs supplied in the following call.
                Population(-1000000.0, -2.0, -1.0), // Use the value computed by Population as an input to SelectParent.
                OptimizationSense.Maximize, // Treat higher objective values as preferable.
                new ScriptedRandomSource(doubles: [0.0])); // Construct the value consumed as input 3 to SelectParent.

        Assert.Equal(2, selected); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExplicitFitnessProportionateUsesSuppliedWeights()
    { // Set up the input and exercise the contract under test.
        var selector =
            new ExplicitFitnessProportionateGeneticParentSelectionMethod<int>( // Construct the value used for selector before invoking its consumers.
                (member, sense) => member.Solution == 2 ? 10.0 : 0.0); // Provide the callback that supplies this argument's behavior when invoked.

        int selected =
            selector.SelectParent( // Compute selected from the inputs supplied in the following call.
                Population(100.0, -100.0, 0.0), // Use the value computed by Population as an input to SelectParent.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ScriptedRandomSource(doubles: [0.9])); // Construct the value consumed as input 3 to SelectParent.

        Assert.Equal(2, selected); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExplicitFitnessProportionateRejectsInvalidWeights()
    { // Set up the input and exercise the contract under test.
        var selector =
            new ExplicitFitnessProportionateGeneticParentSelectionMethod<int>( // Construct the value used for selector before invoking its consumers.
                (member, sense) => -1.0); // Provide the callback that supplies this argument's behavior when invoked.

        Assert.Throws<InvalidOperationException>(() => // Check how the operation rejects this invalid input or state.
            selector.SelectParent(
                Population(1.0, 2.0), // Use the value computed by Population as an input to SelectParent.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ScriptedRandomSource())); // Construct the value consumed as input 3 to SelectParent.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OnePointCrossoverExchangesSuffix()
    { // Set up the input and exercise the contract under test.
        var method = new OnePointGeneticCrossoverMethod<int>();

        GeneticOffspringPair<int[]> pair =
            method.Crossover( // Compute pair from the inputs supplied in the following call.
                [1, 2, 3, 4],
                [9, 8, 7, 6],
                new ArrayProblem<int>(), // Construct the value consumed as input 3 to Crossover.
                new ScriptedRandomSource(ints: [1])); // Construct the value consumed as input 4 to Crossover.

        Assert.Equal(new[] {1, 2, 7, 6}, pair.First); // Compare the observed result with the fixture's expectation.
        Assert.Equal(new[] {9, 8, 3, 4}, pair.Second); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TwoPointCrossoverExchangesSelectedSegment()
    { // Set up the input and exercise the contract under test.
        var method = new TwoPointGeneticCrossoverMethod<int>();

        GeneticOffspringPair<int[]> pair =
            method.Crossover( // Compute pair from the inputs supplied in the following call.
                [1, 2, 3, 4, 5],
                [9, 8, 7, 6, 0],
                new ArrayProblem<int>(), // Construct the value consumed as input 3 to Crossover.
                new ScriptedRandomSource(ints: [1, 2])); // Construct the value consumed as input 4 to Crossover.

        Assert.Equal(new[] {1, 8, 7, 6, 5}, pair.First); // Compare the observed result with the fixture's expectation.
        Assert.Equal(new[] {9, 2, 3, 4, 0}, pair.Second); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void UniformCrossoverWithUnitProbabilitySwapsEveryLocus()
    { // Set up the input and exercise the contract under test.
        var method =
            new UniformGeneticCrossoverMethod<int>(1.0); // Construct the value used for method before invoking its consumers.

        GeneticOffspringPair<int[]> pair =
            method.Crossover( // Compute pair from the inputs supplied in the following call.
                [1, 2, 3],
                [4, 5, 6],
                new ArrayProblem<int>(), // Construct the value consumed as input 3 to Crossover.
                new ScriptedRandomSource(doubles: [0.9, 0.9, 0.9])); // Construct the value consumed as input 4 to Crossover.

        Assert.Equal(new[] {4, 5, 6}, pair.First); // Compare the observed result with the fixture's expectation.
        Assert.Equal(new[] {1, 2, 3}, pair.Second); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void UniformCrossoverWithZeroProbabilityCopiesParents()
    { // Set up the input and exercise the contract under test.
        var method =
            new UniformGeneticCrossoverMethod<int>(0.0); // Construct the value used for method before invoking its consumers.

        GeneticOffspringPair<int[]> pair =
            method.Crossover( // Compute pair from the inputs supplied in the following call.
                [1, 2],
                [3, 4],
                new ArrayProblem<int>(), // Construct the value consumed as input 3 to Crossover.
                new ScriptedRandomSource(doubles: [0.0, 0.0])); // Construct the value consumed as input 4 to Crossover.

        Assert.Equal(new[] {1, 2}, pair.First); // Compare the observed result with the fixture's expectation.
        Assert.Equal(new[] {3, 4}, pair.Second); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SequenceCrossoverRejectsLengthMismatch()
    { // Set up the input and exercise the contract under test.
        var method = new OnePointGeneticCrossoverMethod<int>();

        Assert.Throws<ArgumentException>(() => // Check how the operation rejects this invalid input or state.
            method.Crossover(
                [1, 2],
                [1],
                new ArrayProblem<int>(), // Construct the value consumed as input 3 to Crossover.
                new ScriptedRandomSource())); // Construct the value consumed as input 4 to Crossover.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PmxPreservesPermutationAndCopiedSegment()
    { // Set up the input and exercise the contract under test.
        var method =
            new PartiallyMappedGeneticCrossoverMethod<int>(); // Construct the value used for method before invoking its consumers.

        int[] first = [1, 2, 3, 4, 5, 6];
        int[] second = [4, 1, 2, 6, 5, 3];

        GeneticOffspringPair<int[]> pair =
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
    public void PmxRejectsDuplicateAlleles()
    { // Set up the input and exercise the contract under test.
        var method =
            new PartiallyMappedGeneticCrossoverMethod<int>(); // Construct the value used for method before invoking its consumers.

        Assert.Throws<ArgumentException>(() => // Check how the operation rejects this invalid input or state.
            method.Crossover(
                [1, 1, 2],
                [1, 2, 3],
                new ArrayProblem<int>(), // Construct the value consumed as input 3 to Crossover.
                new ScriptedRandomSource())); // Construct the value consumed as input 4 to Crossover.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PmxRejectsDifferentAlleleSets()
    { // Set up the input and exercise the contract under test.
        var method =
            new PartiallyMappedGeneticCrossoverMethod<int>(); // Construct the value used for method before invoking its consumers.

        Assert.Throws<ArgumentException>(() => // Check how the operation rejects this invalid input or state.
            method.Crossover(
                [1, 2, 3],
                [1, 2, 4],
                new ArrayProblem<int>(), // Construct the value consumed as input 3 to Crossover.
                new ScriptedRandomSource())); // Construct the value consumed as input 4 to Crossover.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OrderCrossoverPreservesPermutationAndSegment()
    { // Set up the input and exercise the contract under test.
        var method =
            new OrderGeneticCrossoverMethod<int>(); // Construct the value used for method before invoking its consumers.

        int[] first = [1, 2, 3, 4, 5, 6];
        int[] second = [4, 1, 2, 6, 5, 3];

        GeneticOffspringPair<int[]> pair =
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
    public void BoundedSbxKeepsChildrenInsideBounds()
    { // Set up the input and exercise the contract under test.
        var method =
            new BoundedSimulatedBinaryGeneticCrossoverMethod( // Construct the value used for method before invoking its consumers.
                [-1.0, -1.0],
                [1.0, 1.0],
                distributionIndex: 10.0, // Set the distribution index input explicitly for BoundedSimulatedBinaryGeneticCrossoverMethod.
                perVariableCrossoverProbability: 1.0); // Set the per variable crossover probability input explicitly for BoundedSimulatedBinaryGeneticCrossoverMethod.

        GeneticOffspringPair<double[]> pair =
            method.Crossover( // Compute pair from the inputs supplied in the following call.
                [-0.9, -0.2],
                [0.9, 0.8],
                new DoubleArrayProblem(), // Construct the value consumed as input 3 to Crossover.
                new ScriptedRandomSource( // Construct the value consumed as input 4 to Crossover.
                    doubles: [0.0, 0.25, 0.75, 0.0, 0.5, 0.25])); // Set the doubles input explicitly for ScriptedRandomSource.

        Assert.All(pair.First, value => Assert.InRange(value, -1.0, 1.0));
        Assert.All(pair.Second, value => Assert.InRange(value, -1.0, 1.0));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BoundedSbxLeavesEqualParentsEqual()
    { // Set up the input and exercise the contract under test.
        var method =
            new BoundedSimulatedBinaryGeneticCrossoverMethod( // Construct the value used for method before invoking its consumers.
                [0.0],
                [1.0],
                perVariableCrossoverProbability: 1.0); // Set the per variable crossover probability input explicitly for BoundedSimulatedBinaryGeneticCrossoverMethod.

        GeneticOffspringPair<double[]> pair =
            method.Crossover( // Compute pair from the inputs supplied in the following call.
                [0.25],
                [0.25],
                new DoubleArrayProblem(), // Construct the value consumed as input 3 to Crossover.
                new ScriptedRandomSource(doubles: [0.0])); // Construct the value consumed as input 4 to Crossover.

        Assert.Equal(0.25, pair.First[0]); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.25, pair.Second[0]); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BoundedSbxRejectsParentOutsideBounds()
    { // Set up the input and exercise the contract under test.
        var method =
            new BoundedSimulatedBinaryGeneticCrossoverMethod( // Construct the value used for method before invoking its consumers.
                [0.0],
                [1.0]);

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            method.Crossover(
                [-0.1],
                [0.5],
                new DoubleArrayProblem(), // Construct the value consumed as input 3 to Crossover.
                new ScriptedRandomSource())); // Construct the value consumed as input 4 to Crossover.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BitFlipMutationUsesPerBitProbability()
    { // Set up the input and exercise the contract under test.
        var method =
            new BitFlipGeneticMutationMethod(0.5); // Construct the value used for method before invoking its consumers.

        bool[] solution = [false, false, true, true];

        method.Mutate(
            solution, // Pass the solution representation to Mutate.
            new BoolArrayProblem(), // Construct the value consumed as input 2 to Mutate.
            new ScriptedRandomSource( // Construct the value consumed as input 3 to Mutate.
                doubles: [0.1, 0.9, 0.2, 0.8])); // Set the doubles input explicitly for ScriptedRandomSource.

        Assert.Equal(new[] {true, false, false, true}, solution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void IntegerRandomResetStaysInsideBoundsAndChangesSelectedGene()
    { // Set up the input and exercise the contract under test.
        var method =
            new IntegerRandomResetGeneticMutationMethod( // Construct the value used for method before invoking its consumers.
                [0, 10],
                [3, 13],
                perGeneProbability: 1.0); // Set the per gene probability input explicitly for IntegerRandomResetGeneticMutationMethod.

        int[] solution = [1, 11];

        method.Mutate(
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
    public void IntegerRandomResetRejectsIntervalWiderThanRandomContract()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentException>(() => // Check how the operation rejects this invalid input or state.
            new IntegerRandomResetGeneticMutationMethod(
                [int.MinValue],
                [int.MaxValue],
                perGeneProbability: 1.0)); // Set the per gene probability input explicitly for IntegerRandomResetGeneticMutationMethod.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SwapMutationExchangesTwoDistinctPositions()
    { // Set up the input and exercise the contract under test.
        var method =
            new SwapGeneticMutationMethod<int>(); // Construct the value used for method before invoking its consumers.

        int[] solution = [1, 2, 3, 4];

        method.Mutate(
            solution, // Pass the solution representation to Mutate.
            new IntArrayProblem(), // Construct the value consumed as input 2 to Mutate.
            new ScriptedRandomSource(ints: [1, 1])); // Construct the value consumed as input 3 to Mutate.

        Assert.Equal(new[] {1, 3, 2, 4}, solution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InversionMutationReversesSelectedSegment()
    { // Set up the input and exercise the contract under test.
        var method =
            new InversionGeneticMutationMethod<int>(); // Construct the value used for method before invoking its consumers.

        int[] solution = [1, 2, 3, 4, 5];

        method.Mutate(
            solution, // Pass the solution representation to Mutate.
            new IntArrayProblem(), // Construct the value consumed as input 2 to Mutate.
            new ScriptedRandomSource(ints: [1, 2])); // Construct the value consumed as input 3 to Mutate.

        Assert.Equal(5, solution.Length); // Compare the observed result with the fixture's expectation.
        Assert.Equal(new[] {1, 4, 3, 2, 5}, solution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BoundedGaussianMutationProjectsToBounds()
    { // Set up the input and exercise the contract under test.
        var method =
            new BoundedGaussianGeneticMutationMethod( // Construct the value used for method before invoking its consumers.
                [0.0],
                [1.0],
                standardDeviation: 100.0, // Set the standard deviation input explicitly for BoundedGaussianGeneticMutationMethod.
                perGeneProbability: 1.0); // Set the per gene probability input explicitly for BoundedGaussianGeneticMutationMethod.

        double[] solution = [0.5];

        method.Mutate(
            solution, // Pass the solution representation to Mutate.
            new DoubleArrayProblem(), // Construct the value consumed as input 2 to Mutate.
            new ScriptedRandomSource( // Construct the value consumed as input 3 to Mutate.
                doubles: [0.0, 0.5, 0.0])); // Set the doubles input explicitly for ScriptedRandomSource.

        Assert.InRange(solution[0], 0.0, 1.0); // Verify that the observed value lies within the specified interval.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BoundedPolynomialMutationStaysInsideBounds()
    { // Set up the input and exercise the contract under test.
        var method =
            new BoundedPolynomialGeneticMutationMethod( // Construct the value used for method before invoking its consumers.
                [0.0, -2.0],
                [1.0, 2.0],
                distributionIndex: 20.0, // Set the distribution index input explicitly for BoundedPolynomialGeneticMutationMethod.
                perGeneProbability: 1.0); // Set the per gene probability input explicitly for BoundedPolynomialGeneticMutationMethod.

        double[] solution = [0.5, 0.0];

        method.Mutate(
            solution, // Pass the solution representation to Mutate.
            new DoubleArrayProblem(), // Construct the value consumed as input 2 to Mutate.
            new ScriptedRandomSource( // Construct the value consumed as input 3 to Mutate.
                doubles: [0.0, 0.1, 0.0, 0.9])); // Set the doubles input explicitly for ScriptedRandomSource.

        Assert.InRange(solution[0], 0.0, 1.0); // Verify that the observed value lies within the specified interval.
        Assert.InRange(solution[1], -2.0, 2.0); // Verify that the observed value lies within the specified interval.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BoundedPolynomialMutationWithZeroProbabilityIsNoOp()
    { // Set up the input and exercise the contract under test.
        var method =
            new BoundedPolynomialGeneticMutationMethod( // Construct the value used for method before invoking its consumers.
                [0.0],
                [1.0],
                perGeneProbability: 0.0); // Set the per gene probability input explicitly for BoundedPolynomialGeneticMutationMethod.

        double[] solution = [0.25];

        method.Mutate(
            solution, // Pass the solution representation to Mutate.
            new DoubleArrayProblem(), // Construct the value consumed as input 2 to Mutate.
            new ScriptedRandomSource(doubles: [0.0])); // Construct the value consumed as input 3 to Mutate.

        Assert.Equal(0.25, solution[0]); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RealMutationsRejectSolutionOutsideBounds()
    { // Set up the input and exercise the contract under test.
        var gaussian =
            new BoundedGaussianGeneticMutationMethod( // Construct the value used for gaussian before invoking its consumers.
                [0.0],
                [1.0],
                standardDeviation: 1.0, // Set the standard deviation input explicitly for BoundedGaussianGeneticMutationMethod.
                perGeneProbability: 1.0); // Set the per gene probability input explicitly for BoundedGaussianGeneticMutationMethod.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            gaussian.Mutate(
                [2.0],
                new DoubleArrayProblem(), // Construct the value consumed as input 2 to Mutate.
                new ScriptedRandomSource())); // Construct the value consumed as input 3 to Mutate.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AdvancedReferencesKeepVerifiedDoisAndExplicitNulls()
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

    private static GeneticPopulationMember<int>[] Population(
        params double[] objectives) => // Use the objective coordinates supplied by the caller.
        objectives
            .Select( // Project each input entry to the form consumed by the next stage.
                (objective, index) => // Supply a callback that the enclosing operation invokes with its current input.
                    new GeneticPopulationMember<int>(
                        index, // Supply index as input 1 to GeneticPopulationMember<int>.
                        objective)) // Pass the objective value to GeneticPopulationMember<int>.
            .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

    private sealed class ArrayProblem<T> :
        IOptimizationProblem<T[]>
    { // Keep scenario setup and checks for ArrayProblem together.
        public OptimizationSense Sense =>
            OptimizationSense.Minimize;

        public double Evaluate(T[] solution) => 0.0;
    } // End the fixture scope for ArrayProblem.

    private sealed class IntArrayProblem :
        IOptimizationProblem<int[]>
    { // Keep scenario setup and checks for IntArrayProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.
        public double Evaluate(int[] solution) => solution.Sum();
    } // End the fixture scope for IntArrayProblem.

    private sealed class BoolArrayProblem :
        IOptimizationProblem<bool[]>
    { // Keep scenario setup and checks for BoolArrayProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.
        public double Evaluate(bool[] solution) => solution.Count(value => value);
    } // End the fixture scope for BoolArrayProblem.

    private sealed class DoubleArrayProblem :
        IOptimizationProblem<double[]>
    { // Keep scenario setup and checks for DoubleArrayProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.
        public double Evaluate(double[] solution) => solution.Sum();
    } // End the fixture scope for DoubleArrayProblem.

    private sealed class ScriptedRandomSource :
        IRandomSource
    { // Keep scenario setup and checks for ScriptedRandomSource together.
        private readonly int[] _ints;
        private readonly double[] _doubles;
        private int _intIndex;
        private int _doubleIndex;

        public ScriptedRandomSource(
            int[]? ints = null, // Receive the ints through the int[]? contract.
            double[]? doubles = null) // Receive the doubles through the double[]? contract.
        { // Establish the initial state of ScriptedRandomSource.
            _ints = ints ?? [0]; // Set the ints for later work on this path.
            _doubles = doubles ?? [0.0]; // Set the doubles for later work on this path.
        } // Complete ScriptedRandomSource construction after its initialization steps.

        public ulong Seed => 0UL;

        public ulong NextUInt64() =>
            (ulong)NextInt32(int.MaxValue);

        public double NextDouble()
        { // Prepare the local state needed to produce the result of NextDouble.
            double value =
                _doubles[_doubleIndex % _doubles.Length];

            _doubleIndex++; // Advance the double index before processing the next candidate.

            if (value < 0.0 || value >= 1.0) // Reject the invalid input or state before the remaining operation can use it.
                throw new InvalidOperationException("Scripted double must be in [0,1)."); // Stop this path and report the exception instead of returning a partial result.

            return value; // Pass the resulting value back to the caller.
        } // End NextDouble after resolving its result or failure path.

        public int NextInt32(
            int exclusiveMax) // Receive the exclusive max through the int contract.
        { // Prepare the local state needed to produce the result of NextInt32.
            if (exclusiveMax <= 0) // Reject the invalid input or state before the remaining operation can use it.
                throw new ArgumentOutOfRangeException(nameof(exclusiveMax)); // Stop this path and report the exception instead of returning a partial result.

            int raw =
                _ints[_intIndex % _ints.Length];

            _intIndex++; // Advance the int index before processing the next candidate.

            int value = raw % exclusiveMax;
            if (value < 0) // Enter this case when the value reaches the lower side of the comparison boundary.
                value += exclusiveMax; // Accumulate this contribution in the value.

            return value; // Pass the resulting value back to the caller.
        } // End NextInt32 after resolving its result or failure path.

        public int NextInt32(
            int inclusiveMin, // Receive the inclusive min through the int contract.
            int exclusiveMax) // Receive the exclusive max through the int contract.
        { // Prepare the local state needed to produce the result of NextInt32.
            if (exclusiveMax <= inclusiveMin) // Reject the invalid input or state before the remaining operation can use it.
                throw new ArgumentOutOfRangeException(nameof(exclusiveMax)); // Stop this path and report the exception instead of returning a partial result.

            return inclusiveMin + // Return the computed value without retaining local intermediate state.
                NextInt32(exclusiveMax - inclusiveMin); // Draw an integer from the current random source.
        } // End NextInt32 after resolving its result or failure path.

        public void Fill(Span<byte> buffer) =>
            buffer.Clear(); // Discard the previous contents before this storage is reused.
    } // End the fixture scope for ScriptedRandomSource.
} // End the fixture scope for AdvancedGeneticAlgorithmTests.
