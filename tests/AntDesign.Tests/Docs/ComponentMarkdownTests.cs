using AntDesign.Docs.Services;
using AntDesign.Docs.Generator;
using Xunit;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using AntDesign.Theming;

namespace AntDesign.Tests.Docs;

public sealed class ComponentMarkdownTests
{
    [Theory]
    [InlineData("en-US")]
    [InlineData("zh-CN")]
    public void Every_compiled_component_has_a_complete_export(string language)
    {
        var names = ComponentMarkdown.Components(language);
        Assert.True(names.Length > 60);
        foreach (var name in names)
        {
            var md = ComponentMarkdown.Get(name, language);
            Assert.StartsWith("# " + name, md);
            Assert.Contains("## API", md);
            Assert.Contains("## Semantic DOM", md);
            Assert.Contains("## Design Token", md);
            Assert.DoesNotContain("\uE000", md);
            var key = Regex.Replace(Regex.Replace(name, "([A-Z]+)([A-Z][a-z])", "$1-$2"), "([a-z0-9])([A-Z])", "$1-$2").ToLowerInvariant();
            var designTokenStart = md.LastIndexOf("## Design Token", StringComparison.Ordinal);
            Assert.True(designTokenStart >= 0, $"Missing Design Token section for {key} ({language}).");
            var tokenSection = md[(designTokenStart + "## Design Token".Length)..];
            var nextTokenHeading = Regex.Match(tokenSection, @"(?m)^###\s+", RegexOptions.CultureInvariant);
            if (nextTokenHeading.Success)
                tokenSection = tokenSection[..nextTokenHeading.Index];
            foreach (var token in ComponentTokenCatalog.Get(key))
            {
                Assert.Contains("| " + token.Name + " |", md);
                var row = tokenSection.Split('\n').FirstOrDefault(line => line.StartsWith("| " + token.Name + " |", StringComparison.Ordinal));
                Assert.True(row is not null, $"Missing component token row {key}.{token.Name} ({language}).");
                Assert.Contains("| `" + token.CSharpType + "` |", row);
            }
            foreach (var node in SemanticDomCatalog.Get(key))
                Assert.Contains("| " + node.Name + " |", md);
        }
    }
    [Theory]
    [InlineData("en-US")]
    [InlineData("zh-CN")]
    public void Select_document_includes_real_Blazor_API_tokens_semantics_and_Razor_demos(string language)
    {
        var md = ComponentMarkdown.Get("select", language);
        Assert.StartsWith("# Select", md);
        Assert.Contains("@using AntDesign", md);
        Assert.Contains("| Variant |", md);
        Assert.Contains(language == "en-US"
            ? "React's `onChange` is represented by `ValueChanged` in single mode and `ValuesChanged` in multiple or tags mode"
            : "React 的 `onChange` 在 Blazor 中对应单选的 `ValueChanged`，以及多选或标签模式的 `ValuesChanged`", md);
        Assert.Contains("SearchValueChanged", md);
        Assert.Contains(language == "en-US"
            ? "hosted under `body` through `PopupContainerSelector`"
            : "默认通过 `PopupContainerSelector` 将弹层挂载到 `body`", md);
        Assert.Contains("## Semantic DOM", md);
        Assert.Contains("popup.root", md);
        Assert.Contains("## Design Token", md);
        Assert.Contains("optionHeight", md);
        Assert.Contains("```razor", md);
        Assert.Contains("<Select", md);
        Assert.DoesNotContain("<table", md);
        Assert.DoesNotContain("<h2", md);
        Assert.DoesNotContain("<!--", md);
    }

    [Fact]
    public void Multiword_component_names_resolve_the_same_semantics_and_tokens_as_the_page()
    {
        Assert.Contains(".ant-input-number", ComponentMarkdown.Get("inputnumber", "en-US"));
        Assert.Contains("controlWidth", ComponentMarkdown.Get("inputnumber", "en-US"));
        Assert.Contains(".ant-float-btn", ComponentMarkdown.Get("floatbutton", "en-US"));
        Assert.Contains(".ant-select", ComponentMarkdown.Get("treeselect", "en-US"));
    }

    [Theory]
    [InlineData("en-US", "| Property | Description | Type | Default | Version | [Global Config]")]
    [InlineData("zh-CN", "| 参数 | 说明 | 类型 | 默认值 | 版本 | [全局配置]")]
    public void Card_API_docs_follow_the_six_column_react_table_and_property_order(string language, string header)
    {
        var markdown = ComponentMarkdown.Get("card", language);
        Assert.Contains(header, markdown);
        Assert.Contains("### Card.Grid", markdown);
        Assert.Contains("### Card.Meta", markdown);
        Assert.Contains("| Hoverable |", markdown);
        Assert.Contains("| 6.7.0 | × |", markdown);

        var names = new[]
        {
            "Actions", "ActiveTabKey", "Bordered", "BodyStyle", "Variant", "ClassNames", "Cover",
            "DefaultActiveTabKey", "Extra", "Hoverable", "HeadStyle", "Loading", "Size",
            "TabBarExtraContent", "TabList", "TabProps", "Title", "Type", "Styles", "OnTabChange",
        };
        var tableRows = markdown.Split('\n')
            .Select((line, index) => (line, index))
            .Where(item => item.line.StartsWith("| ", StringComparison.Ordinal))
            .ToDictionary(item => item.line.Split('|')[1].Trim(), item => item.index, StringComparer.Ordinal);
        var positions = names.Select(name => tableRows.TryGetValue(name, out var position) ? position : -1).ToArray();
        Assert.All(positions, position => Assert.True(position >= 0));
        Assert.Equal(positions.OrderBy(position => position), positions);
    }

