using System; // Bring the System contracts into scope for this file.
using System.Collections.Generic; // Bring the System.Collections.Generic contracts into scope for this file.
using System.Globalization; // Bring the System.Globalization contracts into scope for this file.
using System.Linq; // Bring the System.Linq contracts into scope for this file.
using System.Reflection; // Bring the System.Reflection contracts into scope for this file.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

internal static class V1PublicApiSurface
{ // Keep scenario setup and checks for V1PublicApiSurface together.
    internal static string[] Capture(Assembly assembly)
    { // Prepare the local state needed to produce the result of Capture.
        var signatures = new List<string>();

        foreach (var type in assembly.GetExportedTypes().OrderBy(FormatType, StringComparer.Ordinal)) // Process each type from the supplied sequence.
        { // Handle the current type from the input sequence.
            var typeName = FormatType(type);
            var kind =
                type.IsInterface ? "interface" : // Resolve kind using the condition that selects the appropriate value.
                type.IsEnum ? "enum" :
                typeof(MulticastDelegate).IsAssignableFrom(type.BaseType) ? "delegate" :
                type.IsValueType ? "struct" :
                "class";

            signatures.Add(
                "TYPE|" + typeName + // Pass the sum of these contributions to Add.
                "|kind=" + kind + // Include this value in the accumulated sum.
                "|base=" + (type.BaseType is null ? "" : FormatType(type.BaseType))); // Include this value in the accumulated sum.

            foreach (var implemented in type.GetInterfaces().OrderBy(FormatType, StringComparer.Ordinal)) // Process each implemented from the supplied sequence.
            { // Handle the current implemented from the input sequence.
                signatures.Add("IMPLEMENTS|" + typeName + "|" + FormatType(implemented));
            } // Finish the current implemented before advancing the sequence.

            foreach (var constraint in FormatGenericConstraints(type.GetGenericArguments())) // Process each constraint from the supplied sequence.
            { // Handle the current constraint from the input sequence.
                signatures.Add("TYPECONSTRAINT|" + typeName + "|" + constraint);
            } // Finish the current constraint before advancing the sequence.

            var flags =
                BindingFlags.Public |
                BindingFlags.Instance |
                BindingFlags.Static |
                BindingFlags.DeclaredOnly;

            foreach (var constructor in type.GetConstructors(flags).OrderBy(FormatConstructor, StringComparer.Ordinal)) // Process each constructor from the supplied sequence.
            { // Handle the current constructor from the input sequence.
                signatures.Add("CTOR|" + typeName + "|" + FormatConstructor(constructor));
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

                var methodKey = FormatMethod(method);
                signatures.Add("METHOD|" + typeName + "|" + methodKey);

                if (method.IsStatic)
                { // Keep the work that requires this condition separate from its alternative.
                    signatures.Add("METHODSTATIC|" + typeName + "|" + methodKey);
                } // Finish the selected case before the common continuation.
                else // Select the alternative path when the preceding guard does not hold.
                { // Handle the complementary case after the preceding condition failed.
                    signatures.Add("METHODINSTANCE|" + typeName + "|" + methodKey);
                } // Finish the alternative path before continuing.

                if (method.IsVirtual)
                { // Keep the work that depends on this condition within the guarded path.
                    signatures.Add("METHODVIRTUAL|" + typeName + "|" + methodKey);
                } // Rejoin the enclosing operation after handling this condition.

                if (method.IsAbstract)
                { // Keep the work that depends on this condition within the guarded path.
                    signatures.Add("METHODABSTRACT|" + typeName + "|" + methodKey);
                } // Rejoin the enclosing operation after handling this condition.

                foreach (var constraint in FormatGenericConstraints(method.GetGenericArguments())) // Process each constraint from the supplied sequence.
                { // Handle the current constraint from the input sequence.
                    signatures.Add("METHODCONSTRAINT|" + typeName + "|" + methodKey + "|" + constraint);
                } // Finish the current constraint before advancing the sequence.
            } // Finish the current method before advancing the sequence.

            foreach (var property in type.GetProperties(flags).OrderBy(FormatProperty, StringComparer.Ordinal)) // Process each property from the supplied sequence.
            { // Handle the current property from the input sequence.
                var getter = property.GetMethod;
                var setter = property.SetMethod;

                if ((getter is null || !getter.IsPublic) && // Require all the stated predicates before taking this branch.
                    (setter is null || !setter.IsPublic)) // Require this additional condition before taking the guarded path.
                { // Exclude the current entry from the rest of this iteration.
                    continue; // Leave this entry out of the remaining work for the current pass.
                } // Process only entries that survive this filter.

                var propertyKey = FormatProperty(property);
                signatures.Add("PROPERTY|" + typeName + "|" + propertyKey);

                if (getter is not null && getter.IsPublic) // Require all the stated predicates before taking this branch.
                { // Keep the work that depends on this condition within the guarded path.
                    signatures.Add("PROPERTYGET|" + typeName + "|" + propertyKey);
                } // Rejoin the enclosing operation after handling this condition.

                if (setter is not null && setter.IsPublic) // Require all the stated predicates before taking this branch.
                { // Keep the work that depends on this condition within the guarded path.
                    signatures.Add("PROPERTYSET|" + typeName + "|" + propertyKey);
                } // Rejoin the enclosing operation after handling this condition.
            } // Finish the current property before advancing the sequence.

            foreach (var eventInfo in type.GetEvents(flags).OrderBy(e => e.Name, StringComparer.Ordinal)) // Process each event info from the supplied sequence.
            { // Handle the current eventInfo from the input sequence.
                var add = eventInfo.AddMethod;
                var remove = eventInfo.RemoveMethod;

                if ((add is null || !add.IsPublic) && // Require all the stated predicates before taking this branch.
                    (remove is null || !remove.IsPublic)) // Require this additional condition before taking the guarded path.
                { // Exclude the current entry from the rest of this iteration.
                    continue; // Leave this entry out of the remaining work for the current pass.
                } // Process only entries that survive this filter.

                signatures.Add(
                    "EVENT|" + typeName + "|" + eventInfo.Name + ":" + // Pass the sum of these contributions to Add.
                    FormatType(eventInfo.EventHandlerType!)); // Include this value in the accumulated sum.
            } // Finish the current eventInfo before advancing the sequence.

            foreach (var field in type.GetFields(flags).OrderBy(f => f.Name, StringComparer.Ordinal)) // Process each field from the supplied sequence.
            { // Handle the current field from the input sequence.
                var fieldKey = field.Name + ":" + FormatType(field.FieldType);
                signatures.Add("FIELD|" + typeName + "|" + fieldKey);
                signatures.Add(
                    (field.IsStatic ? "FIELDSTATIC|" : "FIELDINSTANCE|") + // Include this value in the accumulated sum.
                    typeName + "|" + fieldKey); // Include the type name in the accumulated sum.

                if (field.IsLiteral)
                { // Keep the work that requires this condition separate from its alternative.
                    signatures.Add(
                        "FIELDCONST|" + typeName + "|" + fieldKey + "|" + // Pass the sum of these contributions to Add.
                        EscapeValue(field.GetRawConstantValue())); // Include this value in the accumulated sum.
                } // Finish the selected case before the common continuation.
                else if (field.IsInitOnly)
                { // Keep the work that requires this condition separate from its alternative.
                    signatures.Add("FIELDREADONLY|" + typeName + "|" + fieldKey);
                } // Finish the selected case before the common continuation.
                else // Select the alternative path when the preceding guard does not hold.
                { // Handle the complementary case after the preceding condition failed.
                    signatures.Add("FIELDMUTABLE|" + typeName + "|" + fieldKey);
                } // Finish the alternative path before continuing.
            } // Finish the current field before advancing the sequence.
        } // Finish the current type before advancing the sequence.

        return signatures // Return the result produced by ToArray directly to the caller.
            .Distinct(StringComparer.Ordinal)
            .OrderBy(value => value, StringComparer.Ordinal) // Apply the stated ordering key to the sequence.
            .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.
    } // End Capture after resolving its result or failure path.

