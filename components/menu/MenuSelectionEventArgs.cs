using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Components.Web;

namespace AntDesign
{
    /// <summary>Menu click and selection details, captured before invoking event handlers.</summary>
    public sealed class MenuSelectionEventArgs
    {
        public MenuItem Item { get; }
        public string Key => KeyPath[0];
        /// <summary>Clicked key followed by its parent submenu keys, innermost first.</summary>
        public IReadOnlyList<string> KeyPath { get; }
        public IReadOnlyList<string> SelectedKeys { get; }
        public MouseEventArgs DomEvent { get; }

        internal MenuSelectionEventArgs(MenuItem item, string[] selectedKeys, MouseEventArgs domEvent)
        {
            Item = item;
            var path = new List<string> { item.Key };
            for (var parent = item.ParentMenu; parent != null; parent = parent.Parent)
                if (!parent.IsOverflowIndicator) path.Add(parent.Key);
            KeyPath = path.AsReadOnly();
            SelectedKeys = Array.AsReadOnly(selectedKeys);
            DomEvent = domEvent;
        }
    }
}
