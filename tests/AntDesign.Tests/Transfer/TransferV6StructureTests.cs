using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bunit;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace AntDesign.Tests.Transfer;

public sealed class TransferV6StructureTests : AntDesignTestBase
{
    public TransferV6StructureTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public void Applies_shared_and_direction_specific_semantic_classes_and_styles()
    {
        var classNames = new Dictionary<string, string>
        {
            ["root"] = "custom-root",
            ["section"] = "custom-section",
            ["source.section"] = "custom-source-section",
            ["target.section"] = "custom-target-section",
            ["header"] = "custom-header",
            ["target.header"] = "custom-target-header",
            ["source.title"] = "custom-source-title",
            ["source.body"] = "custom-source-body",
            ["target.list"] = "custom-target-list",
            ["source.item"] = "custom-source-item",
            ["target.itemIcon"] = "custom-target-item-icon",
            ["source.itemContent"] = "custom-source-item-content",
            ["source.footer"] = "custom-source-footer",
            ["target.footer"] = "custom-target-footer",
            ["actions"] = "custom-actions"
        };
        var styles = new Dictionary<string, string>
        {
            ["root"] = "padding: 4px;",
            ["section"] = "height: 200px;",
            ["source.section"] = "background: rgb(255, 247, 230);",
            ["header"] = "color: red;",
            ["target.header"] = "color: blue;",
            ["source.item"] = "font-weight: bold;",
            ["target.itemIcon"] = "outline: 1px solid rgb(22, 119, 255);",
            ["actions"] = "gap: 8px;"
        };
        var data = new[]
        {
            new TransferItem { Key = "source", Title = "Source item" },
            new TransferItem { Key = "target", Title = "Target item" }
        };

        var transfer = RenderComponent<AntDesign.Transfer>(parameters => parameters
            .Add(component => component.DataSource, data)
            .Add(component => component.TargetKeys, new[] { "target" })
            .Add(component => component.Titles, new[] { "Source", "Target" })
            .Add(component => component.Footer, "Footer")
            .Add(component => component.ClassNames, classNames)
            .Add(component => component.Styles, styles)
            .Add(component => component.ListStyle, _ => "min-width: 180px;"));

        var root = transfer.Find(".ant-transfer");
        Assert.Contains("custom-root", root.ClassList);
        Assert.Contains("padding: 4px", root.GetAttribute("style"));

        var source = transfer.Find(".custom-source-section");
        Assert.Contains("custom-section", source.ClassList);
        Assert.Contains("height: 200px", source.GetAttribute("style"));
        Assert.Contains("background: rgb(255, 247, 230)", source.GetAttribute("style"));
        Assert.Contains("custom-header", source.QuerySelector(".ant-transfer-list-header")!.ClassList);
        Assert.Contains("color: red", source.QuerySelector(".ant-transfer-list-header")!.GetAttribute("style"));
        Assert.Contains("custom-source-title", source.QuerySelector(".ant-transfer-list-header-title")!.ClassList);
        Assert.Contains("custom-source-body", source.QuerySelector(".ant-transfer-list-body")!.ClassList);
        Assert.Contains("custom-source-item", source.QuerySelector(".ant-transfer-list-content-item")!.ClassList);
        Assert.Contains("custom-source-item-content", source.QuerySelector(".ant-transfer-list-content-item-text")!.ClassList);
        Assert.Contains("custom-source-footer", source.QuerySelector(".ant-transfer-list-footer")!.ClassList);

        var target = transfer.Find(".custom-target-section");
        Assert.Contains("custom-section", target.ClassList);
        Assert.Contains("custom-target-header", target.QuerySelector(".ant-transfer-list-header")!.ClassList);
        Assert.Contains("color: blue", target.QuerySelector(".ant-transfer-list-header")!.GetAttribute("style"));
        Assert.Contains("custom-target-list", target.QuerySelector(".ant-transfer-list-content")!.ClassList);
        var targetItemIcon = target.QuerySelector(".ant-transfer-list-content-item .ant-transfer-list-checkbox")!;
        Assert.Contains("custom-target-item-icon", targetItemIcon.ClassList);
        Assert.Contains("outline: 1px solid rgb(22, 119, 255)", targetItemIcon.GetAttribute("style"));
        Assert.Contains("custom-target-footer", target.QuerySelector(".ant-transfer-list-footer")!.ClassList);
        Assert.Contains("min-width: 180px", target.GetAttribute("style"));

        Assert.Contains("custom-actions", transfer.Find(".ant-transfer-actions").ClassList);
        Assert.Contains("gap: 8px", transfer.Find(".ant-transfer-actions").GetAttribute("style"));
    }

