using System.Collections;
using System.Reflection;

namespace Hostpanel.Sdk.Tests.Diagnostics;

/// <summary>
/// Builds a sample of any SDK record from its widest public constructor and then sets every init property the constructor
/// does not take, so a guard test can print every record without a hand kept list of them: a record or a member added later
/// is sampled the day it is declared. Text values carry a marker, so the printed form shows which values were masked.
/// </summary>
internal static class RecordSamples
{
    /// <summary>The deepest nesting of records inside records the builder follows before it gives up.</summary>
    private const int MaxDepth = 6;

    /// <summary>The marker that starts every text value the builder invents.</summary>
    internal const string Marker = "sample-value";

    /// <summary>Valid samples of the records that only a validating factory builds.</summary>
    private static readonly Dictionary<Type, Func<object>> FactorySamples = new()
    {
        [typeof(Hostpanel.Sdk.Plugins.Registrar.RegistrarPhone)] = () => Hostpanel.Sdk.Plugins.Registrar.RegistrarPhone.Create(374, "10123456"),
    };

    /// <summary>Builds a sample of the record.</summary>
    /// <param name="type">The record type.</param>
    /// <returns>An instance whose text members, constructor parameters and init properties alike, are <c>sample-value-</c> followed by the member's name.</returns>
    internal static object Create(Type type)
    {
        return Create(type, 0);
    }

    /// <summary>Builds a sample of the record at a nesting depth.</summary>
    /// <param name="type">The record type.</param>
    /// <param name="depth">How many records enclose this one.</param>
    /// <returns>The instance.</returns>
    private static object Create(Type type, int depth)
    {
        if (depth > MaxDepth)
        {
            throw new NotSupportedException($"{type.Name} nests records deeper than {MaxDepth}.");
        }

        var constructor = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance)
            .OrderByDescending(candidate => candidate.GetParameters().Length)
            .FirstOrDefault();
        if (constructor is null)
        {
            // A value record built only through a validating factory has no public constructor to sample, and invented
            // text would not pass its validation, so it is built from a valid sample of its own.
            return FactorySamples.TryGetValue(type, out var factory)
                ? factory()
                : throw new NotSupportedException($"{type.Name} has no public constructor; add a sample to {nameof(FactorySamples)}.");
        }

        var parameters = constructor.GetParameters();
        var arguments = parameters.Select(parameter => ValueFor(parameter.ParameterType, parameter.Name!, depth)).ToArray();
        var sample = constructor.Invoke(arguments);

        // Init properties are not constructor parameters, so left alone they stay at their default (null) and a secret one
        // would print as "null" instead of the mask. Positional properties are already set by the constructor.
        var initialized = parameters.Select(parameter => parameter.Name!).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (property.SetMethod is { IsPublic: true } && property.GetIndexParameters().Length == 0 && !initialized.Contains(property.Name))
            {
                property.SetValue(sample, ValueFor(property.PropertyType, property.Name, depth));
            }
        }

        return sample;
    }

    /// <summary>Invents the value of one constructor parameter or init property.</summary>
    /// <param name="memberType">The type of the parameter or property.</param>
    /// <param name="name">Its name, which a text value carries after the marker.</param>
    /// <param name="depth">How many records enclose the one being built.</param>
    /// <returns>A value the type accepts.</returns>
    private static object? ValueFor(Type memberType, string name, int depth)
    {
        var type = Nullable.GetUnderlyingType(memberType) ?? memberType;
        if (type == typeof(string))
        {
            return $"{Marker}-{name}";
        }

        if (type.IsEnum)
        {
            return Enum.GetValues(type).GetValue(0);
        }

        if (type == typeof(Guid))
        {
            return Guid.NewGuid();
        }

        if (type == typeof(DateTimeOffset))
        {
            return DateTimeOffset.UnixEpoch;
        }

        if (type == typeof(Uri))
        {
            return new Uri($"https://example.com/{Marker}-{name}");
        }

        if (type.IsValueType)
        {
            return Activator.CreateInstance(type);
        }

        if (type.IsArray)
        {
            return Array.CreateInstance(type.GetElementType()!, 0);
        }

        if (type.IsGenericType && typeof(IEnumerable).IsAssignableFrom(type))
        {
            return CreateEmptyCollection(type);
        }

        return Create(type, depth + 1);
    }

    /// <summary>Builds an empty list or dictionary for a read only collection parameter.</summary>
    /// <param name="type">The collection type, such as <c>IReadOnlyList&lt;T&gt;</c>.</param>
    /// <returns>An empty collection that implements it.</returns>
    private static object CreateEmptyCollection(Type type)
    {
        var arguments = type.GetGenericArguments();
        return arguments.Length == 1
            ? Array.CreateInstance(arguments[0], 0)
            : Activator.CreateInstance(typeof(Dictionary<,>).MakeGenericType(arguments))!;
    }
}
