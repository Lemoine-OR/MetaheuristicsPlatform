namespace MetaheuristicsPlatform.Algorithms.CMAES; // Keep the following types in the MetaheuristicsPlatform.Algorithms.CMAES namespace.

/// <summary>
/// Small dependency-free Jacobi eigensolver for real symmetric matrices.
/// Eigenvectors are stored column-major inside a row-major square array:
/// element (row,column) is vectors[(row*n)+column].
/// </summary>
internal static class CmaEsSymmetricEigenSolver // Keep the state and operations for CmaEsSymmetricEigenSolver together.
{ // Keep the implementation and owned state for CmaEsSymmetricEigenSolver within this type.
    public static double Decompose( // Expose the result of decompose through the double contract.
        ReadOnlySpan<double> matrix, // Receive the matrix through the ReadOnlySpan<double> contract.
        int dimension, // Use the coordinate count of the representation processed by this operation.
        double minimumEigenvalue, // Receive the minimum eigenvalue through the double contract.
        Span<double> eigenvectors, // Receive the eigenvectors through the Span<double> contract.
        Span<double> axisScales) // Receive the axis scales through the Span<double> contract.
    { // Prepare the local state needed to produce the result of Decompose.
        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(dimension)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (matrix.Length != dimension * dimension || // Reject the invalid input or state before the remaining operation can use it.
            eigenvectors.Length != dimension * dimension || // Allow this condition as an alternative to the preceding predicate.
            axisScales.Length != dimension) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "CMA-ES eigensolver buffer dimensions are inconsistent."); // Supply this fixed value at argument 1 of ArgumentException.
        } // Continue into the operation only when the guard permits it.

        const int maximumStackDimension = 32; // Keep the maximum stack dimension local to the operation that uses it below.
        bool useStack = dimension <= maximumStackDimension; // Keep the use stack local to the operation that uses it below.
        Span<double> a = useStack // Keep the a local to the operation that uses it below.
            ? stackalloc double[matrix.Length] // Use this value when the preceding condition holds.
            : matrix.ToArray(); // Use this alternative when the preceding condition fails.
        if (useStack) // Use the use stack flag to select this path.
            matrix.CopyTo(a); // Transfer the values in source order into the selected destination.

        eigenvectors.Clear(); // Discard the previous contents before this storage is reused.

        for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
        { // Process the current item selected by the i index.
            eigenvectors[(i * dimension) + i] = 1.0; // Store this step's value in the selected entry of eigenvectors.
        } // Finish the current indexed update before advancing i.

        int maximumSweeps = // Keep the maximum sweeps local to the operation that uses it below.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                32, // Use this as the first value in the max comparison.
                8 * dimension * dimension); // Compare against this second value before choosing the max.

        for (int sweep = 0; // Process the indexed range using sweep to select the current entry.
             sweep < maximumSweeps; // Keep this pass within the range ending at maximumSweeps.
             sweep++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the sweep index.
            double offDiagonalMax = 0.0; // Keep the off diagonal max local to the operation that uses it below.

            for (int p = 0; p < dimension - 1; p++) // Process the indexed range using p to select the current entry.
            { // Process the current item selected by the p index.
                int pOffset = p * dimension; // Keep the p offset local to the operation that uses it below.
                int pp = pOffset + p; // Keep the pp local to the operation that uses it below.

                for (int q = p + 1; q < dimension; q++) // Index this pass using the number of decision coordinates as its boundary.
                { // Process the current item selected by the q index.
                    int qOffset = q * dimension; // Keep the q offset local to the operation that uses it below.
                    int qq = qOffset + q; // Keep the qq local to the operation that uses it below.
                    int pq = pOffset + q; // Keep the pq local to the operation that uses it below.
                    double apq = a[pq]; // Keep the apq local to the operation that uses it below.

                    offDiagonalMax = // Replace the off diagonal max with the value returned by Max.
                        Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                            offDiagonalMax, // Use this as the first value in the max comparison.
                            Math.Abs(apq)); // Compare against this second value before choosing the max.

                    double app = a[pp]; // Keep the app local to the operation that uses it below.
                    double aqq = a[qq]; // Keep the aqq local to the operation that uses it below.

                    double scale = // Keep the scale local to the operation that uses it below.
                        Math.Sqrt( // Take the square root of the expression assembled below.
                            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                                minimumEigenvalue, // Use this as the first value in the max comparison.
                                Math.Abs(app * aqq))); // Compare against this second value before choosing the max.

                    if (Math.Abs(apq) <= // Enter this case when the value reaches the lower side of the comparison boundary.
                        1e-14 * Math.Max(1.0, scale)) // Supply the other side of the range comparison.
                    { // Exclude the current entry from the rest of this iteration.
                        continue; // Leave this entry out of the remaining work for the current pass.
                    } // Process only entries that survive this filter.

                    double tau = // Keep the tau local to the operation that uses it below.
                        (aqq - app) / // Use this value as the numerator.
                        (2.0 * apq); // Use this denominator to scale the numerator.

                    double t = // Keep the t local to the operation that uses it below.
                        tau >= 0.0 // Provide the initial value for the t.
                            ? 1.0 / // Use this value when the preceding condition holds.
                              (tau + // Use this denominator to scale the numerator.
                               Math.Sqrt(1.0 + (tau * tau))) // Take the square root after computing the supplied expression.
                            : -1.0 / // Use this alternative when the preceding condition fails.
                              (-tau + // Use this denominator to scale the numerator.
                               Math.Sqrt(1.0 + (tau * tau))); // Take the square root after computing the supplied expression.

                    double c = // Keep the c local to the operation that uses it below.
                        1.0 / // Use this value as the numerator.
                        Math.Sqrt(1.0 + (t * t)); // Take the square root after computing the supplied expression.

                    double s = // Keep the s local to the operation that uses it below.
                        t * c; // Provide the initial value for the s.

                    double newApp = // Keep the new app local to the operation that uses it below.
                        app - (t * apq); // Provide the initial value for the new app.

                    double newAqq = // Keep the new aqq local to the operation that uses it below.
                        aqq + (t * apq); // Provide the initial value for the new aqq.

                    a[pp] = newApp; // Store this step's value in the selected entry of a.
                    a[qq] = newAqq; // Store this step's value in the selected entry of a.

                    a[pq] = 0.0; // Store this step's value in the selected entry of a.
                    a[qOffset + p] = 0.0; // Store this step's value in the selected entry of a.

                    for (int r = 0, rowOffset = 0; // Index this pass using the number of decision coordinates as its boundary.
                         r < dimension; // Keep this pass within the range ending at dimension.
                         r++, rowOffset += dimension) // Advance the traversal index only after processing the current entry.
                    { // Enter the local work for Decompose.
                        if (r == p || r == q) // Take this branch when any of the stated alternatives holds.
                        { // Exclude the current entry from the rest of this iteration.
                            continue; // Leave this entry out of the remaining work for the current pass.
                        } // Process only entries that survive this filter.

                        int rp = rowOffset + p; // Keep the rp local to the operation that uses it below.
                        int rq = rowOffset + q; // Keep the rq local to the operation that uses it below.
                        double arp = a[rp]; // Keep the arp local to the operation that uses it below.
                        double arq = a[rq]; // Keep the arq local to the operation that uses it below.

                        double rotatedP = // Keep the rotated p local to the operation that uses it below.
                            (c * arp) - (s * arq); // Provide the initial value for the rotated p.

                        double rotatedQ = // Keep the rotated q local to the operation that uses it below.
                            (s * arp) + (c * arq); // Provide the initial value for the rotated q.

                        a[rp] = rotatedP; // Store this step's value in the selected entry of a.
                        a[pOffset + r] = rotatedP; // Store this step's value in the selected entry of a.
                        a[rq] = rotatedQ; // Store this step's value in the selected entry of a.
                        a[qOffset + r] = rotatedQ; // Store this step's value in the selected entry of a.
                    } // Finish the local work before continuing Decompose.

                    for (int r = 0, rowOffset = 0; // Index this pass using the number of decision coordinates as its boundary.
                         r < dimension; // Keep this pass within the range ending at dimension.
                         r++, rowOffset += dimension) // Advance the traversal index only after processing the current entry.
                    { // Enter the local work for Decompose.
                        int rp = rowOffset + p; // Keep the rp local to the operation that uses it below.
                        int rq = rowOffset + q; // Keep the rq local to the operation that uses it below.
                        double vrp = eigenvectors[rp]; // Keep the vrp local to the operation that uses it below.
                        double vrq = eigenvectors[rq]; // Keep the vrq local to the operation that uses it below.

                        eigenvectors[rp] = (c * vrp) - (s * vrq); // Store this step's value in the selected entry of eigenvectors.
                        eigenvectors[rq] = (s * vrp) + (c * vrq); // Store this step's value in the selected entry of eigenvectors.
                    } // Finish the local work before continuing Decompose.
                } // Finish the current indexed update before advancing q.
            } // Finish the current indexed update before advancing p.

            if (offDiagonalMax <= 1e-14) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that depends on this condition within the guarded path.
                break; // End the current traversal once this branch establishes its outcome.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the current indexed update before advancing sweep.

        double minEigenvalue = // Keep the min eigenvalue local to the operation that uses it below.
            double.PositiveInfinity; // Read the current positive infinity into the local min eigenvalue.

        double maxEigenvalue = // Keep the max eigenvalue local to the operation that uses it below.
            0.0; // Provide the initial value for the max eigenvalue.

        for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
        { // Process the current item selected by the i index.
            double eigenvalue = // Keep the eigenvalue local to the operation that uses it below.
                a[(i * dimension) + i]; // Provide the initial value for the eigenvalue.

            if (!double.IsFinite(eigenvalue)) // Reject the invalid input or state before the remaining operation can use it.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "CMA-ES covariance eigendecomposition produced a non-finite eigenvalue."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.

            eigenvalue = // Replace the eigenvalue with the value returned by Max.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    minimumEigenvalue, // Use this as the first value in the max comparison.
                    eigenvalue); // Compare against this second value before choosing the max.

            minEigenvalue = // Replace the min eigenvalue with the value returned by Min.
                Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                    minEigenvalue, // Use this as the first value in the min comparison.
                    eigenvalue); // Compare against this second value before choosing the min.

            maxEigenvalue = // Replace the max eigenvalue with the value returned by Max.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    maxEigenvalue, // Use this as the first value in the max comparison.
                    eigenvalue); // Compare against this second value before choosing the max.

            axisScales[i] = // Store this step's value in the selected entry of axisScales.
                Math.Sqrt(eigenvalue); // Take the square root after computing the supplied expression.
        } // Finish the current indexed update before advancing i.

        return // Return the computed value without retaining local intermediate state.
            maxEigenvalue / // Use the max eigenvalue as the numerator.
            minEigenvalue; // Use this denominator to scale the numerator.
    } // End Decompose after resolving its result or failure path.

    public static void ReconstructPositiveDefinite( // Perform reconstruct positive definite using the supplied inputs.
        ReadOnlySpan<double> eigenvectors, // Receive the eigenvectors through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> axisScales, // Receive the axis scales through the ReadOnlySpan<double> contract.
        Span<double> matrix) // Receive the matrix through the Span<double> contract.
    { // Limit intermediate state for ReconstructPositiveDefinite to the current operation.
        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            axisScales.Length; // Read the current length into the local dimension.

        if (eigenvectors.Length != dimension * dimension || // Reject the invalid input or state before the remaining operation can use it.
            matrix.Length != dimension * dimension) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "CMA-ES reconstruction buffer dimensions are inconsistent."); // Supply this fixed value at argument 1 of ArgumentException.
        } // Continue into the operation only when the guard permits it.

        matrix.Clear(); // Discard the previous contents before this storage is reused.

        for (int column = 0; // Index this pass using the number of decision coordinates as its boundary.
             column < dimension; // Keep this pass within the range ending at dimension.
             column++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the column index.
            double eigenvalue = // Keep the eigenvalue local to the operation that uses it below.
                axisScales[column] * // Use this value as a factor in the product.
                axisScales[column]; // Use this value as a factor in the product.

            for (int row = 0; // Index this pass using the number of decision coordinates as its boundary.
                 row < dimension; // Keep this pass within the range ending at dimension.
                 row++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the row index.
                double vr = // Keep the vr local to the operation that uses it below.
                    eigenvectors[ // Provide the initial value for the vr.
                        (row * dimension) + // Include this value in the accumulated sum.
                        column]; // Include the column in the accumulated sum.

                for (int other = 0; // Process the indexed range using other to select the current entry.
                     other <= row; // Keep this pass within the range ending at row.
                     other++) // Advance the traversal index only after processing the current entry.
                { // Process the current item selected by the other index.
                    double value = // Keep the value local to the operation that uses it below.
                        matrix[ // Include this value in the accumulated sum.
                            (row * dimension) + // Include this value in the accumulated sum.
                            other] + // Include the other in the accumulated sum.
                        (eigenvalue * // Include this value in the accumulated sum.
                         vr * // Use this value as a factor in the product.
                         eigenvectors[ // Use this value as a factor in the product.
                             (other * dimension) + // Include this value in the accumulated sum.
                             column]); // Include the column in the accumulated sum.

                    matrix[ // Store this step's value in the selected entry of matrix.
                        (row * dimension) + // Include this value in the accumulated sum.
                        other] = // Include the other in the accumulated sum.
                        value; // Store the updated value for later work in this operation.

                    matrix[ // Store this step's value in the selected entry of matrix.
                        (other * dimension) + // Include this value in the accumulated sum.
                        row] = // Include the row in the accumulated sum.
                        value; // Store the updated value for later work in this operation.
                } // Finish the current indexed update before advancing other.
            } // Finish the current indexed update before advancing row.
        } // Finish the current indexed update before advancing column.
    } // Return control to the caller after ReconstructPositiveDefinite completes.

    public static void Transform( // Perform transform using the supplied inputs.
        ReadOnlySpan<double> eigenvectors, // Receive the eigenvectors through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> axisScales, // Receive the axis scales through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> standardNormal, // Receive the standard normal through the ReadOnlySpan<double> contract.
        Span<double> destination) // Receive the destination through the Span<double> contract.
    { // Limit intermediate state for Transform to the current operation.
        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            axisScales.Length; // Read the current length into the local dimension.

        if (eigenvectors.Length != dimension * dimension || // Reject the invalid input or state before the remaining operation can use it.
            standardNormal.Length != dimension || // Allow this condition as an alternative to the preceding predicate.
            destination.Length != dimension) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "CMA-ES transform buffer dimensions are inconsistent."); // Supply this fixed value at argument 1 of ArgumentException.
        } // Continue into the operation only when the guard permits it.

        destination.Clear(); // Discard the previous contents before this storage is reused.

        for (int column = 0; // Index this pass using the number of decision coordinates as its boundary.
             column < dimension; // Keep this pass within the range ending at dimension.
             column++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the column index.
            double scaled = // Keep the scaled local to the operation that uses it below.
                axisScales[column] * // Use this value as a factor in the product.
                standardNormal[column]; // Use this value as a factor in the product.

            for (int row = 0; // Index this pass using the number of decision coordinates as its boundary.
                 row < dimension; // Keep this pass within the range ending at dimension.
                 row++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the row index.
                destination[row] += // Accumulate the contribution in the selected entry of destination.
                    eigenvectors[ // Use this value as a factor in the product.
                        (row * dimension) + // Include this value in the accumulated sum.
                        column] * // Include the column in the accumulated sum.
                    scaled; // Use the scaled as a factor in the product.
            } // Finish the current indexed update before advancing row.
        } // Finish the current indexed update before advancing column.
    } // Return control to the caller after Transform completes.

    public static void ApplyInverseSquareRoot( // Perform apply inverse square root using the supplied inputs.
        ReadOnlySpan<double> eigenvectors, // Receive the eigenvectors through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> axisScales, // Receive the axis scales through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> vector, // Receive the vector through the ReadOnlySpan<double> contract.
        Span<double> destination) // Receive the destination through the Span<double> contract.
    { // Apply the proposed operation to the supplied candidate or state.
        int dimension = // Resolve the number of coordinates before allocating or traversing candidate storage.
            axisScales.Length; // Read the current length into the local dimension.

        if (eigenvectors.Length != dimension * dimension || // Reject the invalid input or state before the remaining operation can use it.
            vector.Length != dimension || // Allow this condition as an alternative to the preceding predicate.
            destination.Length != dimension) // Allow this final alternative to satisfy the branch condition.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "CMA-ES inverse-square-root buffer dimensions are inconsistent."); // Supply this fixed value at argument 1 of ArgumentException.
        } // Continue into the operation only when the guard permits it.

        double[] projected = // Keep the projected local to the operation that uses it below.
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        for (int column = 0; // Index this pass using the number of decision coordinates as its boundary.
             column < dimension; // Keep this pass within the range ending at dimension.
             column++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the column index.
            double dot = 0.0; // Keep the dot local to the operation that uses it below.

            for (int row = 0; // Index this pass using the number of decision coordinates as its boundary.
                 row < dimension; // Keep this pass within the range ending at dimension.
                 row++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the row index.
                dot += // Accumulate this contribution in the dot.
                    eigenvectors[ // Use this value as a factor in the product.
                        (row * dimension) + // Include this value in the accumulated sum.
                        column] * // Include the column in the accumulated sum.
                    vector[row]; // Use this value as a factor in the product.
            } // Finish the current indexed update before advancing row.

            projected[column] = // Store this step's value in the selected entry of projected.
                dot / // Use the dot as the numerator.
                axisScales[column]; // Use this denominator to scale the numerator.
        } // Finish the current indexed update before advancing column.

        destination.Clear(); // Discard the previous contents before this storage is reused.

        for (int column = 0; // Index this pass using the number of decision coordinates as its boundary.
             column < dimension; // Keep this pass within the range ending at dimension.
             column++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the column index.
            double coefficient = // Keep the coefficient local to the operation that uses it below.
                projected[column]; // Provide the initial value for the coefficient.

            for (int row = 0; // Index this pass using the number of decision coordinates as its boundary.
                 row < dimension; // Keep this pass within the range ending at dimension.
                 row++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the row index.
                destination[row] += // Accumulate the contribution in the selected entry of destination.
                    eigenvectors[ // Use this value as a factor in the product.
                        (row * dimension) + // Include this value in the accumulated sum.
                        column] * // Include the column in the accumulated sum.
                    coefficient; // Use the coefficient as a factor in the product.
            } // Finish the current indexed update before advancing row.
        } // Finish the current indexed update before advancing column.
    } // End the update before the surrounding search consumes the resulting state.
} // End the scope of the members that make up CmaEsSymmetricEigenSolver.
