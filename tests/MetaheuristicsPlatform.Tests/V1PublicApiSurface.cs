using System; // Bring the System contracts into scope for this file.
using System.Collections.Generic; // Bring the System.Collections.Generic contracts into scope for this file.
using System.Globalization; // Bring the System.Globalization contracts into scope for this file.
using System.Linq; // Bring the System.Linq contracts into scope for this file.
using System.Reflection; // Bring the System.Reflection contracts into scope for this file.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

internal static class V1PublicApiSurface // Keep the fixture inputs and operations supplied by V1PublicApiSurface together.
{ // Keep scenario setup and checks for V1PublicApiSurface together.
    internal static string[] Capture(Assembly assembly) // Expose the result of capture through the string[] contract.
    { // Prepare the local state needed to produce the result of Capture.
        var signatures = new List<string>(); // Keep the signatures local to the operation that uses it below.

        foreach (var type in assembly.GetExportedTypes().OrderBy(FormatType, StringComparer.Ordinal)) // Process each type from the supplied sequence.
        { // Handle the current type from the input sequence.
            var typeName = FormatType(type); // Keep the type name local to the operation that uses it below.
            var kind = // Keep the kind local to the operation that uses it below.
                type.IsInterface ? "interface" : // Resolve kind using the condition that selects the appropriate value.
                type.IsEnum ? "enum" : // Use the branch selected by the condition to produce the result.
                typeof(MulticastDelegate).IsAssignableFrom(type.BaseType) ? "delegate" : // Use the branch selected by the condition to produce the result.
                type.IsValueType ? "struct" : // Use the branch selected by the condition to produce the result.
                "class"; // Finish establishing the local kind before using it below.

            signatures.Add( // Retain the supplied entry in the destination collection.
                "TYPE|" + typeName + // Pass the sum of these contributions to Add.
                "|kind=" + kind + // Include this value in the accumulated sum.
                "|base=" + (type.BaseType is null ? "" : FormatType(type.BaseType))); // Include this value in the accumulated sum.

            foreach (var implemented in type.GetInterfaces().OrderBy(FormatType, StringComparer.Ordinal)) // Process each implemented from the supplied sequence.
            { // Handle the current implemented from the input sequence.
                signatures.Add("IMPLEMENTS|" + typeName + "|" + FormatType(implemented)); // Retain the supplied entry in the destination collection.
            } // Finish the current implemented before advancing the sequence.

            foreach (var constraint in FormatGenericConstraints(type.GetGenericArguments())) // Process each constraint from the supplied sequence.
            { // Handle the current constraint from the input sequence.
                signatures.Add("TYPECONSTRAINT|" + typeName + "|" + constraint); // Retain the supplied entry in the destination collection.
            } // Finish the current constraint before advancing the sequence.

            var flags = // Keep the flags local to the operation that uses it below.
                BindingFlags.Public | // Provide the initial value for the flags.
                BindingFlags.Instance | // Combine the enabled bits from both operands.
                BindingFlags.Static | // Combine the enabled bits from both operands.
                BindingFlags.DeclaredOnly; // Combine the enabled bits from both operands.

            foreach (var constructor in type.GetConstructors(flags).OrderBy(FormatConstructor, StringComparer.Ordinal)) // Process each constructor from the supplied sequence.
            { // Handle the current constructor from the input sequence.
                signatures.Add("CTOR|" + typeName + "|" + FormatConstructor(constructor)); // Retain the supplied entry in the destination collection.
            } // Finish the current constructor before advancing the sequence.

            foreach (var method in type.GetMethods(flags).OrderBy(FormatMethod, StringComparer.Ordinal)) // Process each method from the supplied sequence.
            { // Handle the current method from the input sequence.
                if (method.IsSpecialName && // Require all the stated predicates before taking this branch.
                    (method.Name.StartsWith("get_", StringComparison.Ordinal) || // Require this additional condition before taking the guarded path.
                     method.Name.StartsWith("set_", StringComparison.Ordinal) || // Allow this alternative condition to satisfy the check.
                     method.Name.StartsWith("add_", StringComparison.Ordinal) || // Allow this alternative condition to satisfy the check.
                     method.Name.StartsWith("remove_", StringComparison.Ordinal))) // Allow this alternative condition to satisfy the check.
                { // Exclude the current entry from the rest of this iteration.
                    continue; // Leave this entry out of the remaining work for the current pass.
                } // Process only entries that survive this filter.

                var methodKey = FormatMethod(method); // Keep the method key local to the operation that uses it below.
                signatures.Add("METHOD|" + typeName + "|" + methodKey); // Retain the supplied entry in the destination collection.

                if (method.IsStatic) // Use the completed condition to select whether this branch may proceed.
                { // Keep the work that requires this condition separate from its alternative.
                    signatures.Add("METHODSTATIC|" + typeName + "|" + methodKey); // Retain the supplied entry in the destination collection.
                } // Finish the selected case before the common continuation.
                else // Select the alternative path when the preceding guard does not hold.
                { // Handle the complementary case after the preceding condition failed.
                    signatures.Add("METHODINSTANCE|" + typeName + "|" + methodKey); // Retain the supplied entry in the destination collection.
                } // Finish the alternative path before continuing.

                if (method.IsVirtual) // Use the completed condition to select whether this branch may proceed.
                { // Keep the work that depends on this condition within the guarded path.
                    signatures.Add("METHODVIRTUAL|" + typeName + "|" + methodKey); // Retain the supplied entry in the destination collection.
                } // Rejoin the enclosing operation after handling this condition.

                if (method.IsAbstract) // Use the completed condition to select whether this branch may proceed.
                { // Keep the work that depends on this condition within the guarded path.
                    signatures.Add("METHODABSTRACT|" + typeName + "|" + methodKey); // Retain the supplied entry in the destination collection.
                } // Rejoin the enclosing operation after handling this condition.

                foreach (var constraint in FormatGenericConstraints(method.GetGenericArguments())) // Process each constraint from the supplied sequence.
                { // Handle the current constraint from the input sequence.
                    signatures.Add("METHODCONSTRAINT|" + typeName + "|" + methodKey + "|" + constraint); // Retain the supplied entry in the destination collection.
                } // Finish the current constraint before advancing the sequence.
            } // Finish the current method before advancing the sequence.

            foreach (var property in type.GetProperties(flags).OrderBy(FormatProperty, StringComparer.Ordinal)) // Process each property from the supplied sequence.
            { // Handle the current property from the input sequence.
                var getter = property.GetMethod; // Keep the getter local to the operation that uses it below.
                var setter = property.SetMethod; // Keep the setter local to the operation that uses it below.

                if ((getter is null || !getter.IsPublic) && // Require all the stated predicates before taking this branch.
                    (setter is null || !setter.IsPublic)) // Require this additional condition before taking the guarded path.
                { // Exclude the current entry from the rest of this iteration.
                    continue; // Leave this entry out of the remaining work for the current pass.
                } // Process only entries that survive this filter.

                var propertyKey = FormatProperty(property); // Keep the property key local to the operation that uses it below.
                signatures.Add("PROPERTY|" + typeName + "|" + propertyKey); // Retain the supplied entry in the destination collection.

                if (getter is not null && getter.IsPublic) // Require all the stated predicates before taking this branch.
                { // Keep the work that depends on this condition within the guarded path.
                    signatures.Add("PROPERTYGET|" + typeName + "|" + propertyKey); // Retain the supplied entry in the destination collection.
                } // Rejoin the enclosing operation after handling this condition.

                if (setter is not null && setter.IsPublic) // Require all the stated predicates before taking this branch.
                { // Keep the work that depends on this condition within the guarded path.
                    signatures.Add("PROPERTYSET|" + typeName + "|" + propertyKey); // Retain the supplied entry in the destination collection.
                } // Rejoin the enclosing operation after handling this condition.
            } // Finish the current property before advancing the sequence.

            foreach (var eventInfo in type.GetEvents(flags).OrderBy(e => e.Name, StringComparer.Ordinal)) // Process each event info from the supplied sequence.
            { // Handle the current eventInfo from the input sequence.
                var add = eventInfo.AddMethod; // Keep the add local to the operation that uses it below.
                var remove = eventInfo.RemoveMethod; // Keep the remove local to the operation that uses it below.

                if ((add is null || !add.IsPublic) && // Require all the stated predicates before taking this branch.
                    (remove is null || !remove.IsPublic)) // Require this additional condition before taking the guarded path.
                { // Exclude the current entry from the rest of this iteration.
                    continue; // Leave this entry out of the remaining work for the current pass.
                } // Process only entries that survive this filter.

                signatures.Add( // Retain the supplied entry in the destination collection.
                    "EVENT|" + typeName + "|" + eventInfo.Name + ":" + // Pass the sum of these contributions to Add.
                    FormatType(eventInfo.EventHandlerType!)); // Include this value in the accumulated sum.
            } // Finish the current eventInfo before advancing the sequence.

            foreach (var field in type.GetFields(flags).OrderBy(f => f.Name, StringComparer.Ordinal)) // Process each field from the supplied sequence.
            { // Handle the current field from the input sequence.
                var fieldKey = field.Name + ":" + FormatType(field.FieldType); // Keep the field key local to the operation that uses it below.
                signatures.Add("FIELD|" + typeName + "|" + fieldKey); // Retain the supplied entry in the destination collection.
                signatures.Add( // Retain the supplied entry in the destination collection.
                    (field.IsStatic ? "FIELDSTATIC|" : "FIELDINSTANCE|") + // Include this value in the accumulated sum.
                    typeName + "|" + fieldKey); // Include the type name in the accumulated sum.

                if (field.IsLiteral) // Use the completed condition to select whether this branch may proceed.
                { // Keep the work that requires this condition separate from its alternative.
                    signatures.Add( // Retain the supplied entry in the destination collection.
                        "FIELDCONST|" + typeName + "|" + fieldKey + "|" + // Pass the sum of these contributions to Add.
                        EscapeValue(field.GetRawConstantValue())); // Include this value in the accumulated sum.
                } // Finish the selected case before the common continuation.
                else if (field.IsInitOnly) // Use the completed condition to select whether this branch may proceed.
                { // Keep the work that requires this condition separate from its alternative.
                    signatures.Add("FIELDREADONLY|" + typeName + "|" + fieldKey); // Retain the supplied entry in the destination collection.
                } // Finish the selected case before the common continuation.
                else // Select the alternative path when the preceding guard does not hold.
                { // Handle the complementary case after the preceding condition failed.
                    signatures.Add("FIELDMUTABLE|" + typeName + "|" + fieldKey); // Retain the supplied entry in the destination collection.
                } // Finish the alternative path before continuing.
            } // Finish the current field before advancing the sequence.
        } // Finish the current type before advancing the sequence.

        return signatures // Return the result produced by ToArray directly to the caller.
            .Distinct(StringComparer.Ordinal) // Read or invoke the distinct member on the value produced above.
            .OrderBy(value => value, StringComparer.Ordinal) // Apply the stated ordering key to the sequence.
            .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.
    } // End Capture after resolving its result or failure path.

