using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

internal static class V1PublicApiSurface
{ // Keep scenario setup and checks for V1PublicApiSurface together.
    internal static string[] Capture(Assembly assembly)
    { // Prepare the local state needed to produce the result of Capture.
        var signatures = new List<string>();

        foreach (var type in assembly.GetExportedTypes().OrderBy(FormatType, StringComparer.Ordinal))
        { // Handle the current type from the input sequence.
            var typeName = FormatType(type);
            var kind =
                type.IsInterface ? "interface" : // Resolve kind using the condition that selects the appropriate value.
                type.IsEnum ? "enum" :
                typeof(MulticastDelegate).IsAssignableFrom(type.BaseType) ? "delegate" :
                type.IsValueType ? "struct" :
                "class";

            signatures.Add(
                "TYPE|" + typeName +
                "|kind=" + kind +
                "|base=" + (type.BaseType is null ? "" : FormatType(type.BaseType)));

            foreach (var implemented in type.GetInterfaces().OrderBy(FormatType, StringComparer.Ordinal))
            { // Handle the current implemented from the input sequence.
                signatures.Add("IMPLEMENTS|" + typeName + "|" + FormatType(implemented));
            } // Finish the current implemented before advancing the sequence.

            foreach (var constraint in FormatGenericConstraints(type.GetGenericArguments()))
            { // Handle the current constraint from the input sequence.
                signatures.Add("TYPECONSTRAINT|" + typeName + "|" + constraint);
            } // Finish the current constraint before advancing the sequence.

            var flags =
                BindingFlags.Public |
                BindingFlags.Instance |
                BindingFlags.Static |
                BindingFlags.DeclaredOnly;

            foreach (var constructor in type.GetConstructors(flags).OrderBy(FormatConstructor, StringComparer.Ordinal))
            { // Handle the current constructor from the input sequence.
                signatures.Add("CTOR|" + typeName + "|" + FormatConstructor(constructor));
            } // Finish the current constructor before advancing the sequence.

            foreach (var method in type.GetMethods(flags).OrderBy(FormatMethod, StringComparer.Ordinal))
            { // Handle the current method from the input sequence.
                if (method.IsSpecialName &&
                    (method.Name.StartsWith("get_", StringComparison.Ordinal) ||
                     method.Name.StartsWith("set_", StringComparison.Ordinal) ||
                     method.Name.StartsWith("add_", StringComparison.Ordinal) ||
                     method.Name.StartsWith("remove_", StringComparison.Ordinal)))
                {
                    continue; // Leave this entry out of the remaining work for the current pass.
                }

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
                {
                    signatures.Add("METHODVIRTUAL|" + typeName + "|" + methodKey);
                }

                if (method.IsAbstract)
                {
                    signatures.Add("METHODABSTRACT|" + typeName + "|" + methodKey);
                }

                foreach (var constraint in FormatGenericConstraints(method.GetGenericArguments()))
                { // Handle the current constraint from the input sequence.
                    signatures.Add("METHODCONSTRAINT|" + typeName + "|" + methodKey + "|" + constraint);
                } // Finish the current constraint before advancing the sequence.
            } // Finish the current method before advancing the sequence.

            foreach (var property in type.GetProperties(flags).OrderBy(FormatProperty, StringComparer.Ordinal))
            { // Handle the current property from the input sequence.
                var getter = property.GetMethod;
                var setter = property.SetMethod;

                if ((getter is null || !getter.IsPublic) &&
                    (setter is null || !setter.IsPublic))
                {
                    continue; // Leave this entry out of the remaining work for the current pass.
                }

                var propertyKey = FormatProperty(property);
                signatures.Add("PROPERTY|" + typeName + "|" + propertyKey);

                if (getter is not null && getter.IsPublic)
                {
                    signatures.Add("PROPERTYGET|" + typeName + "|" + propertyKey);
                }

                if (setter is not null && setter.IsPublic)
                {
                    signatures.Add("PROPERTYSET|" + typeName + "|" + propertyKey);
                }
            } // Finish the current property before advancing the sequence.

            foreach (var eventInfo in type.GetEvents(flags).OrderBy(e => e.Name, StringComparer.Ordinal))
            { // Handle the current eventInfo from the input sequence.
                var add = eventInfo.AddMethod;
                var remove = eventInfo.RemoveMethod;

                if ((add is null || !add.IsPublic) &&
                    (remove is null || !remove.IsPublic))
                {
                    continue; // Leave this entry out of the remaining work for the current pass.
                }

                signatures.Add(
                    "EVENT|" + typeName + "|" + eventInfo.Name + ":" +
                    FormatType(eventInfo.EventHandlerType!));
            } // Finish the current eventInfo before advancing the sequence.

            foreach (var field in type.GetFields(flags).OrderBy(f => f.Name, StringComparer.Ordinal))
            { // Handle the current field from the input sequence.
                var fieldKey = field.Name + ":" + FormatType(field.FieldType);
                signatures.Add("FIELD|" + typeName + "|" + fieldKey);
                signatures.Add(
                    (field.IsStatic ? "FIELDSTATIC|" : "FIELDINSTANCE|") +
                    typeName + "|" + fieldKey);

                if (field.IsLiteral)
                { // Keep the work that requires this condition separate from its alternative.
                    signatures.Add(
                        "FIELDCONST|" + typeName + "|" + fieldKey + "|" +
                        EscapeValue(field.GetRawConstantValue()));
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

        return signatures
            .Distinct(StringComparer.Ordinal)
            .OrderBy(value => value, StringComparer.Ordinal)
            .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.
    } // End Capture after resolving its result or failure path.

    private static string FormatConstructor(ConstructorInfo constructor)
    { // Prepare the local state needed to produce the result of FormatConstructor.
        return ".ctor(" +
            string.Join(",", constructor.GetParameters().Select(FormatParameter)) +
            ")";
    } // End FormatConstructor after resolving its result or failure path.

    private static string FormatMethod(MethodInfo method)
    { // Prepare the local state needed to produce the result of FormatMethod.
        var generic =
            method.IsGenericMethodDefinition // Resolve generic using the condition that selects the appropriate value.
                ? "<" + string.Join(",", method.GetGenericArguments().Select(argument => argument.Name)) + ">"
                : "";

        return method.Name +
            generic +
            "(" +
            string.Join(",", method.GetParameters().Select(FormatParameter)) +
            ")->" +
            FormatType(method.ReturnType);
    } // End FormatMethod after resolving its result or failure path.

    private static string FormatProperty(PropertyInfo property)
    { // Prepare the local state needed to produce the result of FormatProperty.
        var indexParameters = property.GetIndexParameters();
        var index =
            indexParameters.Length == 0 // Resolve index using the condition that selects the appropriate value.
                ? ""
                : "[" + string.Join(",", indexParameters.Select(FormatParameter)) + "]";

        return property.Name + index + ":" + FormatType(property.PropertyType);
    } // End FormatProperty after resolving its result or failure path.

    private static string FormatParameter(ParameterInfo parameter)
    { // Prepare the local state needed to produce the result of FormatParameter.
        var parameterType = parameter.ParameterType;
        var modifier = "";

        if (parameterType.IsByRef)
        {
            if (parameter.IsOut)
            { // Keep the work that requires this condition separate from its alternative.
                modifier = "out ";
            } // Finish the selected case before the common continuation.
            else if (parameter.IsIn)
            { // Keep the work that requires this condition separate from its alternative.
                modifier = "in ";
            } // Finish the selected case before the common continuation.
            else // Select the alternative path when the preceding guard does not hold.
            { // Handle the complementary case after the preceding condition failed.
                modifier = "ref ";
            } // Finish the alternative path before continuing.

            parameterType = parameterType.GetElementType()!;
        }

        var optional =
            parameter.IsOptional // Resolve optional using the condition that selects the appropriate value.
                ? "=optional:" + EscapeValue(parameter.DefaultValue)
                : "";

        return modifier +
            FormatType(parameterType) +
            " " +
            parameter.Name +
            optional;
    } // End FormatParameter after resolving its result or failure path.

    private static IEnumerable<string> FormatGenericConstraints(IEnumerable<Type> parameters)
    { // Prepare the local state needed to produce the result of FormatGenericConstraints.
        foreach (var parameter in parameters.Where(value => value.IsGenericParameter))
        { // Handle the current parameter from the input sequence.
            var parts = new List<string>();
            var attributes =
                parameter.GenericParameterAttributes &
                GenericParameterAttributes.SpecialConstraintMask;

            if ((attributes & GenericParameterAttributes.ReferenceTypeConstraint) != 0)
            {
                parts.Add("class");
            }

            if ((attributes & GenericParameterAttributes.NotNullableValueTypeConstraint) != 0)
            {
                parts.Add("struct");
            }

            foreach (var constraint in parameter.GetGenericParameterConstraints().OrderBy(FormatType, StringComparer.Ordinal))
            { // Handle the current constraint from the input sequence.
                parts.Add(FormatType(constraint));
            } // Finish the current constraint before advancing the sequence.

            if ((attributes & GenericParameterAttributes.DefaultConstructorConstraint) != 0)
            {
                parts.Add("new()");
            }

            yield return parameter.Name + ":" + string.Join(",", parts);
        } // Finish the current parameter before advancing the sequence.
    } // End FormatGenericConstraints after resolving its result or failure path.

    private static string FormatType(Type type)
    { // Prepare the local state needed to produce the result of FormatType.
        if (type.IsByRef)
        {
            return FormatType(type.GetElementType()!) + "&";
        }

        if (type.IsPointer)
        {
            return FormatType(type.GetElementType()!) + "*";
        }

        if (type.IsArray)
        {
            return FormatType(type.GetElementType()!) +
                "[" + new string(',', type.GetArrayRank() - 1) + "]";
        }

        if (type.IsGenericParameter)
        {
            return "!" + type.Name;
        }

        if (type.IsGenericType)
        {
            var definition =
                type.IsGenericTypeDefinition // Resolve definition using the condition that selects the appropriate value.
                    ? type
                    : type.GetGenericTypeDefinition();

            var name =
                (definition.FullName ?? definition.Name).Replace('+', '.');

            return name +
                "<" +
                string.Join(",", type.GetGenericArguments().Select(FormatType)) +
                ">";
        }

        return (type.FullName ?? type.Name).Replace('+', '.');
    } // End FormatType after resolving its result or failure path.

    private static string EscapeValue(object? value)
    { // Prepare the local state needed to produce the result of EscapeValue.
        if (value is null)
        { // Handle the path where no optional value is available.
            return "null";
        } // Keep the missing-value handling separate from the common path.

        var text =
            Convert.ToString(value, CultureInfo.InvariantCulture) ??
            "";

        return text
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("|", "\\|", StringComparison.Ordinal)
            .Replace("\r", "\\r", StringComparison.Ordinal)
            .Replace("\n", "\\n", StringComparison.Ordinal);
    } // End EscapeValue after resolving its result or failure path.
} // End the fixture scope for V1PublicApiSurface.