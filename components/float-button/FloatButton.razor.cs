// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace AntDesign;

/**
<summary>
<para>A button that floats at the top of the page.</para>

<h2>When To Use</h2>

<list type="bullet">
    <item>For global functionality on the site.</item>
    <item>Buttons that can be seen wherever you browse.</item>
</list>
</summary>
*/
[Documentation(DocumentationCategory.Components, DocumentationType.General, "https://mdn.alipayobjects.com/huamei_7uahnr/afts/img/A*tXAoQqyr-ioAAAAAAAAAAAAADrJ8AQ/original", Columns = 2, Title = "FloatButton", SubTitle = "悬浮按钮")]
public partial class FloatButton : AntDomComponentBase
{
    private const string Prefix = "ant-float-btn";

    [CascadingParameter]
    internal FloatButtonGroup.ButtonContext Context { get; set; }

    private FloatButtonGroup Group => Context?.Group;
    private bool IsTrigger => Context?.IsTrigger == true;

    /// <summary>Additional class on the floating button.</summary>
    [Parameter]
    public string RootClassName { get; set; }

    /// <summary>
    /// Set the icon component of button
    /// </summary>
    [Parameter]
    public string Icon { get; set; }

    /// <summary>
    /// Set the icon component of button using a RenderFragment.
    /// </summary>
    [Parameter]
    public RenderFragment IconTemplate { get; set; }

    /// <summary>
    /// Please use `Content` instead.
    /// </summary>
    [Obsolete("Please use Content instead.")]
    [Parameter]
    public string Description { get; set; }

    /// <summary>
    /// Text and other
    /// </summary>
    [Parameter]
    public string Content { get; set; }

    /// <summary>
    /// The text shown in the tooltip
    /// </summary>
    [Parameter]
    public string Tooltip { get; set; }

    /// <summary>
    /// Setting button type
    /// </summary>
    /// <default value="default" />
    [Parameter]
    public FloatButtonType Type { get; set; } = FloatButtonType.Default;

    /// <summary>
    /// Setting button shape
    /// </summary>
    /// <default value="circle" />
    [Parameter]
    public FloatButtonShape Shape { get; set; } = FloatButtonShape.Circle;

    /// <summary>
    /// Set the handler to handle `click` event
    /// </summary>
    [Parameter]
    public EventCallback<MouseEventArgs> OnClick { get; set; }

    /// <summary>
    /// The target of hyperlink
    /// </summary>
    [Parameter]
    public string Href { get; set; }

    /// <summary>
    /// Specifies where to display the linked URL
    /// </summary>
    [Parameter]
    public string Target { get; set; }

    /// <summary>
    /// Attach Badge to FloatButton. `status` and other props related are not supported.
    /// </summary>
    [Parameter]
    public FloatButtonBadge Badge { get; set; }

    /// <summary>
    /// Whether the button is disabled
    /// </summary>
    [Parameter]
    public bool Disabled { get; set; }

    /**
     * @since 5.21.0
     * @default button
     */
    /// <summary>
    /// Set the original html `type` of `button`, see: https://developer.mozilla.org/en-US/docs/Web/HTML/Element/button#type
    /// </summary>
    [Parameter]
    public string HtmlType { get; set; } = "button";

    /// <summary>
    /// Set the value of the aria-label attribute
    /// </summary>
    [Parameter]
    public string AriaLabel { get; set; }

    /// <summary>
    /// Content of the button.
    /// </summary>
    [Parameter]
    public RenderFragment ChildContent { get; set; }

    /// <summary>
    /// The placement of the tooltip.
    /// </summary>
    [Parameter]
    public Placement TooltipPlacement { get; set; } = Placement.Top;

    /// <summary>Semantic class names for the root, icon, and content elements.</summary>
    [Parameter]
    public IDictionary<string, string> ClassNames { get; set; }

    /// <summary>Semantic inline styles for the root, icon, and content elements.</summary>
    [Parameter]
    public IDictionary<string, string> Styles { get; set; }

    internal bool IsIndividual => IsTrigger || Group == null || Group.IsIndividual;

    internal string PrefixCls => Prefix;

    private string GroupSlot(string name) => name switch
    {
        "root" => IsTrigger ? "trigger" : "item",
        "icon" => IsTrigger ? "triggerIcon" : "itemIcon",
        "content" => IsTrigger ? "triggerContent" : "itemContent",
        _ => name
    };

    private static string Merge(string initial, string value, string separator)
        => string.IsNullOrWhiteSpace(initial) ? value : string.IsNullOrWhiteSpace(value) ? initial : initial + separator + value;

    internal string GetElementClass(string baseClass, string name)
    {
        var inherited = Group?.GetSemanticClass(GroupSlot(name));
        return Merge(Merge(baseClass, inherited, " "), ClassNames != null && ClassNames.TryGetValue(name, out var value) ? value : null, " ");
    }

    internal string GetSemanticStyle(string name)
        => Merge(Group?.GetSemanticStyle(GroupSlot(name)), Styles != null && Styles.TryGetValue(name, out var value) ? value : null, ";");

    internal bool HasContent => ChildContent != null || !string.IsNullOrWhiteSpace(Content ?? Description);

    protected override void OnInitialized()
    {
        base.OnInitialized();
        SetClass();
    }

    private void SetClass()
    {
        ClassMapper
            .Add("ant-btn")
            .Add("ant-btn-lg")
            .Add(Prefix)
            .Get(() => RootClassName)
            .Get(() => Type == FloatButtonType.Primary ? "ant-btn-primary ant-btn-color-primary ant-btn-variant-solid" : "ant-btn-default ant-btn-color-default ant-btn-variant-outlined")
            .Get(() => $"{Prefix}-{Type.ToString().ToLowerInvariant()}")
            .Get(() => $"{Prefix}-{(Group?.Shape ?? Shape).ToString().ToLowerInvariant()}")
            .If($"{Prefix}-individual", () => IsIndividual)
            .If($"{Prefix}-icon-only", () => !HasContent)
            .If($"{Prefix}-disabled", () => Disabled)
            .If($"{Prefix}-rtl", () => RTL);
    }

    private async Task OnClickHandler(MouseEventArgs args)
    {
        if (Disabled)
            return;

        if (OnClick.HasDelegate)
            await OnClick.InvokeAsync(args);
    }
}
