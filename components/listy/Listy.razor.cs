// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AntDesign.Core.Documentation;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using OneOf;

namespace AntDesign
{
    /// <summary>A high-performance list that supports grouping and virtual rendering.</summary>
    [Documentation(DocumentationCategory.Components, DocumentationType.DataDisplay, "https://gw.alipayobjects.com/zos/alicdn/5FrZKStG_/List.svg", Columns = 1, Title = "Listy", SubTitle = "高性能列表")]
    public partial class Listy<TItem> : AntDomComponentBase
    {
        /// <summary>Data source of the list.</summary>
        [Parameter, PublicApi("6.6.0")]
        public IReadOnlyList<TItem> Items { get; set; }

        [Parameter] public IEnumerable<TItem> DataSource { get; set; }
        [Parameter] public RenderFragment<TItem> ItemTemplate { get; set; }
        [Parameter] public RenderFragment<string> GroupHeaderTemplate { get; set; }
        [Parameter] public Func<TItem, string> GroupBy { get; set; }
        [Parameter] public int ItemHeight { get; set; } = 32;
        [Parameter] public RenderFragment ChildContent { get; set; }

        /// <summary>Renders a single row.</summary>
        [Parameter, PublicApi("6.6.0")]
        public RenderFragment<TItem> ItemRender { get; set; }

        /// <summary>Height of the scroll container, in pixels.</summary>
        [Parameter, PublicApi("6.6.0")]
        public int Height { get; set; }

        /// <summary>Whether to render only rows near the visible viewport. Requires <see cref="Height"/>.</summary>
        [Parameter, PublicApi("6.6.0")]
        public bool Virtual { get; set; }

        /// <summary>Grouping configuration for the items.</summary>
        [Parameter, PublicApi("6.6.0")]
        public ListyGroupOptions<TItem> Group { get; set; }

        /// <summary>Whether group headings stick to the top while scrolling.</summary>
        [Parameter, PublicApi("6.6.0")]
        public bool Sticky { get; set; }

        /// <summary>Horizontal content width, in pixels. Requires virtual rendering to match React Listy behavior.</summary>
        [Parameter, PublicApi("6.7.0")]
        public int ScrollWidth { get; set; }

        /// <summary>Whether rows receive a hover background.</summary>
        [Parameter, PublicApi("6.7.0")]
        public bool RowHoverable { get; set; } = true;

        /// <summary>Gets the unique key for an item. Defaults to its zero-based index.</summary>
        [Parameter, PublicApi("6.6.0")]
        public Func<TItem, object> RowKey { get; set; }

        /// <summary>Callback invoked for native scroll events.</summary>
        [Parameter, PublicApi("6.6.0")]
        public EventCallback<ListyScrollEventArgs> OnScroll { get; set; }

        /// <summary>Customize classes on Listy semantic DOM nodes with a map or callback.</summary>
        [Parameter, PublicApi("6.6.0")]
        public OneOf<Dictionary<string, string>, Func<ListySemanticContext<TItem>, Dictionary<string, string>>> ClassNames { get; set; }

        /// <summary>Customize styles on Listy semantic DOM nodes with a map or callback.</summary>
        [Parameter, PublicApi("6.6.0")]
        public OneOf<Dictionary<string, Dictionary<string, string>>, Func<ListySemanticContext<TItem>, Dictionary<string, Dictionary<string, string>>>> Styles { get; set; }

        /// <summary>Custom class for the root node.</summary>
        [Parameter, PublicApi("6.6.0")]
        public string RootClassName { get; set; }

        private List<ListyRow> _rows;
        private List<ListyGroup> _groups;
        private Dictionary<string, string> _classes;
        private Dictionary<string, string> _styles;
        private bool UseVirtual => Virtual && Height > 0;

