using System.Collections.Generic;

namespace AntDesign;

/// <summary>Combines semantic overrides with existing markup and delegates dotted keys to child components.</summary>
internal static class SemanticSlots
{
    internal static string Class(IReadOnlyDictionary<string, string> slots, string name, string initial = null)
        => Merge(slots, name, initial, " ");

    internal static string Style(IReadOnlyDictionary<string, string> slots, string name, string initial = null)
        => Merge(slots, name, initial, ";");

    private static string Merge(IReadOnlyDictionary<string, string> slots, string name, string initial, string separator)
    {
        if (slots == null || !slots.TryGetValue(name, out var value) || string.IsNullOrWhiteSpace(value))
            return initial;
        return string.IsNullOrWhiteSpace(initial) ? value : initial + separator + value;
    }

    internal static IReadOnlyDictionary<string, string> Child(IReadOnlyDictionary<string, string> slots, string prefix)
    {
        Dictionary<string, string> child = null;
        if (slots != null)
        {
            foreach (var pair in slots)
            {
                if (pair.Key.StartsWith(prefix, System.StringComparison.Ordinal) && pair.Key.Length > prefix.Length)
                    (child ??= new())[pair.Key.Substring(prefix.Length)] = pair.Value;
            }
        }
        return child;
    }
}