    private static string FormatConstructor(ConstructorInfo constructor)
    { // Prepare the local state needed to produce the result of FormatConstructor.
        return ".ctor(" + // Return the computed value without retaining local intermediate state.
            string.Join(",", constructor.GetParameters().Select(FormatParameter)) + // Include this value in the accumulated sum.
            ")"; // Include this value in the accumulated sum.
    } // End FormatConstructor after resolving its result or failure path.

    private static string FormatMethod(MethodInfo method)
    { // Prepare the local state needed to produce the result of FormatMethod.
        var generic =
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

    private static string FormatProperty(PropertyInfo property)
    { // Prepare the local state needed to produce the result of FormatProperty.
        var indexParameters = property.GetIndexParameters();
        var index =
            indexParameters.Length == 0 // Resolve index using the condition that selects the appropriate value.
                ? "" // Use this value when the preceding condition holds.
                : "[" + string.Join(",", indexParameters.Select(FormatParameter)) + "]"; // Use this alternative when the preceding condition fails.

        return property.Name + index + ":" + FormatType(property.PropertyType); // Return the computed value without retaining local intermediate state.
    } // End FormatProperty after resolving its result or failure path.

    private static string FormatParameter(ParameterInfo parameter)
    { // Prepare the local state needed to produce the result of FormatParameter.
        var parameterType = parameter.ParameterType;
        var modifier = "";

        if (parameterType.IsByRef)
        { // Keep the work that depends on this condition within the guarded path.
            if (parameter.IsOut)
            { // Keep the work that requires this condition separate from its alternative.
                modifier = "out "; // Set the modifier for later work on this path.
            } // Finish the selected case before the common continuation.
            else if (parameter.IsIn)
            { // Keep the work that requires this condition separate from its alternative.
                modifier = "in "; // Set the modifier for later work on this path.
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                modifier = "ref "; // Set the modifier for later work on this path.
            } // Finish the alternative path before continuing.

            parameterType = parameterType.GetElementType()!; // Set the parameter type for later work on this path.
        } // Rejoin the enclosing operation after handling this condition.

        var optional =
            parameter.IsOptional // Resolve optional using the condition that selects the appropriate value.
                ? "=optional:" + EscapeValue(parameter.DefaultValue) // Use this value when the preceding condition holds.
                : ""; // Use this alternative when the preceding condition fails.

        return modifier + // Return the computed value without retaining local intermediate state.
            FormatType(parameterType) + // Include this value in the accumulated sum.
            " " + // Include this value in the accumulated sum.
            parameter.Name + // Include this value in the accumulated sum.
            optional; // Include the optional in the accumulated sum.
    } // End FormatParameter after resolving its result or failure path.

    private static IEnumerable<string> FormatGenericConstraints(IEnumerable<Type> parameters)
    { // Prepare the local state needed to produce the result of FormatGenericConstraints.
        foreach (var parameter in parameters.Where(value => value.IsGenericParameter)) // Process each parameter from the supplied sequence.
        { // Handle the current parameter from the input sequence.
            var parts = new List<string>();
            var attributes =
                parameter.GenericParameterAttributes &
                GenericParameterAttributes.SpecialConstraintMask;

            if ((attributes & GenericParameterAttributes.ReferenceTypeConstraint) != 0) // Handle the case where the compared values differ.
            { // Keep the work that depends on this condition within the guarded path.
                parts.Add("class");
            } // Rejoin the enclosing operation after handling this condition.

            if ((attributes & GenericParameterAttributes.NotNullableValueTypeConstraint) != 0) // Handle the case where the compared values differ.
            { // Keep the work that depends on this condition within the guarded path.
                parts.Add("struct");
            } // Rejoin the enclosing operation after handling this condition.

            foreach (var constraint in parameter.GetGenericParameterConstraints().OrderBy(FormatType, StringComparer.Ordinal)) // Process each constraint from the supplied sequence.
            { // Handle the current constraint from the input sequence.
                parts.Add(FormatType(constraint));
            } // Finish the current constraint before advancing the sequence.

            if ((attributes & GenericParameterAttributes.DefaultConstructorConstraint) != 0) // Handle the case where the compared values differ.
            { // Keep the work that depends on this condition within the guarded path.
                parts.Add("new()");
            } // Rejoin the enclosing operation after handling this condition.

            yield return parameter.Name + ":" + string.Join(",", parts);
        } // Finish the current parameter before advancing the sequence.
    } // End FormatGenericConstraints after resolving its result or failure path.

    private static string FormatType(Type type)
    { // Prepare the local state needed to produce the result of FormatType.
        if (type.IsByRef)
        { // Resolve this case immediately instead of running the rest of the operation.
            return FormatType(type.GetElementType()!) + "&"; // Return the computed value without retaining local intermediate state.
        } // Continue into the remaining work only when this early-return condition does not hold.

        if (type.IsPointer)
        { // Resolve this case immediately instead of running the rest of the operation.
            return FormatType(type.GetElementType()!) + "*"; // Return the computed value without retaining local intermediate state.
        } // Continue into the remaining work only when this early-return condition does not hold.

        if (type.IsArray)
        { // Resolve this case immediately instead of running the rest of the operation.
            return FormatType(type.GetElementType()!) + // Return the computed value without retaining local intermediate state.
                "[" + new string(',', type.GetArrayRank() - 1) + "]"; // Include this value in the accumulated sum.
        } // Continue into the remaining work only when this early-return condition does not hold.

        if (type.IsGenericParameter)
        { // Resolve this case immediately instead of running the rest of the operation.
            return "!" + type.Name; // Return the computed value without retaining local intermediate state.
        } // Continue into the remaining work only when this early-return condition does not hold.

        if (type.IsGenericType)
        { // Keep the work that depends on this condition within the guarded path.
            var definition =
                type.IsGenericTypeDefinition // Resolve definition using the condition that selects the appropriate value.
                    ? type // Use this value when the preceding condition holds.
                    : type.GetGenericTypeDefinition(); // Use this alternative when the preceding condition fails.

            var name =
                (definition.FullName ?? definition.Name).Replace('+', '.'); // Use the result of Replace as the name for subsequent work.

            return name + // Return the computed value without retaining local intermediate state.
                "<" + // Include this value in the accumulated sum.
                string.Join(",", type.GetGenericArguments().Select(FormatType)) + // Include this value in the accumulated sum.
                ">"; // Include this value in the accumulated sum.
        } // Rejoin the enclosing operation after handling this condition.

        return (type.FullName ?? type.Name).Replace('+', '.'); // Return the result produced by Replace directly to the caller.
    } // End FormatType after resolving its result or failure path.

    private static string EscapeValue(object? value)
    { // Prepare the local state needed to produce the result of EscapeValue.
        if (value is null)
        { // Handle the path where no optional value is available.
            return "null";
        } // Keep the missing-value handling separate from the common path.

        var text =
            Convert.ToString(value, CultureInfo.InvariantCulture) ??
            ""; // Supply the fallback when the preferred value is unavailable.

        return text // Return the result produced by Replace directly to the caller.
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("|", "\\|", StringComparison.Ordinal)
            .Replace("\r", "\\r", StringComparison.Ordinal)
            .Replace("\n", "\\n", StringComparison.Ordinal);
    } // End EscapeValue after resolving its result or failure path.
} // End the fixture scope for V1PublicApiSurface.