    private static string FormatConstructor(ConstructorInfo constructor) // Expose the result of format constructor through the string contract.
    { // Prepare the local state needed to produce the result of FormatConstructor.
        return ".ctor(" + // Return the computed value without retaining local intermediate state.
            string.Join(",", constructor.GetParameters().Select(FormatParameter)) + // Include this value in the accumulated sum.
            ")"; // Include this value in the accumulated sum.
    } // End FormatConstructor after resolving its result or failure path.

    private static string FormatMethod(MethodInfo method) // Expose the result of format method through the string contract.
    { // Prepare the local state needed to produce the result of FormatMethod.
        var generic = // Keep the generic local to the operation that uses it below.
            method.IsGenericMethodDefinition // Resolve generic using the condition that selects the appropriate value.
                ? "<" + string.Join(",", method.GetGenericArguments().Select(argument => argument.Name)) + ">" // Use this value when the preceding condition holds.
                : ""; // Use this alternative when the preceding condition fails.

        return method.Name + // Return the computed value without retaining local intermediate state.
            generic + // Include the generic in the accumulated sum.
            "(" + // Include this value in the accumulated sum.
            string.Join(",", method.GetParameters().Select(FormatParameter)) + // Include this value in the accumulated sum.
            ")->" + // Include this value in the accumulated sum.
            FormatType(method.ReturnType); // Include this value in the accumulated sum.
    } // End FormatMethod after resolving its result or failure path.

