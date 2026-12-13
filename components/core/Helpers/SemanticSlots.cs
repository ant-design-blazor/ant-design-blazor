using System.Collections.Generic;

namespace AntDesign;

/// <summary>Combines semantic overrides with existing markup and delegates dotted keys to child components.</summary>
internal static class SemanticSlots
{
    internal static string Class(IReadOnlyDictionary<string, string> slots, string name, string initial = null)
        => Merge(slots, name, initial, " ");

    internal static string Style(IReadOnlyDictionary<string, string> slots, string name, string initial = null)
        => Merge(slots, name, initial, ";");

    // Choice groups address their children's root, icon and label as item, itemIcon and itemLabel.
    internal static string ChoiceClass(IReadOnlyDictionary<string, string> group, IReadOnlyDictionary<string, string> item,
        string slot, string initial)
        => Class(item, slot, Class(group, ChoiceSlot(slot), initial));

    internal static string ChoiceStyle(IReadOnlyDictionary<string, string> group, IReadOnlyDictionary<string, string> item,
        string slot, string inline)
    {
        var style = Style(item, slot, Style(group, ChoiceSlot(slot)));
        if (string.IsNullOrWhiteSpace(inline)) return style;
        return string.IsNullOrWhiteSpace(style) ? inline : $"{style.TrimEnd(';')}; {inline}";
    }

    private static string ChoiceSlot(string slot) => slot switch
    {
        "icon" => "itemIcon",
        "label" => "itemLabel",
        _ => "item"
    };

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