        private string RootClass => JoinClasses("ant-listy ant-listy-css-var", RTL ? "ant-listy-rtl" : null,
            RowHoverable ? "ant-listy-hoverable" : "ant-listy-no-hover", RootClassName, SemanticClass("root"), Class);

        private string RootStyle => GetComponentStyle("Listy", "overflow-anchor:none;"
            + (Height > 0 ? $"max-height:{Height}px;overflow-y:auto;" : "")
            + (UseVirtual && ScrollWidth > 0 ? $"--ant-listy-scroll-width:{ScrollWidth}px;overflow-x:auto;" : "")
            + (string.IsNullOrWhiteSpace(Style) ? "" : Style + ";") + SemanticStyle("root"));

        protected override void OnParametersSet()
        {
            base.OnParametersSet();
            _classes = ClassNames.Match(map => map, callback => callback?.Invoke(new ListySemanticContext<TItem>(this)));
            _styles = Styles.Match(map => map, callback => callback?.Invoke(new ListySemanticContext<TItem>(this)))
                ?.ToDictionary(pair => pair.Key, pair => FormatStyle(pair.Value));
            var indexed = (Items ?? DataSource ?? Enumerable.Empty<TItem>())
                .Select((item, index) => new ListyRow(item, RowKey?.Invoke(item) ?? index));
            _groups = null;
            if (Group?.KeySelector == null && GroupBy == null)
            {
                _rows = indexed.ToList();
                return;
            }

            _groups = indexed.GroupBy(row => Group?.KeySelector != null ? Group.KeySelector(row.Item) : GroupBy(row.Item))
                .Select(group => new ListyGroup(group.Key, group.ToList())).ToList();
            _rows = new List<ListyRow>();
            if (UseVirtual)
            {
                foreach (var group in _groups)
                {
                    _rows.Add(new ListyRow(default, group.Key, group));
                    _rows.AddRange(group.Rows);
                }
            }
        }

        private sealed record ListyRow(TItem Item, object Key, ListyGroup Header = null);
        private sealed record ListyGroup(object Key, List<ListyRow> Rows);

        private string SemanticClass(string slot) => _classes?.TryGetValue(slot, out var value) == true ? value : null;
        private string SemanticStyle(string slot) => _styles?.TryGetValue(slot, out var value) == true ? value : null;

        private static string FormatStyle(Dictionary<string, string> declarations)
        {
            if (declarations == null || declarations.Count == 0) return null;
            var result = new StringBuilder();
            foreach (var declaration in declarations)
            {
                if (string.IsNullOrWhiteSpace(declaration.Value)) continue;
                if (result.Length > 0) result.Append(' ');
                result.Append(ToCssPropertyName(declaration.Key)).Append(": ")
                    .Append(declaration.Value.Trim().TrimEnd(';')).Append(';');
            }
            return result.Length == 0 ? null : result.ToString();
        }

        private static string ToCssPropertyName(string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName) || propertyName.StartsWith("--", StringComparison.Ordinal)) return propertyName;
            var result = new StringBuilder(propertyName.Length + 4);
            foreach (var character in propertyName)
            {
                if (char.IsUpper(character)) result.Append('-').Append(char.ToLowerInvariant(character));
                else result.Append(character);
            }
            return result.ToString();
        }

        private static string JoinClasses(params string[] values)
            => string.Join(" ", values.Where(value => !string.IsNullOrWhiteSpace(value)));

        private async Task HandleScrollAsync()
        {
            if (!OnScroll.HasDelegate) return;
            var metrics = await Js.InvokeAsync<ListyScrollEventArgs>("AntDesign.interop.listyHelper.getScrollMetrics", Ref);
            await OnScroll.InvokeAsync(metrics);
        }

        /// <summary>Scrolls the list to a pixel position, item key, or group key.</summary>
        public ValueTask ScrollToAsync(ListyScrollToConfig config)
            => Js.InvokeVoidAsync("AntDesign.interop.listyHelper.scrollTo", Ref, config);
    }
}