    [Fact]
    public void Renders_v6_icons_and_omits_empty_section_styles()
    {
        var transfer = RenderComponent<AntDesign.Transfer>(parameters => parameters
            .Add(component => component.DataSource, new[]
            {
                new TransferItem { Key = "one", Title = "One" },
                new TransferItem { Key = "two", Title = "Two" }
            })
            .Add(component => component.TargetKeys, new string[0])
            .Add(component => component.SelectedKeys, new string[0]));

        Assert.All(transfer.FindAll(".ant-transfer-section"), section =>
            Assert.Null(section.GetAttribute("style")));

        var headerIcons = transfer.FindAll(".ant-transfer-list-header .anticon-down");
        Assert.Equal(2, headerIcons.Count);
        Assert.All(headerIcons, icon =>
        {
            Assert.Equal("down", icon.GetAttribute("aria-label"));
            Assert.Equal("64 64 896 896", icon.QuerySelector("svg")!.GetAttribute("viewBox"));
        });

        var actionIcons = transfer.FindAll(".ant-transfer-actions .anticon");
        Assert.Collection(actionIcons,
            icon => Assert.Equal("right", icon.GetAttribute("aria-label")),
            icon => Assert.Equal("left", icon.GetAttribute("aria-label")));
        Assert.All(actionIcons, icon =>
            Assert.Equal("64 64 896 896", icon.QuerySelector("svg")!.GetAttribute("viewBox")));
    }

    [Fact]
    public void Selected_keys_support_two_way_binding_and_are_cleared_when_moved()
    {
        var data = new[]
        {
            new TransferItem { Key = "one", Title = "One" },
            new TransferItem { Key = "two", Title = "Two" }
        };
        var selectedKeys = System.Array.Empty<string>();
        var targetKeys = System.Array.Empty<string>();
        var transfer = RenderComponent<AntDesign.Transfer>(parameters => parameters
            .Add(component => component.DataSource, data)
            .Add(component => component.TargetKeys, targetKeys)
            .Add(component => component.SelectedKeys, selectedKeys)
            .Add(component => component.SelectedKeysChanged,
                EventCallback.Factory.Create<IEnumerable<string>>(this, keys => selectedKeys = keys.ToArray()))
            .Add(component => component.OnChange,
                EventCallback.Factory.Create<TransferChangeArgs>(this, args => targetKeys = args.TargetKeys)));

        transfer.Find(".ant-transfer-list-content-item input[type=checkbox]").Change(true);
        Assert.Equal(new[] { "one" }, selectedKeys);

        transfer.SetParametersAndRender(parameters => parameters
            .Add(component => component.DataSource, data)
            .Add(component => component.TargetKeys, targetKeys)
            .Add(component => component.SelectedKeys, selectedKeys)
            .Add(component => component.SelectedKeysChanged,
                EventCallback.Factory.Create<IEnumerable<string>>(this, keys => selectedKeys = keys.ToArray()))
            .Add(component => component.OnChange,
                EventCallback.Factory.Create<TransferChangeArgs>(this, args => targetKeys = args.TargetKeys)));

        transfer.Find(".ant-transfer-actions button").Click();
        Assert.Empty(selectedKeys);
        Assert.Equal(new[] { "one" }, targetKeys);
    }

    [Fact]
    public void Selected_keys_can_be_controlled_externally()
    {
        var data = new[]
        {
            new TransferItem { Key = "one", Title = "One" },
            new TransferItem { Key = "two", Title = "Two" }
        };
        var transfer = RenderComponent<AntDesign.Transfer>(parameters => parameters
            .Add(component => component.DataSource, data)
            .Add(component => component.TargetKeys, System.Array.Empty<string>())
            .Add(component => component.SelectedKeys, new[] { "one" }));

        var checkboxes = transfer.FindAll(".ant-transfer-list-content-item input[type=checkbox]");
        Assert.True(checkboxes[0].HasAttribute("checked"));
        checkboxes[1].Change(true);

        checkboxes = transfer.FindAll(".ant-transfer-list-content-item input[type=checkbox]");
        Assert.True(checkboxes[0].HasAttribute("checked"));
        Assert.False(checkboxes[1].HasAttribute("checked"));
    }

    [Theory]
    [InlineData("error")]
    [InlineData("warning")]
    public void Applies_v6_status_class(string status)
    {
        var transfer = RenderComponent<AntDesign.Transfer>(parameters => parameters
            .Add(component => component.DataSource, new[] { new TransferItem { Key = "one", Title = "One" } })
            .Add(component => component.TargetKeys, new string[0])
            .Add(component => component.SelectedKeys, new string[0])
            .Add(component => component.Status, status));

        Assert.Contains($"ant-transfer-status-{status}", transfer.Find(".ant-transfer").ClassList);
    }

