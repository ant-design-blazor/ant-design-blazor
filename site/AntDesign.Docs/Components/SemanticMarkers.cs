using System.Collections.Generic;
using System.Linq;
using AntDesign.Docs.Services;

namespace AntDesign.Docs.Components;

internal sealed class SemanticMarkers(string component)
{
    internal IReadOnlyList<SemanticDomNode> Nodes(string? language, params string[] slots)
    {
        var nodes = SemanticDomCatalog.Get(component, language).ToDictionary(node => node.Name);
        return slots.Select(name => nodes[name]).ToArray();
    }

    internal Dictionary<string, string> Classes { get; } = SemanticDomCatalog.Get(component)
        .ToDictionary(node => node.Name, node => "semantic-mark-" + node.Name.Replace('.', '-'));

    internal Dictionary<string, string> Styles { get; } = SemanticDomCatalog.Get(component)
        .ToDictionary(node => node.Name, node => "--semantic-mark-" + node.Name.Replace('.', '-') + ":1"
            + (node.Name is "popup" or "popup.root" ? ";z-index:1" : ""));
}