    private static string FormatProperty(PropertyInfo property) // Expose the result of format property through the string contract.
    { // Prepare the local state needed to produce the result of FormatProperty.
        var indexParameters = property.GetIndexParameters(); // Keep the index parameters local to the operation that uses it below.
        var index = // Keep the index local to the operation that uses it below.
            indexParameters.Length == 0 // Resolve index using the condition that selects the appropriate value.
                ? "" // Use this value when the preceding condition holds.
                : "[" + string.Join(",", indexParameters.Select(FormatParameter)) + "]"; // Use this alternative when the preceding condition fails.

        return property.Name + index + ":" + FormatType(property.PropertyType); // Return the computed value without retaining local intermediate state.
    } // End FormatProperty after resolving its result or failure path.

    private static string FormatParameter(ParameterInfo parameter) // Expose the result of format parameter through the string contract.
    { // Prepare the local state needed to produce the result of FormatParameter.
        var parameterType = parameter.ParameterType; // Keep the parameter type local to the operation that uses it below.
        var modifier = ""; // Keep the modifier local to the operation that uses it below.

        if (parameterType.IsByRef) // Use the completed condition to select whether this branch may proceed.
        { // Keep the work that depends on this condition within the guarded path.
            if (parameter.IsOut) // Use the completed condition to select whether this branch may proceed.
            { // Keep the work that requires this condition separate from its alternative.
                modifier = "out "; // Set the modifier for later work on this path.
            } // Finish the selected case before the common continuation.
            else if (parameter.IsIn) // Use the completed condition to select whether this branch may proceed.
            { // Keep the work that requires this condition separate from its alternative.
                modifier = "in "; // Set the modifier for later work on this path.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                modifier = "ref "; // Set the modifier for later work on this path.
            } // Finish the alternative path before continuing.

            parameterType = parameterType.GetElementType()!; // Set the parameter type for later work on this path.
        } // Rejoin the enclosing operation after handling this condition.

        var optional = // Keep the optional local to the operation that uses it below.
            parameter.IsOptional // Resolve optional using the condition that selects the appropriate value.
                ? "=optional:" + EscapeValue(parameter.DefaultValue) // Use this value when the preceding condition holds.
                : ""; // Use this alternative when the preceding condition fails.

        return modifier + // Return the computed value without retaining local intermediate state.
            FormatType(parameterType) + // Include this value in the accumulated sum.
            " " + // Include this value in the accumulated sum.
            parameter.Name + // Include this value in the accumulated sum.
            optional; // Include the optional in the accumulated sum.
    } // End FormatParameter after resolving its result or failure path.