    [Fact]
    public void One_way_keeps_target_order_and_removes_only_enabled_rows()
    {
        TransferChangeArgs changed = null;
        IEnumerable<string> bound = null;
        var cut = RenderComponent<AntDesign.Transfer>(parameters => parameters
            .Add(c => c.DataSource, new[]
            {
                new TransferItem { Key = "a", Title = "A" },
                new TransferItem { Key = "b", Title = "B", Disabled = true },
                new TransferItem { Key = "c", Title = "C" }
            })
            .Add(c => c.TargetKeys, new[] { "c", "b" })
            .Add(c => c.TargetKeysChanged, value => { bound = value; })
            .Add(c => c.OnChange, value => { changed = value; })
            .Add(c => c.SelectionsIcon, builder => builder.AddMarkupContent(0, "<i class='custom-picker'></i>"))
            .Add(c => c.OneWay, true));

        Assert.Equal(2, cut.FindAll(".custom-picker").Count);
        Assert.Single(cut.FindAll(".ant-transfer-actions button"));
        Assert.Empty(cut.FindAll(".ant-transfer-section:last-child input[type=checkbox]"));
        var removes = cut.FindAll(".ant-transfer-list-content-item-remove");
        Assert.Equal(2, removes.Count);
        Assert.True(removes[1].HasAttribute("disabled"));
        cut.Find(".ant-transfer-list-content-item-disabled .ant-transfer-list-content-item-text").Click();
        Assert.Null(changed);
        Assert.True(cut.Find(".ant-transfer-actions button").HasAttribute("disabled"));
        cut.Find(".ant-transfer-list-content-item-remove").Click();
        Assert.Equal(TransferDirection.Left, changed.Direction);
        Assert.Equal(new[] { "c" }, changed.MoveKeys);
        Assert.Equal(new[] { "b" }, bound);
        cut.Find(".ant-transfer-list-content-item").Click();
        cut.Find(".ant-transfer-actions button").Click();
        Assert.Equal(TransferDirection.Right, changed.Direction);
        Assert.Equal(new[] { "a", "b" }, bound);
        Assert.Equal(bound, changed.TargetKeys);
    }

    [Fact]
    public async Task Pagination_limits_items_and_custom_actions_use_the_same_move_command()
    {
        TransferActionContext forward = null;
        var cut = RenderComponent<AntDesign.Transfer>(parameters => parameters
            .Add(c => c.DataSource, Enumerable.Range(1, 4).Select(i => new TransferItem { Key = i.ToString(), Title = $"Item {i}" }).ToArray())
            .Add(c => c.Pagination, true)
            .Add(c => c.PageSize, 2)
            .Add(c => c.Actions, action => builder =>
            {
                if (action.Direction == TransferDirection.Right) forward = action;
                builder.AddContent(0, action.Direction.ToString());
            }));

        Assert.True(forward.Disabled);
        Assert.Equal(2, cut.FindAll(".ant-transfer-list-content-item").Count);
        Assert.Single(cut.FindAll(".ant-transfer-list-pagination"));
        cut.Find(".ant-transfer-list-content-item-text").Click();
        Assert.False(forward.Disabled);
        await cut.InvokeAsync(forward.MoveAsync);
        Assert.Equal("Item 1", cut.Find(".ant-transfer-section:last-child .ant-transfer-list-content-item-text").TextContent.Trim());
        Assert.True(forward.Disabled);
    }

    [Fact]
    public async Task Existing_side_panel_constructor_supports_bulk_selection_via_item_callback()
    {
        var changes = new List<(string Key, bool Selected)>();
        var context = new AntDesign.Internal.TransferSidePanelContext<string>(
            new[] { "a", "b" }, TransferDirection.Left, new[] { "a", "b" }, item => item,
            (key, selected) =>
            {
                changes.Add((key, selected));
                return Task.CompletedTask;
            });

        await context.OnItemSelectAll(new[] { "a", "b" }, false);
        Assert.Equal(new[] { ("a", false), ("b", false) }, changes);
    }

    [Fact]
    public async Task Custom_panel_batch_selection_skips_disabled_items_and_preserves_other_selection()
    {
        AntDesign.Internal.TransferSidePanelContext<TransferItem> source = null;
        IEnumerable<string> selected = null;
        var cut = RenderComponent<AntDesign.Transfer>(parameters => parameters
            .Add(c => c.DataSource, new[]
            {
                new TransferItem { Key = "a" },
                new TransferItem { Key = "b", Disabled = true },
                new TransferItem { Key = "c" }
            })
            .Add(c => c.SelectedKeys, new[] { "c" })
            .Add(c => c.SelectedKeysChanged, value => { selected = value; })
            .Add(c => c.ChildContent, panel => builder =>
            {
                if (panel.Direction == TransferDirection.Left) source = panel;
            }));
        Assert.Equal(3, source.FilteredItems.Count);
        await cut.InvokeAsync(() => source.OnItemSelectAll(new[] { "a", "b", "missing" }, true));
        Assert.Equal(new[] { "a", "c" }, selected.OrderBy(key => key));
        Assert.Equal(new[] { "c" }, source.SelectedKeys);
    }
}
