using System.Collections.Generic;
using System.Linq;
using AntDesign.Docs.Services;

namespace AntDesign.Docs.Components;

internal sealed class SemanticMarkers(string component)
{
    internal IReadOnlyDictionary<string, string> Classes { get; } = SemanticDomCatalog.Get(component)
        .ToDictionary(node => node.Name, node => "semantic-mark-" + node.Name.Replace('.', '-'));

    internal IReadOnlyDictionary<string, string> Styles { get; } = SemanticDomCatalog.Get(component)
        .ToDictionary(node => node.Name, node => "--semantic-mark-" + node.Name.Replace('.', '-') + ":1"
            + (node.Name is "popup" or "popup.root" ? ";z-index:1" : ""));
}