    private static IEnumerable<string> FormatGenericConstraints(IEnumerable<Type> parameters) // Expose the result of format generic constraints through the IEnumerable<string> contract.
    { // Prepare the local state needed to produce the result of FormatGenericConstraints.
        foreach (var parameter in parameters.Where(value => value.IsGenericParameter)) // Process each parameter from the supplied sequence.
        { // Handle the current parameter from the input sequence.
            var parts = new List<string>(); // Keep the parts local to the operation that uses it below.
            var attributes = // Keep the attributes local to the operation that uses it below.
                parameter.GenericParameterAttributes & // Provide the initial value for the attributes.
                GenericParameterAttributes.SpecialConstraintMask; // Keep only the bits enabled by both operands.

            if ((attributes & GenericParameterAttributes.ReferenceTypeConstraint) != 0) // Handle the case where the compared values differ.
            { // Keep the work that depends on this condition within the guarded path.
                parts.Add("class"); // Retain the supplied entry in the destination collection.
            } // Rejoin the enclosing operation after handling this condition.

            if ((attributes & GenericParameterAttributes.NotNullableValueTypeConstraint) != 0) // Handle the case where the compared values differ.
            { // Keep the work that depends on this condition within the guarded path.
                parts.Add("struct"); // Retain the supplied entry in the destination collection.
            } // Rejoin the enclosing operation after handling this condition.

            foreach (var constraint in parameter.GetGenericParameterConstraints().OrderBy(FormatType, StringComparer.Ordinal)) // Process each constraint from the supplied sequence.
            { // Handle the current constraint from the input sequence.
                parts.Add(FormatType(constraint)); // Retain the supplied entry in the destination collection.
            } // Finish the current constraint before advancing the sequence.

            if ((attributes & GenericParameterAttributes.DefaultConstructorConstraint) != 0) // Handle the case where the compared values differ.
            { // Keep the work that depends on this condition within the guarded path.
                parts.Add("new()"); // Retain the supplied entry in the destination collection.
            } // Rejoin the enclosing operation after handling this condition.

            yield return parameter.Name + ":" + string.Join(",", parts); // Emit this entry before continuing the deferred enumeration.
        } // Finish the current parameter before advancing the sequence.
    } // End FormatGenericConstraints after resolving its result or failure path.