    [Theory]
    [InlineData("en-US", "Configure filter popup placement")]
    [InlineData("zh-CN", "配置筛选弹层的位置")]
    public void Table_filter_dropdown_options_are_in_compiled_page_and_LLM_docs(string language, string description)
    {
        var page = AntDesign.Docs.GeneratedDemoIndex.GetComponents(language)
            .Single(component => component.Title == "Table");
        var llm = ComponentMarkdown.Get("table", language);

        Assert.Contains("FilterDropdownProps", page.ApiDoc);
        Assert.Contains("TableFilterDropdownOptions", page.ApiDoc);
        Assert.Contains(description, page.ApiDoc);
        Assert.Contains("FilterDropdownProps", llm);
        Assert.Contains("TableFilterDropdownOptions", llm);
    }

    [Theory]
    [InlineData("en-US", "sticky.getContainer", "StickyContainer", "browser window")]
    [InlineData("zh-CN", "sticky.getContainer", "StickyContainer", "浏览器窗口")]
    public void Table_document_describes_the_sticky_container_equivalent(string language, string reactApi, string blazorApi, string defaultContainer)
    {
        var page = AntDesign.Docs.GeneratedDemoIndex.GetComponents(language)
            .Single(component => component.Title == "Table");
        var llm = ComponentMarkdown.Get("table", language);

        Assert.Contains(reactApi, page.ApiDoc);
        Assert.Contains(blazorApi, page.ApiDoc);
        Assert.Contains(defaultContainer, page.ApiDoc);
        Assert.Contains(reactApi, llm);
        Assert.Contains(blazorApi, llm);
        Assert.Contains(defaultContainer, llm);
    }

    [Theory]
    [InlineData("en-US", "not every React", "scroll.x=true")]
    [InlineData("zh-CN", "并未覆盖 React", "scroll.x=true")]
    public void Table_document_describes_row_selection_and_scroll_shape_limits(string language, string rowSelectionLimit, string scrollLimit)
    {
        var page = AntDesign.Docs.GeneratedDemoIndex.GetComponents(language)
            .Single(component => component.Title == "Table");
        var llm = ComponentMarkdown.Get("table", language);

        Assert.Contains("GetCheckboxProps", page.ApiDoc);
        Assert.Contains("ScrollToFirstRowOnChange", page.ApiDoc);
        Assert.Contains(rowSelectionLimit, page.ApiDoc);
        Assert.Contains(scrollLimit, page.ApiDoc);
        Assert.Contains("GetCheckboxProps", llm);
        Assert.Contains("ScrollToFirstRowOnChange", llm);
        Assert.Contains(rowSelectionLimit, llm);
        Assert.Contains(scrollLimit, llm);
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("zh-CN")]
    public void ColorPicker_document_lists_popup_configuration(string language)
    {
        var picker = AntDesign.Docs.GeneratedDemoIndex.GetComponents(language)
            .Single(component => component.Title == "ColorPicker");
        var popover = AntDesign.Docs.GeneratedDemoIndex.GetComponents(language)
            .Single(component => component.Title == "Popover");

        foreach (var parameter in new[] { "Placement", "Trigger", "Arrow", "ArrowPointAtCenter", "GetPopupContainer", "AutoAdjustOverflow", "DestroyOnHidden" })
            Assert.Contains(parameter, picker.ApiDoc);
        var destroyOnHiddenRow = Regex.Match(picker.ApiDoc, "<tr[^>]*>\\s*<td[^>]*>DestroyOnHidden</td>(?<cells>.*?)</tr>", RegexOptions.Singleline);
        Assert.True(destroyOnHiddenRow.Success);
        Assert.Contains(">false<", destroyOnHiddenRow.Groups["cells"].Value);
        Assert.Contains("Arrow", popover.ApiDoc);
    }

    [Fact]
    public void Unsupported_routes_return_no_document()
    {
        Assert.Null(ComponentMarkdown.Get("not-a-component", "en-US"));
        Assert.Null(ComponentMarkdown.Get("select", "../"));
    }

    [Fact]
    public void Converter_preserves_generic_types_and_escapes_table_pipes()
    {
        var md = LlmsMarkdownBuilder.FromHtml("<h2>API</h2><table><tr><th>Type</th></tr><tr><td><code>RenderFragment&lt;T&gt; | null</code></td></tr></table>");
        Assert.Contains("## API", md);
        Assert.Contains("| `RenderFragment<T> \\| null` |", md);
        Assert.Contains("| --- |", md);
        Assert.Equal("``AntDesign.Select`2``", LlmsMarkdownBuilder.FromHtml("<code>AntDesign.Select`2</code>"));
    }
}
