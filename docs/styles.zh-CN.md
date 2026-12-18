---
order: 8
title: AntDesign Styles
---

`AntDesign.Theming` 提供一组基于对象的 C# 样式 API，编程模型参考
[antd-style](https://github.com/ant-design/antd-style) 的 `createStyles`。
它适合编写需要读取主题 token 并生成 class 的应用或文档样式。React 6.7.3
的组件样式使用 `@ant-design/cssinjs` style hooks，dumi 文档和许多 demo 则使用
`antd-style` 的运行时 `createStyles`。此 Blazor API 对应应用和文档样式的编写场景。
Ant Design 组件自身的样式仍由组件库样式表提供。

## 创建主题感知的样式表

调用 `IStyleFactory.CreateStyles`（或 `StyleFactoryExtensions.CreateStyles`
扩展方法），传入组件标识、`IThemeContext` 和返回 C# 匿名对象的回调。顶层
属性是样式键，内部对象定义 CSS 属性和值。

```csharp
using AntDesign.Theming;

private readonly IStyleFactory _styleFactory = new StyleFactory();
private readonly IThemeContext _theme = new ThemeContext(new ThemeConfig());

private StyleSheetResult Styles => _styleFactory.CreateStyles(
    "profile-card",
    _theme,
    context => new
    {
        root = new
        {
            color = context.CssVar("colorText"),
            backgroundColor = context.CssVar("colorBgContainer"),
            borderRadius = 8,
            lineHeight = 1.5
        },
        title = new
        {
            color = context.CssVar("colorTextHeading"),
            fontWeight = 600
        }
    });
```

渲染生成的 CSS，并将生成的 class 绑定到元素：

```razor
<style>@((MarkupString)Styles.Css)</style>
<section class="@Styles["root"]">
    <h2 class="@Styles["title"]">Profile</h2>
</section>
```

当前 `CreateStyles` 会在调用时把样式对象编译成 CSS 字符串，调用方可以将字符串
渲染到 `<style>`。应用自定义的 `CreateStyles` 规则不属于组件 `zeroRuntime` / 静态提取
流程，也无需为每个定义单独生成 CSS 文件。Ant Design 组件样式本身已经通过 React 的
`@ant-design/static-style-extract` 预构建，并随包提供主题 CSS。使用 `CssVar` 的规则也可
在嵌套主题作用域中复用，因为浏览器会从最近的 Provider 解析变量。

尺寸类数字会转换为像素值（例如 `borderRadius = 8` 会生成 `8px`）。零、CSS
自定义属性以及 `opacity`、`zIndex`、`lineHeight` 等无单位属性不会附加单位。
需要明确单位或 CSS 表达式时请使用字符串，例如 `"1.25rem"` 或
`"calc(100% - 16px)"`。C# camelCase 属性名会转换成 CSS kebab-case。

## StyleContext 与主题 token

样式回调接收 `StyleContext`：

| API | 说明 |
| --- | --- |
| `StyleContext.Theme` | 传入的 `IThemeContext`。 |
| `StyleContext.Token` | 用于读取已解析值的 `TokenView`。 |
| `StyleContext.CssVar(name)` | 返回 token 对应的 CSS 变量，例如 `var(--ant-color-text)`。 |

生成 CSS 时优先使用 `CssVar`，这样嵌套的 `ConfigProvider` 可以在运行时提供
不同主题值。`ThemeContext` 实现了 `IThemeContext`，可由 `ThemeConfig` 创建，
也可以指定父级上下文以继承主题。

## 嵌套规则

普通伪类、子选择器和 at-rule 可以写在样式对象中：

```csharp
root = new
{
    padding = 16,
    hover = CssStyleRule.Selector("&:hover", new
    {
        color = context.CssVar("colorPrimary")
    }),
    mobile = CssStyleRule.Media("(max-width: 600px)", new { padding = 8 })
}
```

`CssStyleRule` 提供以下方法：

| API | 用途 |
| --- | --- |
| `Selector(selector, styles)` | 创建嵌套选择器。`&` 会替换为生成的 class；未包含 `&` 的选择器会作为其后代。 |
| `Media(query, styles)` | 创建嵌套的 `@media` 规则。 |
| `AtRule(rule, styles)` | 创建以 `@` 开头的完整 at-rule，例如 `@supports (...)`。 |
| `Global(selector, styles)` | 在生成 class 作用域之外输出选择器，适用于需要设置 Portal 内容样式的情况。 |
| `Group(rules)` | 将运行时生成的多个 `CssStyleRule` 放入同一个样式对象。 |

全局规则会绕过生成的 class 作用域。请使用范围明确的选择器，并且仅在规则
需要跨越 Portal 边界时使用。

## StyleSheetResult 与 class 名

`CreateStyles` 返回 `StyleSheetResult`：

| API | 说明 |
| --- | --- |
| `Css` / `CssText` | 所有样式键编译后的 CSS，在 `<style>` 元素中渲染一次即可。 |
| `Styles` | 样式键到 `StyleResult` 的只读映射，包含 `ClassName`、CSS、digest 和缓存键。 |
| `result["root"]` | 获取某个样式键对应的生成 class。 |
| `Cx(params string[])` | 将样式键替换成生成的 class，并与普通 CSS class 合并。 |

```razor
<div class="@Styles.Cx("root", "my-extra-class")">...</div>
```

当 CSS 属性名不能作为 C# 匿名对象成员时，可以使用 `StyleDeclaration`，例如
声明自定义属性：

```csharp
root = new
{
    color = context.CssVar("colorText"),
    customFont = new StyleDeclaration
    {
        Property = "--profile-font-family",
        Value = "Inter, sans-serif"
    }
}
```

## 相关 API

`IStyleFactory.Create(component, name, theme, definition)` 可通过
`StyleDefinition` 的选择器、声明列表和 at-rule 创建单个 `StyleResult`。
`IStyleFactory.Cx(...)` 用于合并普通 class 名。新建基于对象的样式时优先使用
`CreateStyles`，它会生成具名 class，并在同一份定义中支持嵌套规则。

全局和组件 Design Token、预设算法及嵌套主题作用域请参见[定制主题](/docs/customize-theme)。