    private static string FormatType(Type type) // Expose the result of format type through the string contract.
    { // Prepare the local state needed to produce the result of FormatType.
        if (type.IsByRef) // Use the completed condition to select whether this branch may proceed.
        { // Resolve this case immediately instead of running the rest of the operation.
            return FormatType(type.GetElementType()!) + "&"; // Return the computed value without retaining local intermediate state.
        } // Continue into the remaining work only when this early-return condition does not hold.

        if (type.IsPointer) // Use the completed condition to select whether this branch may proceed.
        { // Resolve this case immediately instead of running the rest of the operation.
            return FormatType(type.GetElementType()!) + "*"; // Return the computed value without retaining local intermediate state.
        } // Continue into the remaining work only when this early-return condition does not hold.

        if (type.IsArray) // Use the completed condition to select whether this branch may proceed.
        { // Resolve this case immediately instead of running the rest of the operation.
            return FormatType(type.GetElementType()!) + // Return the computed value without retaining local intermediate state.
                "[" + new string(',', type.GetArrayRank() - 1) + "]"; // Include this value in the accumulated sum.
        } // Continue into the remaining work only when this early-return condition does not hold.

        if (type.IsGenericParameter) // Use the completed condition to select whether this branch may proceed.
        { // Resolve this case immediately instead of running the rest of the operation.
            return "!" + type.Name; // Return the computed value without retaining local intermediate state.
        } // Continue into the remaining work only when this early-return condition does not hold.

        if (type.IsGenericType) // Use the completed condition to select whether this branch may proceed.
        { // Keep the work that depends on this condition within the guarded path.
            var definition = // Keep the definition local to the operation that uses it below.
                type.IsGenericTypeDefinition // Resolve definition using the condition that selects the appropriate value.
                    ? type // Use this value when the preceding condition holds.
                    : type.GetGenericTypeDefinition(); // Use this alternative when the preceding condition fails.

            var name = // Keep the name local to the operation that uses it below.
                (definition.FullName ?? definition.Name).Replace('+', '.'); // Use the result of Replace as the name for subsequent work.

            return name + // Return the computed value without retaining local intermediate state.
                "<" + // Include this value in the accumulated sum.
                string.Join(",", type.GetGenericArguments().Select(FormatType)) + // Include this value in the accumulated sum.
                ">"; // Include this value in the accumulated sum.
        } // Rejoin the enclosing operation after handling this condition.

        return (type.FullName ?? type.Name).Replace('+', '.'); // Return the result produced by Replace directly to the caller.
    } // End FormatType after resolving its result or failure path.

    private static string EscapeValue(object? value) // Expose the result of escape value through the string contract.
    { // Prepare the local state needed to produce the result of EscapeValue.
        if (value is null) // Use the completed condition to select whether this branch may proceed.
        { // Handle the path where no optional value is available.
            return "null"; // Use this fixed outcome to exercise the caller's handling of the fixture.
        } // Keep the missing-value handling separate from the common path.

        var text = // Keep the text local to the operation that uses it below.
            Convert.ToString(value, CultureInfo.InvariantCulture) ?? // Provide the initial value for the text.
            ""; // Supply the fallback when the preferred value is unavailable.

        return text // Return the result produced by Replace directly to the caller.
            .Replace("\\", "\\\\", StringComparison.Ordinal) // Read or invoke the replace member on the value produced above.
            .Replace("|", "\\|", StringComparison.Ordinal) // Read or invoke the replace member on the value produced above.
            .Replace("\r", "\\r", StringComparison.Ordinal) // Read or invoke the replace member on the value produced above.
            .Replace("\n", "\\n", StringComparison.Ordinal); // Read or invoke the replace member on the value produced above.
    } // End EscapeValue after resolving its result or failure path.
} // End the fixture scope for V1PublicApiSurface.