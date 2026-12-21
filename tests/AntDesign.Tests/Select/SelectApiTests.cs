using System;
using AntDesign.JsInterop;
using AntDesign.Core.JsInterop.Modules.Components;
using AntDesign;
using Bunit;
using System.Linq;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Xunit;

namespace AntDesign.Tests.Select;

public class SelectApiTests : AntDesignTestBase
{
    public SelectApiTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        JSInterop.SetupVoid(JSInteropConstants.SetDomAttribute, _ => true).SetVoidResult();
        JSInterop.SetupVoid(JSInteropConstants.AddPreventKeys, _ => true).SetVoidResult();
        JSInterop.SetupVoid(JSInteropConstants.AddPreventEnterOnOverlayVisible, _ => true).SetVoidResult();
        JSInterop.SetupVoid(JSInteropConstants.SelectHelper.ScrollToIndex, _ => true).SetVoidResult();
        JSInterop.Setup<DomRect>(JSInteropConstants.GetBoundingClientRect, _ => true).SetResult(new DomRect { Width = 120 });
        JSInterop.Setup<HtmlElement>(JSInteropConstants.GetDomInfo, _ => true).SetResult(new HtmlElement());
        JSInterop.Setup<OverlayPosition>(JSInteropConstants.OverlayComponentHelper.AddOverlayToContainer, _ => true)
            .SetResult(new OverlayPosition { Placement = Placement.BottomLeft, ZIndex = 5000 });
    }

    [Fact]
    public void ConfigProvider_render_empty_supplies_select_empty_content()
    {
        var componentNames = new System.Collections.Generic.List<string>();
        var provider = RenderComponent<ConfigProvider>(parameters => parameters
            .Add(config => config.RenderEmpty, componentName =>
            {
                componentNames.Add(componentName);
                return builder => builder.AddContent(0, $"No {componentName} options");
            })
            .AddChildContent<AntDesign.Select<string, string>>(select => select
                .Add(component => component.DefaultOpen, true)
                .Add(component => component.DataSource, Array.Empty<string>())));

        Assert.Contains("No Select options", provider.Markup);
        Assert.Contains("Select", componentNames);
    }

    [Fact]
    public void ConfigProvider_popup_overflow_sets_select_boundary_and_component_value_wins()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var inherited = RenderComponent<ConfigProvider>(parameters => parameters
            .Add(config => config.PopupOverflow, "scroll")
            .AddChildContent<AntDesign.Select<string, string>>(select => select
                .Add(component => component.DefaultOpen, true)
                .Add(component => component.DataSource, new[] { "option" })));

        Assert.Equal(TriggerBoundaryAdjustMode.InScroll,
            inherited.FindComponent<AntDesign.Internal.OverlayTrigger>().Instance.BoundaryAdjustMode);

        var local = RenderComponent<ConfigProvider>(parameters => parameters
            .Add(config => config.PopupOverflow, "scroll")
            .AddChildContent<AntDesign.Select<string, string>>(select => select
                .Add(component => component.DefaultOpen, true)
                .Add(component => component.BoundaryAdjustMode, TriggerBoundaryAdjustMode.InView)
                .Add(component => component.DataSource, new[] { "option" })));

        Assert.Equal(TriggerBoundaryAdjustMode.InView,
            local.FindComponent<AntDesign.Internal.OverlayTrigger>().Instance.BoundaryAdjustMode);

        var nested = RenderComponent<ConfigProvider>(parameters => parameters
            .Add(config => config.PopupOverflow, "scroll")
            .AddChildContent<ConfigProvider>(inner => inner
                .AddChildContent<AntDesign.Select<string, string>>(select => select
                    .Add(component => component.DefaultOpen, true)
                    .Add(component => component.DataSource, new[] { "option" }))));

        Assert.Equal(TriggerBoundaryAdjustMode.InScroll,
            nested.FindComponent<AntDesign.Internal.OverlayTrigger>().Instance.BoundaryAdjustMode);
    }

    [Fact]
    public void ConfigProvider_render_empty_supplies_tree_select_empty_content()
    {
        var provider = RenderComponent<ConfigProvider>(parameters => parameters
            .Add(config => config.RenderEmpty, componentName => builder => builder.AddContent(0, $"No {componentName} entries"))
            .AddChildContent<AntDesign.TreeSelect<string, string>>(treeSelect => treeSelect
                .Add(component => component.DefaultOpen, true)
                .Add(component => component.DataSource, Array.Empty<string>())));

        Assert.Contains("No TreeSelect entries", provider.Markup);
    }

    [Fact]
    public void ConfigProvider_render_empty_supplies_table_and_transfer_empty_content()
    {
        var tableProvider = RenderComponent<ConfigProvider>(parameters => parameters
            .Add(config => config.RenderEmpty, componentName => builder => builder.AddContent(0, $"No {componentName} entries"))
            .AddChildContent<AntDesign.Table<int>>(table => table
                .Add(component => component.DataSource, Array.Empty<int>())));
        var transferProvider = RenderComponent<ConfigProvider>(parameters => parameters
            .Add(config => config.RenderEmpty, componentName => builder => builder.AddContent(0, $"No {componentName} entries"))
            .AddChildContent<AntDesign.Transfer>(transfer => transfer
                .Add(component => component.DataSource, Array.Empty<TransferItem>())));

        Assert.Contains("No Table entries", tableProvider.Markup);
        Assert.Contains("No Transfer entries", transferProvider.Markup);
    }

    [Fact]
    public void ConfigProvider_get_popup_container_cascades_to_overlays_and_local_value_wins()
    {
        var providerContainer = new ElementReference("provider-popup-container");
        var localContainer = new ElementReference("local-popup-container");
        Func<ElementReference, ElementReference> providerCallback = _ => providerContainer;
        Func<ElementReference, ElementReference> localCallback = _ => localContainer;

        var inherited = RenderComponent<ConfigProvider>(parameters => parameters
            .Add(config => config.GetPopupContainer, providerCallback)
            .AddChildContent<AntDesign.Select<string, string>>(select => select
                .Add(component => component.DefaultOpen, true)
                .Add(component => component.DataSource, new[] { "one" })));
        var inheritedOverlay = inherited.FindComponent<AntDesign.Internal.OverlayTrigger>().Instance;

        Assert.Same(providerCallback, inheritedOverlay.EffectiveGetPopupContainer);
        Assert.Equal(providerContainer.Id, ((ElementReference)inheritedOverlay.EffectivePopupContainer).Id);

        var overridden = RenderComponent<ConfigProvider>(parameters => parameters
            .Add(config => config.GetPopupContainer, providerCallback)
            .AddChildContent<AntDesign.Select<string, string>>(select => select
                .Add(component => component.DefaultOpen, true)
                .Add(component => component.DataSource, new[] { "one" })
                .Add(component => component.GetPopupContainer, localCallback)));
        var overriddenOverlay = overridden.FindComponent<AntDesign.Internal.OverlayTrigger>().Instance;

        Assert.Same(localCallback, overriddenOverlay.EffectiveGetPopupContainer);
        Assert.Equal(localContainer.Id, ((ElementReference)overriddenOverlay.EffectivePopupContainer).Id);
    }

    [Fact]
    public void Select_forwards_search_input_attributes_and_root_mouse_events()
    {
        var mouseDownCount = 0;
        var clickCount = 0;
        var component = RenderComponent<AntDesign.Select<string, string>>(parameters => parameters
            .Add(select => select.TabIndex, 3)
            .Add(select => select.MaxLength, 12)
            .Add(select => select.OnMouseDown, EventCallback.Factory.Create<MouseEventArgs>(this, _ => mouseDownCount++))
            .Add(select => select.OnClick, EventCallback.Factory.Create<MouseEventArgs>(this, _ => clickCount++)));

        var input = component.Find(".ant-select input");
        Assert.Equal("3", input.GetAttribute("tabindex"));
        Assert.Equal("12", input.GetAttribute("maxlength"));

        component.Find(".ant-select").TriggerEvent("onmousedown", new MouseEventArgs());
        component.Find(".ant-select").TriggerEvent("onclick", new MouseEventArgs());
        Assert.Equal(1, mouseDownCount);
        Assert.Equal(1, clickCount);
    }

    [Fact]
    public void Cascader_autofocus_targets_the_custom_trigger_content()
    {
        var cut = RenderComponent<AntDesign.Cascader>(parameters => parameters
            .Add(cascader => cascader.AutoFocus, true)
            .AddChildContent(builder =>
            {
                builder.OpenElement(0, "button");
                builder.AddContent(1, "Custom trigger");
                builder.CloseElement();
            }));

        Assert.Contains("Custom trigger", cut.Markup);
        Assert.Contains(JSInterop.Invocations, call => call.Identifier == JSInteropConstants.FocusFirstFocusable);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("focus")]
    [InlineData("click,focus")]
    public void Show_action_configures_dropdown_open_triggers(string actions)
    {
        var component = actions == null
            ? RenderComponent<AntDesign.Select<string, string>>()
            : RenderComponent<AntDesign.Select<string, string>>(parameters => parameters
                .Add(select => select.ShowAction, actions.Split(',')));
        var trigger = component.FindComponent<AntDesign.Internal.OverlayTrigger>().Instance;
        var expected = actions switch
        {
            "focus" => new[] { Trigger.Focus },
            "click,focus" => new[] { Trigger.Click, Trigger.Focus },
            _ => new[] { Trigger.Click }
        };
        Assert.Equal(expected, trigger.Trigger);
        Assert.Equal(expected.Contains(Trigger.Click), trigger.ImmediateOpenOnPointerDown);
    }

    [Fact]
    public void React_v67_autocomplete_and_suffix_parameters_are_rendered()
    {
        RenderFragment suffix = builder =>
        {
            builder.OpenElement(0, "span");
            builder.AddAttribute(1, "class", "custom-select-suffix");
            builder.AddContent(2, "custom");
            builder.CloseElement();
        };

        var component = RenderComponent<AntDesign.Select<string, string>>(parameters => parameters
            .Add(select => select.AutoComplete, "email")
            .Add(select => select.Suffix, suffix));

        Assert.Equal("email", component.Find(".ant-select input").GetAttribute("autocomplete"));
        Assert.Equal("custom", component.Find(".ant-select-suffix .custom-select-suffix").TextContent);
    }

    [Fact]
    public void Default_active_first_option_highlights_without_selecting()
    {
        var options = new[] { "jack", "lucy" };
        var component = RenderComponent<AntDesign.Select<string, string>>(parameters => parameters
            .Add(select => select.DataSource, options)
            .Add(select => select.ItemValue, item => item)
            .Add(select => select.ItemLabel, item => item)
            .Add(select => select.DefaultActiveFirstOption, true));

        Assert.Equal(string.Empty, component.Find(".ant-select-content").TextContent.Trim());
        Assert.Empty(component.FindAll(".ant-select-item-option-selected"));
        Assert.Equal("jack", component.Find(".ant-select-item-option-active").TextContent.Trim());
    }

    [Fact]
    public void Empty_dropdown_renders_the_empty_state_illustration()
    {
        var component = RenderComponent<AntDesign.Select<string, string>>(parameters => parameters
            .Add(select => select.DefaultOpen, true));

        var illustration = component.Find(".ant-select-item-empty .ant-empty-image svg.ant-empty-img-simple");
        Assert.Equal("0 0 64 41", illustration.GetAttribute("viewBox"));
        Assert.NotNull(illustration.QuerySelector(".ant-empty-img-simple-path"));
    }

    [Fact]
    public void Built_in_select_icons_match_react_image_roles_and_names()
    {
        var component = RenderComponent<AntDesign.Select<string, string>>(parameters => parameters
            .Add(select => select.DataSource, new[] { "option" })
            .Add(select => select.ItemValue, item => item)
            .Add(select => select.ItemLabel, item => item)
            .Add(select => select.DefaultValue, "option")
            .Add(select => select.DefaultOpen, true)
            .Add(select => select.AllowClear, true));

        var suffixIcon = component.Find(".ant-select-suffix .anticon");
        Assert.Equal("img", suffixIcon.GetAttribute("role"));
        Assert.Equal("down", suffixIcon.GetAttribute("aria-label"));
        var clearIcon = component.Find(".ant-select-clear .anticon");
        Assert.Equal("img", clearIcon.GetAttribute("role"));
        Assert.Equal("close-circle", clearIcon.GetAttribute("aria-label"));
    }

    [Fact]
    public void LabelRender_renders_fallback_for_an_unmatched_value()
    {
        var options = new[]
        {
            new LabelRenderOption("gold", "gold"),
            new LabelRenderOption("lime", "lime")
        };
        RenderFragment<LabelRenderOption> labelRender = option => builder =>
        {
            if (option is not null && options.Any(item => item.Value == option.Value))
                builder.AddContent(0, option.Value);
            else
            {
                builder.OpenElement(1, "span");
                builder.AddContent(2, "No option match");
                builder.CloseElement();
            }
        };

        var component = RenderComponent<AntDesign.Select<string, LabelRenderOption>>(parameters => parameters
            .Add(select => select.DataSource, options)
            .Add(select => select.ItemValue, item => item.Value)
            .Add(select => select.ItemLabel, item => item.Label)
            .Add(select => select.LabelRender, labelRender)
            .Add(select => select.Value, "1"));

        Assert.NotNull(component.Instance.LabelTemplate);
        Assert.Equal("No option match", component.Find(".ant-select-content").TextContent.Trim());
        Assert.Single(component.FindAll(".ant-select-content span"));
    }

    private sealed record LabelRenderOption(string Value, string Label);

    [Theory]
    [InlineData(null, "height: 384px;")]
    [InlineData(20, "height: 240px;")]
    public void Virtual_list_uses_configured_item_height(int? itemHeight, string expectedHeight)
    {
        var options = Enumerable.Range(0, 12).Select(index => $"option-{index}").ToArray();
        var component = RenderComponent<AntDesign.Select<string, string>>(parameters =>
        {
            parameters.Add(select => select.DefaultOpen, true)
                .Add(select => select.EnableVirtualization, true)
                .Add(select => select.DataSource, options)
                .Add(select => select.ItemValue, item => item)
                .Add(select => select.ItemLabel, item => item);
            if (itemHeight.HasValue)
                parameters.Add(select => select.ListItemHeight, itemHeight);
        });

        Assert.Contains(expectedHeight, component.Find(".ant-select-dropdown-list-holder > div").GetAttribute("style"));
        Assert.Equal(options.Length, component.Instance.VirtualListOptionCount);
    }

    [Fact]
    public void Direction_override_applies_to_select_and_popup_placement()
    {
        var component = RenderComponent<AntDesign.Select<string, string>>(parameters => parameters
            .Add(select => select.Direction, "rtl")
            .Add(select => select.Placement, Placement.BottomLeft)
            .Add(select => select.DefaultOpen, true)
            .Add(select => select.DataSource, new[] { "jack" })
            .Add(select => select.ItemValue, item => item)
            .Add(select => select.ItemLabel, item => item));

        Assert.Contains("ant-select-rtl", component.Find(".ant-select").ClassList);
        Assert.Contains("ant-select-dropdown-rtl", component.Find(".ant-select-dropdown").ClassList);
        Assert.Equal(Placement.BottomRight, component.FindComponent<AntDesign.Internal.OverlayTrigger>().Instance.PlacementWithRTL);
    }

    [Fact]
    public void Ltr_direction_override_wins_over_rtl_config_provider()
    {
        var component = RenderComponent<AntDesign.ConfigProvider>(parameters => parameters
            .Add(provider => provider.Direction, "RTL")
            .AddChildContent<AntDesign.Select<string, string>>(select => select
                .Add(item => item.Direction, "ltr")
                .Add(item => item.Placement, Placement.BottomLeft)
                .Add(item => item.DefaultOpen, true)
                .Add(item => item.DataSource, new[] { "jack" })
                .Add(item => item.ItemValue, item => item)
                .Add(item => item.ItemLabel, item => item)));

        Assert.DoesNotContain("ant-select-rtl", component.Find(".ant-select").ClassList);
        Assert.DoesNotContain("ant-select-dropdown-rtl", component.Find(".ant-select-dropdown").ClassList);
        Assert.Equal(Placement.BottomLeft, component.FindComponent<AntDesign.Internal.OverlayTrigger>().Instance.PlacementWithRTL);
    }
}
