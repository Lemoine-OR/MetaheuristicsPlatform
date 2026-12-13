using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Graphs; // Bring the MetaheuristicsPlatform.Graphs contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoInfluencePolicyTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for PsoInfluencePolicyTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void CanonicalInfluence_IsReproducibleForFixedSeed() // Verify the scenario for canonical influence is reproducible for fixed seed.
    { // Set up the input and exercise the contract under test.
        PsoSocialContext context = CreateFullyConnectedContext(); // Compute the context carrying run state and services once for the operations that follow.
        var policy = // Keep the policy local to the operation that uses it below.
            new CanonicalBestInfluencePolicy( // Construct the value used for policy before invoking its consumers.
                2.05, // Supply this fixed value at argument 1 of CanonicalBestInfluencePolicy.
                2.05); // Supply this fixed value at argument 2 of CanonicalBestInfluencePolicy.

        double[] first = new double[2]; // Keep the first local to the operation that uses it below.
        double[] second = new double[2]; // Keep the second local to the operation that uses it below.

        policy.ComputeAttraction( // Perform the compute attraction operation before continuing with this path.
            0, // Use this fixed numeric input at argument 1 of ComputeAttraction.
            context, // Pass the context carrying run state and services to ComputeAttraction.
            new Xoshiro256StarStarRandomSource(123UL), // Construct the value consumed as input 3 to ComputeAttraction.
            first); // Supply first as input 4 to ComputeAttraction.

        policy.ComputeAttraction( // Perform the compute attraction operation before continuing with this path.
            0, // Use this fixed numeric input at argument 1 of ComputeAttraction.
            context, // Pass the context carrying run state and services to ComputeAttraction.
            new Xoshiro256StarStarRandomSource(123UL), // Construct the value consumed as input 3 to ComputeAttraction.
            second); // Supply second as input 4 to ComputeAttraction.

        Assert.Equal(first, second); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Fips_UsesAllTopologyDefinedInformers() // Verify the scenario for fips uses all topology defined informers.
    { // Set up the input and exercise the contract under test.
        double[][] positions = // Keep the positions local to the operation that uses it below.
        { // Initialize array storage in representation order.
            new[] { 0.0 }, // Set entry 0 in the ordered data supplied by this initializer.
            new[] { 0.0 }, // Set entry 1 in the ordered data supplied by this initializer.
            new[] { 0.0 } // Set entry 2 in the ordered data supplied by this initializer.
        }; // Complete the ordered fixture data before the next operation.

        double[][] personalBest = // Keep the personal best local to the operation that uses it below.
        { // Initialize array storage in representation order.
            new[] { 1.0 }, // Set entry 0 in the ordered data supplied by this initializer.
            new[] { 2.0 }, // Set entry 1 in the ordered data supplied by this initializer.
            new[] { 3.0 } // Set entry 2 in the ordered data supplied by this initializer.
        }; // Complete the ordered fixture data before the next operation.

        double[] fitness = { 3.0, 2.0, 1.0 }; // Keep the fitness local to the operation that uses it below.

        var topology = // Keep the topology local to the operation that uses it below.
            new FullyConnectedTopology( // Construct the value used for topology before invoking its consumers.
                includeSelf: true); // Set the include self input explicitly for FullyConnectedTopology.

        NeighborhoodGraph graph = // Keep the graph local to the operation that uses it below.
            topology.CreateGraph( // Compute graph from the inputs supplied in the following call.
                new PsoTopologyContext( // Construct the value consumed as input 1 to CreateGraph.
                    3, // Supply this fixed value at argument 1 of PsoTopologyContext.
                    0, // Supply this fixed value at argument 2 of PsoTopologyContext.
                    OptimizationSense.Minimize), // Read the minimize value for PsoTopologyContext.
                new Xoshiro256StarStarRandomSource(1UL)); // Construct the value consumed as input 2 to CreateGraph.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new PsoSocialContext( // Construct the value used for the context carrying run state and services before invoking its consumers.
                positions, // Pass the particle coordinates to PsoSocialContext.
                personalBest, // Pass the particle's historical best state to PsoSocialContext.
                fitness, // Pass the fitness data to PsoSocialContext.
                graph, // Supply graph as input 4 to PsoSocialContext.
                OptimizationSense.Minimize); // Read the minimize value for PsoSocialContext.

        var fips = // Keep the fips local to the operation that uses it below.
            new FullyInformedInfluencePolicy( // Construct the value used for fips before invoking its consumers.
                totalAccelerationCoefficient: 4.1); // Set the total acceleration coefficient input explicitly for FullyInformedInfluencePolicy.

        double[] attraction = new double[1]; // Keep the attraction local to the operation that uses it below.

        fips.ComputeAttraction( // Perform the compute attraction operation before continuing with this path.
            0, // Use this fixed numeric input at argument 1 of ComputeAttraction.
            context, // Pass the context carrying run state and services to ComputeAttraction.
            new ConstantHalfRandomSource(), // Construct the value consumed as input 3 to ComputeAttraction.
            attraction); // Supply attraction as input 4 to ComputeAttraction.

        // 4.1 / 3 * 0.5 * (1 + 2 + 3) = 4.1
        Assert.Equal(4.1, attraction[0], 12); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Fips_RespectsTopologyRatherThanGlobalPopulation() // Verify the scenario for fips respects topology rather than global population.
    { // Set up the input and exercise the contract under test.
        double[][] positions = // Keep the positions local to the operation that uses it below.
        { // Initialize array storage in representation order.
            new[] { 0.0 }, // Set entry 0 in the ordered data supplied by this initializer.
            new[] { 0.0 }, // Set entry 1 in the ordered data supplied by this initializer.
            new[] { 0.0 }, // Set entry 2 in the ordered data supplied by this initializer.
            new[] { 0.0 }, // Set entry 3 in the ordered data supplied by this initializer.
            new[] { 0.0 } // Set entry 4 in the ordered data supplied by this initializer.
        }; // Complete the ordered fixture data before the next operation.

        double[][] personalBest = // Keep the personal best local to the operation that uses it below.
        { // Initialize array storage in representation order.
            new[] { 1.0 }, // Set entry 0 in the ordered data supplied by this initializer.
            new[] { 2.0 }, // Set entry 1 in the ordered data supplied by this initializer.
            new[] { 1000.0 }, // Set entry 2 in the ordered data supplied by this initializer.
            new[] { 1000.0 }, // Set entry 3 in the ordered data supplied by this initializer.
            new[] { 5.0 } // Set entry 4 in the ordered data supplied by this initializer.
        }; // Complete the ordered fixture data before the next operation.

        double[] fitness = { 1, 2, 3, 4, 5 }; // Keep the fitness local to the operation that uses it below.

        var ring = // Keep the ring local to the operation that uses it below.
            new RingTopology( // Construct the value used for ring before invoking its consumers.
                radius: 1, // Set the radius input explicitly for RingTopology.
                includeSelf: true); // Set the include self input explicitly for RingTopology.

        NeighborhoodGraph graph = // Keep the graph local to the operation that uses it below.
            ring.CreateGraph( // Compute graph from the inputs supplied in the following call.
                new PsoTopologyContext( // Construct the value consumed as input 1 to CreateGraph.
                    5, // Supply this fixed value at argument 1 of PsoTopologyContext.
                    0, // Supply this fixed value at argument 2 of PsoTopologyContext.
                    OptimizationSense.Minimize), // Read the minimize value for PsoTopologyContext.
                new Xoshiro256StarStarRandomSource(1UL)); // Construct the value consumed as input 2 to CreateGraph.

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new PsoSocialContext( // Construct the value used for the context carrying run state and services before invoking its consumers.
                positions, // Pass the particle coordinates to PsoSocialContext.
                personalBest, // Pass the particle's historical best state to PsoSocialContext.
                fitness, // Pass the fitness data to PsoSocialContext.
                graph, // Supply graph as input 4 to PsoSocialContext.
                OptimizationSense.Minimize); // Read the minimize value for PsoSocialContext.

        var fips = // Keep the fips local to the operation that uses it below.
            new FullyInformedInfluencePolicy(3.0); // Construct the value used for fips before invoking its consumers.

        double[] attraction = new double[1]; // Keep the attraction local to the operation that uses it below.

        fips.ComputeAttraction( // Perform the compute attraction operation before continuing with this path.
            0, // Use this fixed numeric input at argument 1 of ComputeAttraction.
            context, // Pass the context carrying run state and services to ComputeAttraction.
            new ConstantHalfRandomSource(), // Construct the value consumed as input 3 to ComputeAttraction.
            attraction); // Supply attraction as input 4 to ComputeAttraction.

        // Particle 0 informers are 0,1,4 only.
        // coefficient = 3/3 = 1; random=.5; deltas 1,2,5 => 4.
        Assert.Equal(4.0, attraction[0], 12); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void WeightedFullyInformed_EqualWeightsMatchesFips() // Verify the scenario for weighted fully informed equal weights matches fips.
    { // Set up the input and exercise the contract under test.
        PsoSocialContext context = // Compute the context carrying run state and services once for the operations that follow.
            CreateFullyConnectedContext(); // Compute the context carrying run state and services using the operation and inputs below.

        var fips = // Keep the fips local to the operation that uses it below.
            new FullyInformedInfluencePolicy(4.1); // Construct the value used for fips before invoking its consumers.

        var weighted = // Keep the weighted local to the operation that uses it below.
            new WeightedFullyInformedInfluencePolicy( // Construct the value used for weighted before invoking its consumers.
                4.1, // Supply this fixed value at argument 1 of WeightedFullyInformedInfluencePolicy.
                EqualInformerWeightProvider.Instance); // Read the instance value for WeightedFullyInformedInfluencePolicy.

        double[] first = new double[2]; // Keep the first local to the operation that uses it below.
        double[] second = new double[2]; // Keep the second local to the operation that uses it below.

        fips.ComputeAttraction( // Perform the compute attraction operation before continuing with this path.
            1, // Use this fixed numeric input at argument 1 of ComputeAttraction.
            context, // Pass the context carrying run state and services to ComputeAttraction.
            new Xoshiro256StarStarRandomSource(99UL), // Construct the value consumed as input 3 to ComputeAttraction.
            first); // Supply first as input 4 to ComputeAttraction.

        weighted.ComputeAttraction( // Perform the compute attraction operation before continuing with this path.
            1, // Use this fixed numeric input at argument 1 of ComputeAttraction.
            context, // Pass the context carrying run state and services to ComputeAttraction.
            new Xoshiro256StarStarRandomSource(99UL), // Construct the value consumed as input 3 to ComputeAttraction.
            second); // Supply second as input 4 to ComputeAttraction.

        Assert.Equal(first, second); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    private static PsoSocialContext CreateFullyConnectedContext() // Construct the fully connected context consumed by the caller.
    { // Assemble the fixture supplied by CreateFullyConnectedContext.
        double[][] positions = // Keep the positions local to the operation that uses it below.
        { // Initialize array storage in representation order.
            new[] { 0.0, 0.0 }, // Set entry 0 in the ordered data supplied by this initializer.
            new[] { 1.0, 1.0 }, // Set entry 1 in the ordered data supplied by this initializer.
            new[] { 2.0, 2.0 } // Set entry 2 in the ordered data supplied by this initializer.
        }; // Complete the ordered fixture data before the next operation.

        double[][] personalBest = // Keep the personal best local to the operation that uses it below.
        { // Initialize array storage in representation order.
            new[] { 0.5, -0.5 }, // Set entry 0 in the ordered data supplied by this initializer.
            new[] { 0.0, 0.0 }, // Set entry 1 in the ordered data supplied by this initializer.
            new[] { -1.0, 1.0 } // Set entry 2 in the ordered data supplied by this initializer.
        }; // Complete the ordered fixture data before the next operation.

        double[] fitness = // Keep the fitness local to the operation that uses it below.
        { // Initialize array storage in representation order.
            2.0, // Set the fixture entry at index 0 in the fitness data.
            1.0, // Set the fixture entry at index 1 in the fitness data.
            3.0 // Set the fixture entry at index 2 in the fitness data.
        }; // Complete the ordered fixture data before the next operation.

        var topology = // Keep the topology local to the operation that uses it below.
            new FullyConnectedTopology( // Construct the value used for topology before invoking its consumers.
                includeSelf: true); // Set the include self input explicitly for FullyConnectedTopology.

        NeighborhoodGraph graph = // Keep the graph local to the operation that uses it below.
            topology.CreateGraph( // Compute graph from the inputs supplied in the following call.
                new PsoTopologyContext( // Construct the value consumed as input 1 to CreateGraph.
                    3, // Supply this fixed value at argument 1 of PsoTopologyContext.
                    0, // Supply this fixed value at argument 2 of PsoTopologyContext.
                    OptimizationSense.Minimize), // Read the minimize value for PsoTopologyContext.
                new Xoshiro256StarStarRandomSource(1UL)); // Construct the value consumed as input 2 to CreateGraph.

        return new PsoSocialContext( // Package this path's result using PsoSocialContext.
            positions, // Pass the particle coordinates to PsoSocialContext.
            personalBest, // Pass the particle's historical best state to PsoSocialContext.
            fitness, // Pass the fitness data to PsoSocialContext.
            graph, // Supply graph as input 4 to PsoSocialContext.
            OptimizationSense.Minimize); // Read the minimize value for PsoSocialContext.
    } // Keep fixture construction outside the assertions so the test can focus on the outcome.

    private sealed class ConstantHalfRandomSource : IRandomSource // Provide the IRandomSource contract through ConstantHalfRandomSource.
    { // Keep scenario setup and checks for ConstantHalfRandomSource together.
        public ulong Seed => 0UL; // Expose the seed through this member.

        public ulong NextUInt64() => // Expose the result of next uint64 through the ulong contract.
            0x8000000000000000UL; // Produce the result of NextUInt64 from this expression.

        public double NextDouble() => 0.5; // Expose the result of next double through the double contract.

        public int NextInt32(int exclusiveMax) => // Expose the result of next int32 through the int contract.
            exclusiveMax <= 0 // Produce the result of NextInt32 from this expression.
                ? throw new ArgumentOutOfRangeException(nameof(exclusiveMax)) // Use this value when the preceding condition holds.
                : exclusiveMax / 2; // Use this alternative when the preceding condition fails.

        public int NextInt32( // Implement the integer draw contract used by the controlled random fixture.
            int inclusiveMin, // Receive the inclusive min through the int contract.
            int exclusiveMax) // Receive the exclusive max through the int contract.
        { // Prepare the local state needed to produce the result of NextInt32.
            if (inclusiveMin >= exclusiveMax) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentOutOfRangeException(nameof(exclusiveMax)); // Stop this path and report the exception instead of returning a partial result.
            } // Continue into the operation only when the guard permits it.

            return inclusiveMin + // Return the computed value without retaining local intermediate state.
                ((exclusiveMax - inclusiveMin) / 2); // Include this value in the accumulated sum.
        } // End NextInt32 after resolving its result or failure path.

        public void Fill(Span<byte> buffer) => // Perform fill using the supplied inputs.
            buffer.Fill(128); // Initialize the selected region with a uniform value.
    } // End the fixture scope for ConstantHalfRandomSource.
} // End the fixture scope for PsoInfluencePolicyTests.