---
order: 7
title: 定制主题
---

Ant Design Blazor v6 使用 Ant Design v6 的 Design Token 体系。可以通过全局 token 定制应用主题、选择内置算法，或只覆盖某个组件的 token。这些设置由 `ConfigProvider` 作用域管理，不需要重新编译 Less。

## 基本使用

通过 `ThemeConfig.Token` 设置全局 Seed、Map 或 Alias token。token 名称与 React v6 中的 camelCase 名称一致。值使用字符串表示，因此颜色、CSS 长度、数字和布尔值均可配置。

```csharp
using AntDesign.Theming;

private static readonly ThemeConfig BrandTheme = new()
{
    Token = new ThemeToken
    {
        ["colorPrimary"] = "#722ed1",
        ["colorSuccess"] = "#389e0d",
        ["borderRadius"] = "8",
        ["controlHeight"] = "36",
    }
};
```

```razor
<ConfigProvider ThemeConfig="@BrandTheme">
    <Button Type="ButtonType.Primary">主题按钮</Button>
    <Input Placeholder="主题输入框" />
</ConfigProvider>
```

`ThemeConfig.Token` 还提供生成的强类型快捷属性，例如 `Token.ColorPrimary`；动态配置 token 时也可以使用字符串索引器。全局 token 属性和来源接口由 Ant Design v6 源码生成，C# 定义位于 `components/theming/GeneratedThemeTokens.cs` 和 `components/theming/ThemeTokenProperties.cs`；组件级 token 定义位于 `components/theming/GeneratedComponentTokens.cs`。

## 预设算法

主题颜色与双色图标共用独立的 `AntDesign.Colors` 库，迁移自当前 Ant v6 依赖中的
`@ant-design/colors` 8.0.1 和所需的 `@ant-design/fast-color` 3.0.1 运算，
不再维护 Icon 专用色板算法，也不通过 JavaScript 计算颜色。

```csharp
using AntDesign.Colors;

string[] light = ColorPalette.Generate("#1677ff"); // 完整十档色板
string[] dark = ColorPalette.Generate("#1677ff", dark: true, backgroundColor: "#141414");
string secondary = light[0]; // 双色图标也取同一色板的第一档
```

默认算法会根据 Seed token 推导 Map 和 Alias token。还提供 `dark` 和 `compact` 算法。Seed 输入参与算法推导（因此 compact 会缩小 `controlHeight`，dark 会转换 `colorPrimary`）；显式 Map 覆盖在 Alias 推导前合并，显式 Alias 覆盖拥有最终优先级。

```csharp
private static readonly ThemeConfig DarkTheme = new()
{
    Algorithm = "dark",
    Token = new ThemeToken { ["colorPrimary"] = "#1677ff" }
};

private static readonly ThemeConfig CompactTheme = new()
{
    Algorithm = "compact",
    Token = new ThemeToken { ["controlHeight"] = "28" }
};
```

可用算法也会列在 `GeneratedThemeTokens.cs` 中。Ant Design Blazor 当前每个 `ThemeConfig` 选择一个算法（`default`、`dark` 或 `compact`）；React 的算法组合数组尚未作为 Blazor API 暴露。

## 组件级 Token

使用 `SetComponentToken` 将定制限制在单个组件。组件 token 类型和 CSS 变量名均从 React v6 的样式 token 源生成。

```csharp
private static readonly ThemeConfig SelectTheme = new ThemeConfig()
    .SetComponentToken("Select", new SelectComponentToken
    {
        OptionSelectedBg = "#f9f0ff",
        OptionSelectedColor = "#531dab",
        MultipleItemBg = "#efdbff",
    });
```

```razor
<ConfigProvider ThemeConfig="@SelectTheme">
    <Select TItemValue="string" TItem="string" Placeholder="请选择">
        <SelectOptions>
            <SelectOption TItemValue="string" TItem="string" Value='@("one")' Label="选项一" />
            <SelectOption TItemValue="string" TItem="string" Value='@("two")' Label="选项二" />
        </SelectOptions>
    </Select>
</ConfigProvider>
```

每个组件文档下方的 Design Token 章节会说明该组件支持的 token。没有专属 token 的组件会注明继承全局 token 与状态样式。

### Motion token

全局 `motion` token 已包含在生成的 C# token API 中。当前 Blazor 样式会将它作为 CSS 变量输出，但它还不是与 React `motion: false` 等效的全局动画开关。仅将它设为 `false` 不会关闭所有组件过渡和关键帧动画。无障碍减少动态效果时，应在应用 CSS 中遵循用户的系统偏好：

```csharp
var ReducedMotionTheme = new ThemeConfig
{
    Token = new ThemeToken { ["motion"] = "false" }
};
```

该 token 与 `prefers-reduced-motion` 是相互独立的机制。应用可通过媒体查询遵循操作系统的动态效果偏好：

```css
@media (prefers-reduced-motion: reduce) {
  *, *::before, *::after {
    animation-duration: 0.01ms !important;
    animation-iteration-count: 1 !important;
    scroll-behavior: auto !important;
    transition-duration: 0.01ms !important;
  }
}
```

## 嵌套主题与 CSS 变量

嵌套的 `ConfigProvider` 会创建局部主题作用域。未指定的全局值从父级继承，覆盖值只影响该 Provider 的后代。默认启用 `CssVar`，Provider 会在作用域元素上输出解析后的 `--ant-*` CSS 自定义属性。组件 token 的变量示例为 `--ant-select-option-selected-bg`。

继承时合并的是显式配置，而不是父级已派生的色板。子级未设置 `Algorithm` 时继承父级算法；显式设置 `Algorithm = "default"` 可切回默认算法。设置 `Inherit = false` 可创建全新的默认主题，不继承父级 token 和组件覆盖。

```razor
<ConfigProvider ThemeConfig="@BrandTheme">
    <Button Type="ButtonType.Primary">品牌主题</Button>

    <ConfigProvider ThemeConfig="@DarkTheme">
        <Card>局部主题区域</Card>
    </ConfigProvider>
</ConfigProvider>
```

如果只需通过 CSS 微调，请针对 Provider 作用域设置变量，而不是设置 `:root`，避免意外影响页面上的其他主题区域：

```css
.ant-theme {
  --ant-color-primary: #722ed1;
}
```

对于参与派生的 token（例如 `colorPrimary`），优先使用 `ThemeConfig`；CSS 覆盖不会重新计算相关派生 token。只有明确不需要 Provider 输出运行时变量时才设置 `CssVar = false`。

## 进阶

### 零运行时样式

Ant Design Blazor 默认使用预构建组件样式，因此组件 CSS 已处于零运行时模式。随包提供的主题 CSS 由 React v6.7.3 的 `@ant-design/static-style-extract` 生成，源版本记录在 `components/wwwroot/css/antd-v6/manifest.json`。应用加载所选样式表，`ConfigProvider` 则在启用 `ThemeConfig.CssVar` 时输出作用域 token 变量。切换主题时更新这些变量并选择对应的预构建主题 CSS。Blazor 不提供单独的 `ZeroRuntime` 开关，因为组件样式不会在运行时生成。

从固定的 React 检出重新生成组件和主题样式：

```bash
npm run styles --prefix tools/AntDesign.StyleGen -- \
  --antd-path /path/to/ant-design \
  --output /tmp/antd-v6-ant-design-styles \
  --docs-theme-output components/wwwroot/css/antd-v6
```

提取器可生成全量组件样式和按组件拆分的产物，并在写出 CSS 前应用 React 主题配置。`StyleFactory.CreateStyles` 是独立的应用级 API，调用时编译 C# 匿名样式对象并可内联渲染，无需为每个定义单独生成静态 CSS 文件。

### 动态切换主题

更新传给 `ConfigProvider` 的 `ThemeConfig`，并让所属组件重新渲染，组件子树便会接收新的作用域 token：

```razor
<ConfigProvider ThemeConfig="@CurrentTheme">
    <Button Type="ButtonType.Primary">主题按钮</Button>
</ConfigProvider>

@code {
    private ThemeConfig CurrentTheme = new();

    private void UseDarkTheme() => CurrentTheme = new ThemeConfig { Algorithm = "dark" };
}
```

### 使用 Design Token

在自定义 CSS 中读取作用域 CSS 变量，以支持嵌套主题：

```css
.brand-panel {
  color: var(--ant-color-text);
  background: var(--ant-color-bg-container);
}
```

在 C# 代码中，`ThemeConfig.GetResolvedTokenValues()` 返回解析后的全局 token 字典。`IThemeContext.Token.Get(name)` 可读取 token 并提供回退值；定义组件样式时，`IThemeContext.Token.CssVar(name)` 会返回对应的 CSS 变量表达式。

关于基于对象、可读取主题 token 的 C# 样式，请参见 [AntDesign Styles API](/docs/styles)，其中介绍了 `CreateStyles`、嵌套选择器、生成的 class 名和 `StyleSheetResult`。

### 静态渲染时导出 token

`IStaticStyleExporter` 服务可导出作用域 token 和组件 token CSS，并可选生成 `<style>` 标签。需要一起输出应用自己的静态样式时，可设置 `StaticCss`：

```csharp
var result = exporter.Export(new StaticStyleRequest
{
    Theme = BrandTheme,
    Selector = ".ant-theme[data-theme='brand']",
    StaticCss = ".brand-panel { border-radius: var(--ant-border-radius); }",
    IncludeStyleTag = true,
});
```

结果包含 CSS、style 标签、缓存键、作用域和摘要。这是 Blazor 的静态样式导出 API，不使用 React 的 `@ant-design/static-style-extract` 包。

### 主题编辑器

可在[文档首页的主题预览](/)中交互调整 token，并复制生成的 C# 主题配置。React 独立主题编辑器链接和 React 专用示例并非 Blazor API。

## Token 分层

Ant Design v6 全局 token 按推导关系组织：Seed token 表达设计意图，选定的算法派生 Map token，Alias token 提供更适合组件样式使用的名称。需要联动调整颜色、尺寸或状态时，优先修改 Seed token；也可以显式覆盖某个派生 token。组件 token 则属于独立的组件作用域。

当前 C# 全局 token API 从 Ant Design 仓库的 `components/theme/interface/seeds.ts`、`components/theme/interface/maps/` 和 `components/theme/interface/alias.ts` 生成，使用 `generate-csharp-theme-tokens` 同步。同步报告会验证 Seed/Alias 属性和快捷属性是否缺漏；Map token 分组可通过 `ThemeConfig.Map` 和全局 token 索引器访问。

## API 对照

| React v6 主题选项 | Blazor v6 对应 API | 说明 |
| --- | --- | --- |
| `token` | `ThemeConfig.Token`、`Seed`、`Map`、`Alias` | 字符串索引器接受生成的 token 名称。 |
| `inherit` | `ThemeConfig.Inherit` | 默认 `true`；子主题可设为 `false`。 |
| `algorithm` | `ThemeConfig.Algorithm` | Blazor 当前选择一个命名算法：`default`、`dark` 或 `compact`；React 支持组合算法。 |
| `components` | `Components` / `SetComponentToken` | 组件 token 限定在该 Provider 内对应组件的作用域。 |
| `cssVar` | `ThemeConfig.CssVar` 和 `ThemeConfig.ThemeScope` | Blazor 在 Provider 作用域输出 `--ant-*` 变量；没有与 React `cssVar.prefix`、`cssVar.key` 对应的属性。 |
| `hashed` | — | Blazor 随包提供组件样式，不需要 React CSS-in-JS hash 选项。 |
| `zeroRuntime` | — | Blazor 已提供组件 CSS；React 的运行时开关没有直接的 Blazor 对应项。 |

React 的 `useToken` Hook、`getDesignToken` 和主题 context 导致组件重新挂载的 FAQ 都是 React 生命周期 API。Blazor 应使用上文的 C# token API 和 Provider 作用域。

## 迁移说明

旧版 v4 Less 变量（例如 `@primary-color`、`modifyVars` 或 `ant-design-blazor.variable.css`）不适用于 v6 token 工作流。v6 样式使用 `--ant-*` 变量和 `ThemeConfig`，组件样式由 NuGet 包提供。请使用上面的生成 token API，不要继续依赖 v4 变量名。

<!-- BEGIN GENERATED GLOBAL TOKEN REFERENCE -->
<h2 id="global-token-reference">全局 Token 参考</h2>
此表由 Ant Design React v6 的 `components/version/token-meta.json` 生成，共 234 项。CSS 变量名按 Blazor v6 的变量格式展示。

### Seed（基础）

| Token 名称 | 说明 | 类型 | 默认值 | CSS 变量 |
| --- | --- | --- | --- | --- |
| `blue` | 预设blue颜色 | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#1677FF" aria-hidden="true"></span><code>#1677FF</code></span> | `--ant-blue` |
| `borderRadius` | 基础组件的圆角大小，例如按钮、输入框、卡片等 | `number` | <code>6</code> | `--ant-border-radius` |
| `colorBgBase` | 用于派生背景色梯度的基础变量，v5 中我们添加了一层背景色的派生算法可以产出梯度明确的背景色的梯度变量。但请不要在代码中直接使用该 Seed Token ！ | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#fff" aria-hidden="true"></span><code>#fff</code></span> | `--ant-color-bg-base` |
| `colorError` | 用于表示操作失败的 Token 序列，如失败按钮、错误状态提示（Result）组件等。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ff4d4f" aria-hidden="true"></span><code>#ff4d4f</code></span> | `--ant-color-error` |
| `colorInfo` | 用于表示操作信息的 Token 序列，如 Alert 、Tag、 Progress 等组件都有用到该组梯度变量。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#1677ff" aria-hidden="true"></span><code>#1677ff</code></span> | `--ant-color-info` |
| `colorLink` | 控制超链接的颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#1677ff" aria-hidden="true"></span><code>#1677ff</code></span> | `--ant-color-link` |
| `colorPrimary` | 品牌色是体现产品特性和传播理念最直观的视觉元素之一。在你完成品牌主色的选取之后，我们会自动帮你生成一套完整的色板，并赋予它们有效的设计语义 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#1677ff" aria-hidden="true"></span><code>#1677ff</code></span> | `--ant-color-primary` |
| `colorSuccess` | 用于表示操作成功的 Token 序列，如 Result、Progress 等组件会使用该组梯度变量。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#52c41a" aria-hidden="true"></span><code>#52c41a</code></span> | `--ant-color-success` |
| `colorTextBase` | 用于派生文本色梯度的基础变量，v5 中我们添加了一层文本色的派生算法可以产出梯度明确的文本色的梯度变量。但请不要在代码中直接使用该 Seed Token ！ | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#000" aria-hidden="true"></span><code>#000</code></span> | `--ant-color-text-base` |
| `colorWarning` | 用于表示操作警告的 Token 序列，如 Notification、 Alert等警告类组件或 Input 输入类等组件会使用该组梯度变量。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#faad14" aria-hidden="true"></span><code>#faad14</code></span> | `--ant-color-warning` |
| `controlHeight` | Ant Design 中按钮和输入框等基础控件的高度 | `number` | <code>32</code> | `--ant-control-height` |
| `cyan` | 预设cyan颜色 | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#13C2C2" aria-hidden="true"></span><code>#13C2C2</code></span> | `--ant-cyan` |
| `focusOutline` | 用于配置组件聚焦时是否显示可见描边 | `boolean` | <code>true</code> | `--ant-focus-outline` |
| `fontFamily` | Ant Design 的字体家族中优先使用系统默认的界面字体，同时提供了一套利于屏显的备用字体库，来维护在不同平台以及浏览器的显示下，字体始终保持良好的易读性和可读性，体现了友好、稳定和专业的特性。 | `string` | <code>-apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, 'Noto Sans', sans-serif, 'Apple Color Emoji', 'Segoe UI Emoji', 'Segoe UI Symbol', 'Noto Color Emoji'</code> | `--ant-font-family` |
| `fontFamilyCode` | 代码字体，用于 Typography 内的 code、pre 和 kbd 类型的元素 | `string` | <code>'SFMono-Regular', Consolas, 'Liberation Mono', Menlo, Courier, monospace</code> | `--ant-font-family-code` |
| `fontSize` | 设计系统中使用最广泛的字体大小，文本梯度也将基于该字号进行派生。 | `number` | <code>14</code> | `--ant-font-size` |
| `geekblue` | 预设geekblue颜色 | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#2F54EB" aria-hidden="true"></span><code>#2F54EB</code></span> | `--ant-geekblue` |
| `gold` | 预设gold颜色 | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#FAAD14" aria-hidden="true"></span><code>#FAAD14</code></span> | `--ant-gold` |
| `green` | 预设green颜色 | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#52C41A" aria-hidden="true"></span><code>#52C41A</code></span> | `--ant-green` |
| `lime` | 预设lime颜色 | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#A0D911" aria-hidden="true"></span><code>#A0D911</code></span> | `--ant-lime` |
| `lineType` | 用于控制组件边框、分割线等的样式，默认是实线 | `string` | <code>solid</code> | `--ant-line-type` |
| `lineWidth` | 用于控制组件边框、分割线等的宽度 | `number` | <code>1</code> | `--ant-line-width` |
| `magenta` | 预设magenta颜色 | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#EB2F96" aria-hidden="true"></span><code>#EB2F96</code></span> | `--ant-magenta` |
| `motion` | 用于配置动画效果，为 `false` 时则关闭动画 | `boolean` | <code>true</code> | `--ant-motion` |
| `motionBase` | 动画基础时长。 | `number` | <code>0</code> | `--ant-motion-base` |
| `motionEaseInBack` | 预设动效曲率 | `string` | <span class="design-token-motion-value"><svg class="design-token-motion-curve" width="180" height="180" viewBox="0 0 180 180" role="img" aria-label="Cubic bezier motion curve cubic-bezier(0.71, -0.46, 0.88, 0.6)"><title>Cubic Bezier Visualizer</title><defs><pattern id="global-token-motion-motionEaseInBack" width="36" height="36" patternUnits="userSpaceOnUse"><path d="M 0 0 H 36 M 0 0 V 36 M 36 0 V 36 M 0 36 H 36" stroke="var(--ant-color-border-secondary, #f0f0f0)" stroke-width="2" shape-rendering="crispEdges" /></pattern></defs><rect width="180" height="180" fill="var(--ant-color-bg-container, #fff)" /><rect width="180" height="180" fill="url(#global-token-motion-motionEaseInBack)" /><path class="design-token-motion-path" d="M 0 180 C 127.8 262.8, 158.4 72, 180 0" /><path class="design-token-motion-control" d="M 0 180 L 127.8 262.8 L 158.4 72 L 180 0" /><circle class="design-token-motion-point-end" cx="127.8" cy="262.8" r="5" /><circle class="design-token-motion-point-start" cx="158.4" cy="72" r="5" /></svg><code>cubic-bezier(0.71, -0.46, 0.88, 0.6)</code></span> | `--ant-motion-ease-in-back` |
| `motionEaseInOut` | 预设动效曲率 | `string` | <span class="design-token-motion-value"><svg class="design-token-motion-curve" width="180" height="180" viewBox="0 0 180 180" role="img" aria-label="Cubic bezier motion curve cubic-bezier(0.645, 0.045, 0.355, 1)"><title>Cubic Bezier Visualizer</title><defs><pattern id="global-token-motion-motionEaseInOut" width="36" height="36" patternUnits="userSpaceOnUse"><path d="M 0 0 H 36 M 0 0 V 36 M 36 0 V 36 M 0 36 H 36" stroke="var(--ant-color-border-secondary, #f0f0f0)" stroke-width="2" shape-rendering="crispEdges" /></pattern></defs><rect width="180" height="180" fill="var(--ant-color-bg-container, #fff)" /><rect width="180" height="180" fill="url(#global-token-motion-motionEaseInOut)" /><path class="design-token-motion-path" d="M 0 180 C 116.1 171.9, 63.9 0, 180 0" /><path class="design-token-motion-control" d="M 0 180 L 116.1 171.9 L 63.9 0 L 180 0" /><circle class="design-token-motion-point-end" cx="116.1" cy="171.9" r="5" /><circle class="design-token-motion-point-start" cx="63.9" cy="0" r="5" /></svg><code>cubic-bezier(0.645, 0.045, 0.355, 1)</code></span> | `--ant-motion-ease-in-out` |
| `motionEaseInOutCirc` | 预设动效曲率 | `string` | <span class="design-token-motion-value"><svg class="design-token-motion-curve" width="180" height="180" viewBox="0 0 180 180" role="img" aria-label="Cubic bezier motion curve cubic-bezier(0.78, 0.14, 0.15, 0.86)"><title>Cubic Bezier Visualizer</title><defs><pattern id="global-token-motion-motionEaseInOutCirc" width="36" height="36" patternUnits="userSpaceOnUse"><path d="M 0 0 H 36 M 0 0 V 36 M 36 0 V 36 M 0 36 H 36" stroke="var(--ant-color-border-secondary, #f0f0f0)" stroke-width="2" shape-rendering="crispEdges" /></pattern></defs><rect width="180" height="180" fill="var(--ant-color-bg-container, #fff)" /><rect width="180" height="180" fill="url(#global-token-motion-motionEaseInOutCirc)" /><path class="design-token-motion-path" d="M 0 180 C 140.4 154.8, 27 25.2, 180 0" /><path class="design-token-motion-control" d="M 0 180 L 140.4 154.8 L 27 25.2 L 180 0" /><circle class="design-token-motion-point-end" cx="140.4" cy="154.8" r="5" /><circle class="design-token-motion-point-start" cx="27" cy="25.2" r="5" /></svg><code>cubic-bezier(0.78, 0.14, 0.15, 0.86)</code></span> | `--ant-motion-ease-in-out-circ` |
| `motionEaseInQuint` | 预设动效曲率 | `string` | <span class="design-token-motion-value"><svg class="design-token-motion-curve" width="180" height="180" viewBox="0 0 180 180" role="img" aria-label="Cubic bezier motion curve cubic-bezier(0.755, 0.05, 0.855, 0.06)"><title>Cubic Bezier Visualizer</title><defs><pattern id="global-token-motion-motionEaseInQuint" width="36" height="36" patternUnits="userSpaceOnUse"><path d="M 0 0 H 36 M 0 0 V 36 M 36 0 V 36 M 0 36 H 36" stroke="var(--ant-color-border-secondary, #f0f0f0)" stroke-width="2" shape-rendering="crispEdges" /></pattern></defs><rect width="180" height="180" fill="var(--ant-color-bg-container, #fff)" /><rect width="180" height="180" fill="url(#global-token-motion-motionEaseInQuint)" /><path class="design-token-motion-path" d="M 0 180 C 135.9 171, 153.9 169.2, 180 0" /><path class="design-token-motion-control" d="M 0 180 L 135.9 171 L 153.9 169.2 L 180 0" /><circle class="design-token-motion-point-end" cx="135.9" cy="171" r="5" /><circle class="design-token-motion-point-start" cx="153.9" cy="169.2" r="5" /></svg><code>cubic-bezier(0.755, 0.05, 0.855, 0.06)</code></span> | `--ant-motion-ease-in-quint` |
| `motionEaseOut` | 预设动效曲率 | `string` | <span class="design-token-motion-value"><svg class="design-token-motion-curve" width="180" height="180" viewBox="0 0 180 180" role="img" aria-label="Cubic bezier motion curve cubic-bezier(0.215, 0.61, 0.355, 1)"><title>Cubic Bezier Visualizer</title><defs><pattern id="global-token-motion-motionEaseOut" width="36" height="36" patternUnits="userSpaceOnUse"><path d="M 0 0 H 36 M 0 0 V 36 M 36 0 V 36 M 0 36 H 36" stroke="var(--ant-color-border-secondary, #f0f0f0)" stroke-width="2" shape-rendering="crispEdges" /></pattern></defs><rect width="180" height="180" fill="var(--ant-color-bg-container, #fff)" /><rect width="180" height="180" fill="url(#global-token-motion-motionEaseOut)" /><path class="design-token-motion-path" d="M 0 180 C 38.7 70.2, 63.9 0, 180 0" /><path class="design-token-motion-control" d="M 0 180 L 38.7 70.2 L 63.9 0 L 180 0" /><circle class="design-token-motion-point-end" cx="38.7" cy="70.2" r="5" /><circle class="design-token-motion-point-start" cx="63.9" cy="0" r="5" /></svg><code>cubic-bezier(0.215, 0.61, 0.355, 1)</code></span> | `--ant-motion-ease-out` |
| `motionEaseOutBack` | 预设动效曲率 | `string` | <span class="design-token-motion-value"><svg class="design-token-motion-curve" width="180" height="180" viewBox="0 0 180 180" role="img" aria-label="Cubic bezier motion curve cubic-bezier(0.12, 0.4, 0.29, 1.46)"><title>Cubic Bezier Visualizer</title><defs><pattern id="global-token-motion-motionEaseOutBack" width="36" height="36" patternUnits="userSpaceOnUse"><path d="M 0 0 H 36 M 0 0 V 36 M 36 0 V 36 M 0 36 H 36" stroke="var(--ant-color-border-secondary, #f0f0f0)" stroke-width="2" shape-rendering="crispEdges" /></pattern></defs><rect width="180" height="180" fill="var(--ant-color-bg-container, #fff)" /><rect width="180" height="180" fill="url(#global-token-motion-motionEaseOutBack)" /><path class="design-token-motion-path" d="M 0 180 C 21.6 108, 52.2 -82.8, 180 0" /><path class="design-token-motion-control" d="M 0 180 L 21.6 108 L 52.2 -82.8 L 180 0" /><circle class="design-token-motion-point-end" cx="21.6" cy="108" r="5" /><circle class="design-token-motion-point-start" cx="52.2" cy="-82.8" r="5" /></svg><code>cubic-bezier(0.12, 0.4, 0.29, 1.46)</code></span> | `--ant-motion-ease-out-back` |
| `motionEaseOutCirc` | 预设动效曲率 | `string` | <span class="design-token-motion-value"><svg class="design-token-motion-curve" width="180" height="180" viewBox="0 0 180 180" role="img" aria-label="Cubic bezier motion curve cubic-bezier(0.08, 0.82, 0.17, 1)"><title>Cubic Bezier Visualizer</title><defs><pattern id="global-token-motion-motionEaseOutCirc" width="36" height="36" patternUnits="userSpaceOnUse"><path d="M 0 0 H 36 M 0 0 V 36 M 36 0 V 36 M 0 36 H 36" stroke="var(--ant-color-border-secondary, #f0f0f0)" stroke-width="2" shape-rendering="crispEdges" /></pattern></defs><rect width="180" height="180" fill="var(--ant-color-bg-container, #fff)" /><rect width="180" height="180" fill="url(#global-token-motion-motionEaseOutCirc)" /><path class="design-token-motion-path" d="M 0 180 C 14.4 32.4, 30.6 0, 180 0" /><path class="design-token-motion-control" d="M 0 180 L 14.4 32.4 L 30.6 0 L 180 0" /><circle class="design-token-motion-point-end" cx="14.4" cy="32.4" r="5" /><circle class="design-token-motion-point-start" cx="30.6" cy="0" r="5" /></svg><code>cubic-bezier(0.08, 0.82, 0.17, 1)</code></span> | `--ant-motion-ease-out-circ` |
| `motionEaseOutQuint` | 预设动效曲率 | `string` | <span class="design-token-motion-value"><svg class="design-token-motion-curve" width="180" height="180" viewBox="0 0 180 180" role="img" aria-label="Cubic bezier motion curve cubic-bezier(0.23, 1, 0.32, 1)"><title>Cubic Bezier Visualizer</title><defs><pattern id="global-token-motion-motionEaseOutQuint" width="36" height="36" patternUnits="userSpaceOnUse"><path d="M 0 0 H 36 M 0 0 V 36 M 36 0 V 36 M 0 36 H 36" stroke="var(--ant-color-border-secondary, #f0f0f0)" stroke-width="2" shape-rendering="crispEdges" /></pattern></defs><rect width="180" height="180" fill="var(--ant-color-bg-container, #fff)" /><rect width="180" height="180" fill="url(#global-token-motion-motionEaseOutQuint)" /><path class="design-token-motion-path" d="M 0 180 C 41.4 0, 57.6 0, 180 0" /><path class="design-token-motion-control" d="M 0 180 L 41.4 0 L 57.6 0 L 180 0" /><circle class="design-token-motion-point-end" cx="41.4" cy="0" r="5" /><circle class="design-token-motion-point-start" cx="57.6" cy="0" r="5" /></svg><code>cubic-bezier(0.23, 1, 0.32, 1)</code></span> | `--ant-motion-ease-out-quint` |
| `motionUnit` | 用于控制动画时长的变化单位 | `number` | <code>0.1</code> | `--ant-motion-unit` |
| `opacityImage` | 控制图片不透明度 | `number` | <code>1</code> | `--ant-opacity-image` |
| `orange` | 预设orange颜色 | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#FA8C16" aria-hidden="true"></span><code>#FA8C16</code></span> | `--ant-orange` |
| `pink` | 预设pink颜色 | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#EB2F96" aria-hidden="true"></span><code>#EB2F96</code></span> | `--ant-pink` |
| `purple` | 预设purple颜色 | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#722ED1" aria-hidden="true"></span><code>#722ED1</code></span> | `--ant-purple` |
| `red` | 预设red颜色 | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#F5222D" aria-hidden="true"></span><code>#F5222D</code></span> | `--ant-red` |
| `sizePopupArrow` | 组件箭头的尺寸 | `number` | <code>16</code> | `--ant-size-popup-arrow` |
| `sizeStep` | 用于控制组件尺寸的基础步长，尺寸步长结合尺寸变化单位，就可以派生各种尺寸梯度。通过调整步长即可得到不同的布局模式，例如 V5 紧凑模式下的尺寸步长为 2 | `number` | <code>4</code> | `--ant-size-step` |
| `sizeUnit` | 用于控制组件尺寸的变化单位，在 Ant Design 中我们的基础单位为 4 ，便于更加细致地控制尺寸梯度 | `number` | <code>4</code> | `--ant-size-unit` |
| `volcano` | 预设volcano颜色 | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#FA541C" aria-hidden="true"></span><code>#FA541C</code></span> | `--ant-volcano` |
| `wireframe` | 用于将组件的视觉效果变为线框化，如果需要使用 V4 的效果，需要开启配置项 | `boolean` | <code>false</code> | `--ant-wireframe` |
| `yellow` | 预设yellow颜色 | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#FADB14" aria-hidden="true"></span><code>#FADB14</code></span> | `--ant-yellow` |
| `zIndexBase` | 所有组件的基础 Z 轴值，用于一些悬浮类的组件的可以基于该值 Z 轴控制层级，例如 BackTop、 Affix 等 | `number` | <code>0</code> | `--ant-z-index-base` |
| `zIndexPopupBase` | 浮层类组件的基础 Z 轴值，用于一些悬浮类的组件的可以基于该值 Z 轴控制层级，例如 FloatButton、 Affix、Modal 等 | `number` | <code>1000</code> | `--ant-z-index-popup-base` |

### Map（派生）

| Token 名称 | 说明 | 类型 | 默认值 | CSS 变量 |
| --- | --- | --- | --- | --- |
| `borderRadiusLG` | LG号圆角，用于组件中的一些大圆角，如 Card、Modal 等一些组件样式。 | `number` | <code>8</code> | `--ant-border-radius-lg` |
| `borderRadiusOuter` | 外部圆角 | `number` | <code>4</code> | `--ant-border-radius-outer` |
| `borderRadiusSM` | SM号圆角，用于组件小尺寸下的圆角，如 Button、Input、Select 等输入类控件在 small size 下的圆角 | `number` | <code>4</code> | `--ant-border-radius-sm` |
| `borderRadiusXS` | XS号圆角，用于组件中的一些小圆角，如 Segmented 、Arrow 等一些内部圆角的组件样式中。 | `number` | <code>2</code> | `--ant-border-radius-xs` |
| `colorBgBlur` | 控制毛玻璃容器的背景色，通常为透明色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:transparent" aria-hidden="true"></span><code>transparent</code></span> | `--ant-color-bg-blur` |
| `colorBgContainer` | 组件的容器背景色，例如：默认按钮、输入框等。务必不要将其与 `colorBgElevated` 混淆。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ffffff" aria-hidden="true"></span><code>#ffffff</code></span> | `--ant-color-bg-container` |
| `colorBgElevated` | 浮层容器背景色，在暗色模式下该 token 的色值会比 `colorBgContainer` 要亮一些。例如：模态框、弹出框、菜单等。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ffffff" aria-hidden="true"></span><code>#ffffff</code></span> | `--ant-color-bg-elevated` |
| `colorBgLayout` | 该色用于页面整体布局的背景色，只有需要在页面中处于 B1 的视觉层级时才会使用该 token，其他用法都是错误的 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#f5f5f5" aria-hidden="true"></span><code>#f5f5f5</code></span> | `--ant-color-bg-layout` |
| `colorBgMask` | 浮层的背景蒙层颜色，用于遮罩浮层下面的内容，Modal、Drawer、Image 等组件的蒙层使用的是该 token | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.45)" aria-hidden="true"></span><code>rgba(0,0,0,0.45)</code></span> | `--ant-color-bg-mask` |
| `colorBgSolid` | 实心的背景颜色，目前只用在默认实心按钮背景色上。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgb(0,0,0)" aria-hidden="true"></span><code>rgb(0,0,0)</code></span> | `--ant-color-bg-solid` |
| `colorBgSolidActive` | 实心的背景颜色激活态，目前只用在默认实心按钮的 active 效果。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.95)" aria-hidden="true"></span><code>rgba(0,0,0,0.95)</code></span> | `--ant-color-bg-solid-active` |
| `colorBgSolidHover` | 实心的背景颜色悬浮态，目前只用在默认实心按钮的 hover 效果。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.75)" aria-hidden="true"></span><code>rgba(0,0,0,0.75)</code></span> | `--ant-color-bg-solid-hover` |
| `colorBgSpotlight` | 该色用于引起用户强烈关注注意的背景色，目前只用在 Tooltip 的背景色上。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.85)" aria-hidden="true"></span><code>rgba(0,0,0,0.85)</code></span> | `--ant-color-bg-spotlight` |
| `colorBorder` | 默认使用的边框颜色, 用于分割不同的元素，例如：表单的分割线、卡片的分割线等。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#d9d9d9" aria-hidden="true"></span><code>#d9d9d9</code></span> | `--ant-color-border` |
| `colorBorderDisabled` | 控制元素在禁用状态下的边框颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#d9d9d9" aria-hidden="true"></span><code>#d9d9d9</code></span> | `--ant-color-border-disabled` |
| `colorBorderSecondary` | 比默认使用的边框色要浅一级，此颜色和 colorSplit 的颜色一致。使用的是实色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#f0f0f0" aria-hidden="true"></span><code>#f0f0f0</code></span> | `--ant-color-border-secondary` |
| `colorErrorActive` | 错误色的深色激活态 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#d9363e" aria-hidden="true"></span><code>#d9363e</code></span> | `--ant-color-error-active` |
| `colorErrorBg` | 错误色的浅色背景颜色 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#fff2f0" aria-hidden="true"></span><code>#fff2f0</code></span> | `--ant-color-error-bg` |
| `colorErrorBgActive` | 错误色的浅色背景色激活态 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ffccc7" aria-hidden="true"></span><code>#ffccc7</code></span> | `--ant-color-error-bg-active` |
| `colorErrorBgFilledHover` | 错误色的浅色填充背景色悬浮态，目前只用在危险填充按钮的 hover 效果。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ffdfdc" aria-hidden="true"></span><code>#ffdfdc</code></span> | `--ant-color-error-bg-filled-hover` |
| `colorErrorBgHover` | 错误色的浅色背景色悬浮态 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#fff1f0" aria-hidden="true"></span><code>#fff1f0</code></span> | `--ant-color-error-bg-hover` |
| `colorErrorBorder` | 错误色的描边色 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ffccc7" aria-hidden="true"></span><code>#ffccc7</code></span> | `--ant-color-error-border` |
| `colorErrorBorderHover` | 错误色的描边色悬浮态 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ffa39e" aria-hidden="true"></span><code>#ffa39e</code></span> | `--ant-color-error-border-hover` |
| `colorErrorHover` | 错误色的深色悬浮态 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ff7875" aria-hidden="true"></span><code>#ff7875</code></span> | `--ant-color-error-hover` |
| `colorErrorText` | 错误色的文本默认态 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ff4d4f" aria-hidden="true"></span><code>#ff4d4f</code></span> | `--ant-color-error-text` |
| `colorErrorTextActive` | 错误色的文本激活态 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#d9363e" aria-hidden="true"></span><code>#d9363e</code></span> | `--ant-color-error-text-active` |
| `colorErrorTextHover` | 错误色的文本悬浮态 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ff7875" aria-hidden="true"></span><code>#ff7875</code></span> | `--ant-color-error-text-hover` |
| `colorFill` | 最深的填充色，用于拉开与二、三级填充色的区分度，目前只用在 Slider 的 hover 效果。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.15)" aria-hidden="true"></span><code>rgba(0,0,0,0.15)</code></span> | `--ant-color-fill` |
| `colorFillQuaternary` | 最弱一级的填充色，适用于不易引起注意的色块，例如斑马纹、区分边界的色块等。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.02)" aria-hidden="true"></span><code>rgba(0,0,0,0.02)</code></span> | `--ant-color-fill-quaternary` |
| `colorFillSecondary` | 二级填充色可以较为明显地勾勒出元素形体，如 Rate、Skeleton 等。也可以作为三级填充色的 Hover 状态，如 Table 等。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.06)" aria-hidden="true"></span><code>rgba(0,0,0,0.06)</code></span> | `--ant-color-fill-secondary` |
| `colorFillTertiary` | 三级填充色用于勾勒出元素形体的场景，如 Slider、Segmented 等。如无强调需求的情况下，建议使用三级填色作为默认填色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.04)" aria-hidden="true"></span><code>rgba(0,0,0,0.04)</code></span> | `--ant-color-fill-tertiary` |
| `colorInfoActive` | 信息色的深色激活态。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#0958d9" aria-hidden="true"></span><code>#0958d9</code></span> | `--ant-color-info-active` |
| `colorInfoBg` | 信息色的浅色背景颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#e6f4ff" aria-hidden="true"></span><code>#e6f4ff</code></span> | `--ant-color-info-bg` |
| `colorInfoBgHover` | 信息色的浅色背景色悬浮态。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#bae0ff" aria-hidden="true"></span><code>#bae0ff</code></span> | `--ant-color-info-bg-hover` |
| `colorInfoBorder` | 信息色的描边色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#91caff" aria-hidden="true"></span><code>#91caff</code></span> | `--ant-color-info-border` |
| `colorInfoBorderHover` | 信息色的描边色悬浮态。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#69b1ff" aria-hidden="true"></span><code>#69b1ff</code></span> | `--ant-color-info-border-hover` |
| `colorInfoHover` | 信息色的深色悬浮态。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#69b1ff" aria-hidden="true"></span><code>#69b1ff</code></span> | `--ant-color-info-hover` |
| `colorInfoText` | 信息色的文本默认态。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#1677ff" aria-hidden="true"></span><code>#1677ff</code></span> | `--ant-color-info-text` |
| `colorInfoTextActive` | 信息色的文本激活态。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#0958d9" aria-hidden="true"></span><code>#0958d9</code></span> | `--ant-color-info-text-active` |
| `colorInfoTextHover` | 信息色的文本悬浮态。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#4096ff" aria-hidden="true"></span><code>#4096ff</code></span> | `--ant-color-info-text-hover` |
| `colorLinkActive` | 控制超链接被点击时的颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#0958d9" aria-hidden="true"></span><code>#0958d9</code></span> | `--ant-color-link-active` |
| `colorLinkHover` | 控制超链接悬浮时的颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#69b1ff" aria-hidden="true"></span><code>#69b1ff</code></span> | `--ant-color-link-hover` |
| `colorPrimaryActive` | 主色梯度下的深色激活态。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#0958d9" aria-hidden="true"></span><code>#0958d9</code></span> | `--ant-color-primary-active` |
| `colorPrimaryBg` | 主色浅色背景颜色，一般用于视觉层级较弱的选中状态。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#e6f4ff" aria-hidden="true"></span><code>#e6f4ff</code></span> | `--ant-color-primary-bg` |
| `colorPrimaryBgHover` | 与主色浅色背景颜色相对应的悬浮态颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#bae0ff" aria-hidden="true"></span><code>#bae0ff</code></span> | `--ant-color-primary-bg-hover` |
| `colorPrimaryBorder` | 主色梯度下的描边用色，用在 Slider 等组件的描边上。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#91caff" aria-hidden="true"></span><code>#91caff</code></span> | `--ant-color-primary-border` |
| `colorPrimaryBorderHover` | 主色梯度下的描边用色的悬浮态，Slider 、Button 等组件的描边 Hover 时会使用。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#69b1ff" aria-hidden="true"></span><code>#69b1ff</code></span> | `--ant-color-primary-border-hover` |
| `colorPrimaryHover` | 主色梯度下的悬浮态。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#4096ff" aria-hidden="true"></span><code>#4096ff</code></span> | `--ant-color-primary-hover` |
| `colorPrimaryText` | 主色梯度下的文本颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#1677ff" aria-hidden="true"></span><code>#1677ff</code></span> | `--ant-color-primary-text` |
| `colorPrimaryTextActive` | 主色梯度下的文本激活态。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#0958d9" aria-hidden="true"></span><code>#0958d9</code></span> | `--ant-color-primary-text-active` |
| `colorPrimaryTextHover` | 主色梯度下的文本悬浮态。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#4096ff" aria-hidden="true"></span><code>#4096ff</code></span> | `--ant-color-primary-text-hover` |
| `colorSuccessActive` | 成功色的深色激活态 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#389e0d" aria-hidden="true"></span><code>#389e0d</code></span> | `--ant-color-success-active` |
| `colorSuccessBg` | 成功色的浅色背景颜色，用于 Tag 和 Alert 的成功态背景色 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#f6ffed" aria-hidden="true"></span><code>#f6ffed</code></span> | `--ant-color-success-bg` |
| `colorSuccessBgHover` | 成功色浅色背景颜色，一般用于视觉层级较弱的选中状态，不过 antd 目前没有使用到该 token | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#d9f7be" aria-hidden="true"></span><code>#d9f7be</code></span> | `--ant-color-success-bg-hover` |
| `colorSuccessBorder` | 成功色的描边色，用于 Tag 和 Alert 的成功态描边色 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#b7eb8f" aria-hidden="true"></span><code>#b7eb8f</code></span> | `--ant-color-success-border` |
| `colorSuccessBorderHover` | 成功色的描边色悬浮态 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#95de64" aria-hidden="true"></span><code>#95de64</code></span> | `--ant-color-success-border-hover` |
| `colorSuccessHover` | 成功色的深色悬浮态 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#95de64" aria-hidden="true"></span><code>#95de64</code></span> | `--ant-color-success-hover` |
| `colorSuccessText` | 成功色的文本默认态 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#52c41a" aria-hidden="true"></span><code>#52c41a</code></span> | `--ant-color-success-text` |
| `colorSuccessTextActive` | 成功色的文本激活态 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#389e0d" aria-hidden="true"></span><code>#389e0d</code></span> | `--ant-color-success-text-active` |
| `colorSuccessTextHover` | 成功色的文本悬浮态 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#73d13d" aria-hidden="true"></span><code>#73d13d</code></span> | `--ant-color-success-text-hover` |
| `colorText` | 最深的文本色。为了符合W3C标准，默认的文本颜色使用了该色，同时这个颜色也是最深的中性色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.88)" aria-hidden="true"></span><code>rgba(0,0,0,0.88)</code></span> | `--ant-color-text` |
| `colorTextQuaternary` | 第四级文本色是最浅的文本色，例如表单的输入提示文本、禁用色文本等。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.25)" aria-hidden="true"></span><code>rgba(0,0,0,0.25)</code></span> | `--ant-color-text-quaternary` |
| `colorTextSecondary` | 作为第二梯度的文本色，一般用在不那么需要强化文本颜色的场景，例如 Label 文本、Menu 的文本选中态等场景。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.65)" aria-hidden="true"></span><code>rgba(0,0,0,0.65)</code></span> | `--ant-color-text-secondary` |
| `colorTextTertiary` | 第三级文本色一般用于描述性文本，例如表单的中的补充说明文本、列表的描述性文本等场景。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.45)" aria-hidden="true"></span><code>rgba(0,0,0,0.45)</code></span> | `--ant-color-text-tertiary` |
| `colorWarningActive` | 警戒色的深色激活态 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#d48806" aria-hidden="true"></span><code>#d48806</code></span> | `--ant-color-warning-active` |
| `colorWarningBg` | 警戒色的浅色背景颜色 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#fffbe6" aria-hidden="true"></span><code>#fffbe6</code></span> | `--ant-color-warning-bg` |
| `colorWarningBgHover` | 警戒色的浅色背景色悬浮态 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#fff1b8" aria-hidden="true"></span><code>#fff1b8</code></span> | `--ant-color-warning-bg-hover` |
| `colorWarningBorder` | 警戒色的描边色 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ffe58f" aria-hidden="true"></span><code>#ffe58f</code></span> | `--ant-color-warning-border` |
| `colorWarningBorderHover` | 警戒色的描边色悬浮态 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ffd666" aria-hidden="true"></span><code>#ffd666</code></span> | `--ant-color-warning-border-hover` |
| `colorWarningHover` | 警戒色的深色悬浮态 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ffd666" aria-hidden="true"></span><code>#ffd666</code></span> | `--ant-color-warning-hover` |
| `colorWarningText` | 警戒色的文本默认态 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#faad14" aria-hidden="true"></span><code>#faad14</code></span> | `--ant-color-warning-text` |
| `colorWarningTextActive` | 警戒色的文本激活态 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#d48806" aria-hidden="true"></span><code>#d48806</code></span> | `--ant-color-warning-text-active` |
| `colorWarningTextHover` | 警戒色的文本悬浮态 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ffc53d" aria-hidden="true"></span><code>#ffc53d</code></span> | `--ant-color-warning-text-hover` |
| `colorWhite` | 不随主题变化的纯白色 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#fff" aria-hidden="true"></span><code>#fff</code></span> | `--ant-color-white` |
| `controlHeightLG` | 较高的组件高度 | `number` | <code>40</code> | `--ant-control-height-lg` |
| `controlHeightSM` | 较小的组件高度 | `number` | <code>24</code> | `--ant-control-height-sm` |
| `controlHeightXS` | 更小的组件高度 | `number` | <code>16</code> | `--ant-control-height-xs` |
| `fontSizeHeading1` | H1 标签所使用的字号 | `string \| number` | <code>38</code> | `--ant-font-size-heading1` |
| `fontSizeHeading2` | h2 标签所使用的字号 | `string \| number` | <code>30</code> | `--ant-font-size-heading2` |
| `fontSizeHeading3` | h3 标签使用的字号 | `string \| number` | <code>24</code> | `--ant-font-size-heading3` |
| `fontSizeHeading4` | h4 标签使用的字号 | `string \| number` | <code>20</code> | `--ant-font-size-heading4` |
| `fontSizeHeading5` | h5 标签使用的字号 | `string \| number` | <code>16</code> | `--ant-font-size-heading5` |
| `fontSizeLG` | 大号字体大小 | `number` | <code>16</code> | `--ant-font-size-lg` |
| `fontSizeSM` | 小号字体大小 | `number` | <code>12</code> | `--ant-font-size-sm` |
| `fontSizeXL` | 超大号字体大小 | `number` | <code>20</code> | `--ant-font-size-xl` |
| `lineHeight` | 文本行高 | `number` | <code>1.5714285714285714</code> | `--ant-line-height` |
| `lineHeightHeading1` | H1 标签所使用的行高 | `number` | <code>1.2105263157894737</code> | `--ant-line-height-heading1` |
| `lineHeightHeading2` | h2 标签所使用的行高 | `number` | <code>1.2666666666666666</code> | `--ant-line-height-heading2` |
| `lineHeightHeading3` | h3 标签所使用的行高 | `number` | <code>1.3333333333333333</code> | `--ant-line-height-heading3` |
| `lineHeightHeading4` | h4 标签所使用的行高 | `number` | <code>1.4</code> | `--ant-line-height-heading4` |
| `lineHeightHeading5` | h5 标签所使用的行高 | `number` | <code>1.5</code> | `--ant-line-height-heading5` |
| `lineHeightLG` | 大型文本行高 | `number` | <code>1.5</code> | `--ant-line-height-lg` |
| `lineHeightSM` | 小型文本行高 | `number` | <code>1.6666666666666667</code> | `--ant-line-height-sm` |
| `lineWidthBold` | 描边类组件的默认线宽，如 Button、Input、Select 等输入类控件。 | `number` | <code>2</code> | `--ant-line-width-bold` |
| `motionDurationFast` | 动效播放速度，快速。用于小型元素动画交互 | `string` | <code>0.1s</code> | `--ant-motion-duration-fast` |
| `motionDurationMid` | 动效播放速度，中速。用于中型元素动画交互 | `string` | <code>0.2s</code> | `--ant-motion-duration-mid` |
| `motionDurationSlow` | 动效播放速度，慢速。用于大型元素如面板动画交互 | `string` | <code>0.3s</code> | `--ant-motion-duration-slow` |
| `size` | 中等尺寸 | `number` | <code>16</code> | `--ant-size` |
| `sizeLG` | 大尺寸 | `number` | <code>24</code> | `--ant-size-lg` |
| `sizeMD` | 中大尺寸 | `number` | <code>20</code> | `--ant-size-md` |
| `sizeMS` | 与size大小相同，但在紧凑模式下可能更大 | `number` | <code>16</code> | `--ant-size-ms` |
| `sizeSM` | 中小尺寸 | `number` | <code>12</code> | `--ant-size-sm` |
| `sizeXL` | 超大尺寸 | `number` | <code>32</code> | `--ant-size-xl` |
| `sizeXS` | 小尺寸 | `number` | <code>8</code> | `--ant-size-xs` |
| `sizeXXL` | 最大尺寸 | `number` | <code>48</code> | `--ant-size-xxl` |
| `sizeXXS` | 最小尺寸 | `number` | <code>4</code> | `--ant-size-xxs` |

### Alias（语义别名）

| Token 名称 | 说明 | 类型 | 默认值 | CSS 变量 |
| --- | --- | --- | --- | --- |
| `boxShadow` | 控制元素阴影样式。 | `string` | <code>0 6px 16px 0 rgba(0,0,0,0.08), 0 3px 6px -4px rgba(0,0,0,0.12), 0 9px 28px 8px rgba(0,0,0,0.05)</code> | `--ant-box-shadow` |
| `boxShadowSecondary` | 控制元素二级阴影样式。 | `string` | <code>0 6px 16px 0 rgba(0,0,0,0.08), 0 3px 6px -4px rgba(0,0,0,0.12), 0 9px 28px 8px rgba(0,0,0,0.05)</code> | `--ant-box-shadow-secondary` |
| `boxShadowTertiary` | 控制元素三级盒子阴影样式。 | `string` | <code>0 1px 2px 0 rgba(0,0,0,0.05), 0 1px 6px -1px rgba(0,0,0,0.03), 0 2px 4px 0 rgba(0,0,0,0.03)</code> | `--ant-box-shadow-tertiary` |
| `colorBgContainerDisabled` | 控制容器在禁用状态下的背景色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.04)" aria-hidden="true"></span><code>rgba(0,0,0,0.04)</code></span> | `--ant-color-bg-container-disabled` |
| `colorBgTextActive` | 控制文本在激活状态下的背景色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.15)" aria-hidden="true"></span><code>rgba(0,0,0,0.15)</code></span> | `--ant-color-bg-text-active` |
| `colorBgTextHover` | 控制文本在悬停状态下的背景色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.06)" aria-hidden="true"></span><code>rgba(0,0,0,0.06)</code></span> | `--ant-color-bg-text-hover` |
| `colorBorderBg` | 控制元素背景边框的颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ffffff" aria-hidden="true"></span><code>#ffffff</code></span> | `--ant-color-border-bg` |
| `colorErrorAffix` | 控制表单控件前后缀在错误状态下的颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ff4d4f" aria-hidden="true"></span><code>#ff4d4f</code></span> | `--ant-color-error-affix` |
| `colorErrorOutline` | 控制输入组件错误状态下的外轮廓线颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(255,38,5,0.06)" aria-hidden="true"></span><code>rgba(255,38,5,0.06)</code></span> | `--ant-color-error-outline` |
| `colorFillAlter` | 控制元素替代背景色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.02)" aria-hidden="true"></span><code>rgba(0,0,0,0.02)</code></span> | `--ant-color-fill-alter` |
| `colorFillContent` | 控制内容区域的背景色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.06)" aria-hidden="true"></span><code>rgba(0,0,0,0.06)</code></span> | `--ant-color-fill-content` |
| `colorFillContentHover` | 控制内容区域背景色在鼠标悬停时的样式。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.15)" aria-hidden="true"></span><code>rgba(0,0,0,0.15)</code></span> | `--ant-color-fill-content-hover` |
| `colorHighlight` | 控制页面元素高亮时的颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ff4d4f" aria-hidden="true"></span><code>#ff4d4f</code></span> | `--ant-color-highlight` |
| `colorIcon` | 控制弱操作图标的颜色，例如 allowClear 或 Alert 关闭按钮。  * | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.45)" aria-hidden="true"></span><code>rgba(0,0,0,0.45)</code></span> | `--ant-color-icon` |
| `colorIconHover` | 控制弱操作图标在悬浮状态下的颜色，例如 allowClear 或 Alert 关闭按钮。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.88)" aria-hidden="true"></span><code>rgba(0,0,0,0.88)</code></span> | `--ant-color-icon-hover` |
| `colorSplit` | 用于作为分割线的颜色，此颜色和 colorBorderSecondary 的颜色一致，但是用的是透明色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(5,5,5,0.06)" aria-hidden="true"></span><code>rgba(5,5,5,0.06)</code></span> | `--ant-color-split` |
| `colorTextDescription` | 控制文本描述字体颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.45)" aria-hidden="true"></span><code>rgba(0,0,0,0.45)</code></span> | `--ant-color-text-description` |
| `colorTextDisabled` | 控制禁用状态下的字体颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.25)" aria-hidden="true"></span><code>rgba(0,0,0,0.25)</code></span> | `--ant-color-text-disabled` |
| `colorTextHeading` | 控制标题字体颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.88)" aria-hidden="true"></span><code>rgba(0,0,0,0.88)</code></span> | `--ant-color-text-heading` |
| `colorTextLabel` | 控制文本标签字体颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.65)" aria-hidden="true"></span><code>rgba(0,0,0,0.65)</code></span> | `--ant-color-text-label` |
| `colorTextLightSolid` | 控制带背景色的文本，例如 Primary Button 组件中的文本高亮颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#fff" aria-hidden="true"></span><code>#fff</code></span> | `--ant-color-text-light-solid` |
| `colorTextPlaceholder` | 控制占位文本的颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.25)" aria-hidden="true"></span><code>rgba(0,0,0,0.25)</code></span> | `--ant-color-text-placeholder` |
| `colorWarningAffix` | 控制表单控件前后缀在警告状态下的颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#faad14" aria-hidden="true"></span><code>#faad14</code></span> | `--ant-color-warning-affix` |
| `colorWarningOutline` | 控制输入组件警告状态下的外轮廓线颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(255,215,5,0.1)" aria-hidden="true"></span><code>rgba(255,215,5,0.1)</code></span> | `--ant-color-warning-outline` |
| `controlInteractiveSize` | 控制组件的交互大小。 | `number` | <code>16</code> | `--ant-control-interactive-size` |
| `controlItemBgActive` | 控制组件项在激活状态下的背景颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#e6f4ff" aria-hidden="true"></span><code>#e6f4ff</code></span> | `--ant-control-item-bg-active` |
| `controlItemBgActiveDisabled` | 控制组件项在禁用状态下的激活背景颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.15)" aria-hidden="true"></span><code>rgba(0,0,0,0.15)</code></span> | `--ant-control-item-bg-active-disabled` |
| `controlItemBgActiveHover` | 控制组件项在鼠标悬浮且激活状态下的背景颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#bae0ff" aria-hidden="true"></span><code>#bae0ff</code></span> | `--ant-control-item-bg-active-hover` |
| `controlItemBgHover` | 控制组件项在鼠标悬浮时的背景颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.04)" aria-hidden="true"></span><code>rgba(0,0,0,0.04)</code></span> | `--ant-control-item-bg-hover` |
| `controlOutline` | 控制输入组件的外轮廓线颜色。 | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(5,145,255,0.1)" aria-hidden="true"></span><code>rgba(5,145,255,0.1)</code></span> | `--ant-control-outline` |
| `controlOutlineWidth` | 控制输入组件的外轮廓线宽度。 | `number` | <code>2</code> | `--ant-control-outline-width` |
| `controlPaddingHorizontal` | 控制元素水平内间距。 | `number` | <code>12</code> | `--ant-control-padding-horizontal` |
| `controlPaddingHorizontalSM` | 控制元素中小尺寸水平内间距。 | `number` | <code>8</code> | `--ant-control-padding-horizontal-sm` |
| `fontSizeIcon` | 控制选择器、级联选择器等中的操作图标字体大小。正常情况下与 fontSizeSM 相同。 | `number` | <code>12</code> | `--ant-font-size-icon` |
| `fontWeightStrong` | 控制标题类组件（如 h1、h2、h3）或选中项的字体粗细。 | `number` | <code>600</code> | `--ant-font-weight-strong` |
| `lineWidthFocus` | 控制线条的宽度，当组件处于聚焦态时。 | `number` | <code>3</code> | `--ant-line-width-focus` |
| `linkDecoration` | 控制链接文本的装饰样式。 | `TextDecoration<string \| number> \| undefined` | <code>none</code> | `--ant-link-decoration` |
| `linkFocusDecoration` | 控制链接聚焦时文本的装饰样式。 | `TextDecoration<string \| number> \| undefined` | <code>none</code> | `--ant-link-focus-decoration` |
| `linkHoverDecoration` | 控制链接鼠标悬浮时文本的装饰样式。 | `TextDecoration<string \| number> \| undefined` | <code>none</code> | `--ant-link-hover-decoration` |
| `margin` | 控制元素外边距，中等尺寸。 | `number` | <code>16</code> | `--ant-margin` |
| `marginLG` | 控制元素外边距，大尺寸。 | `number` | <code>24</code> | `--ant-margin-lg` |
| `marginMD` | 控制元素外边距，中大尺寸。 | `number` | <code>20</code> | `--ant-margin-md` |
| `marginSM` | 控制元素外边距，中小尺寸。 | `number` | <code>12</code> | `--ant-margin-sm` |
| `marginXL` | 控制元素外边距，超大尺寸。 | `number` | <code>32</code> | `--ant-margin-xl` |
| `marginXS` | 控制元素外边距，小尺寸。 | `number` | <code>8</code> | `--ant-margin-xs` |
| `marginXXL` | 控制元素外边距，最大尺寸。 | `number` | <code>48</code> | `--ant-margin-xxl` |
| `marginXXS` | 控制元素外边距，最小尺寸。 | `number` | <code>4</code> | `--ant-margin-xxs` |
| `opacityLoading` | 控制加载状态的透明度。 | `number` | <code>0.65</code> | `--ant-opacity-loading` |
| `padding` | 控制元素的内间距。 | `number` | <code>16</code> | `--ant-padding` |
| `paddingContentHorizontal` | 控制内容元素水平内间距。 | `number` | <code>16</code> | `--ant-padding-content-horizontal` |
| `paddingContentHorizontalLG` | 控制内容元素水平内间距，适用于大屏幕设备。 | `number` | <code>24</code> | `--ant-padding-content-horizontal-lg` |
| `paddingContentHorizontalSM` | 控制内容元素水平内间距，适用于小屏幕设备。 | `number` | <code>16</code> | `--ant-padding-content-horizontal-sm` |
| `paddingContentVertical` | 控制内容元素垂直内间距。 | `number` | <code>12</code> | `--ant-padding-content-vertical` |
| `paddingContentVerticalLG` | 控制内容元素垂直内间距，适用于大屏幕设备。 | `number` | <code>16</code> | `--ant-padding-content-vertical-lg` |
| `paddingContentVerticalSM` | 控制内容元素垂直内间距，适用于小屏幕设备。 | `number` | <code>8</code> | `--ant-padding-content-vertical-sm` |
| `paddingLG` | 控制元素的大内间距。 | `number` | <code>24</code> | `--ant-padding-lg` |
| `paddingMD` | 控制元素的中等内间距。 | `number` | <code>20</code> | `--ant-padding-md` |
| `paddingSM` | 控制元素的小内间距。 | `number` | <code>12</code> | `--ant-padding-sm` |
| `paddingXL` | 控制元素的特大内间距。 | `number` | <code>32</code> | `--ant-padding-xl` |
| `paddingXS` | 控制元素的特小内间距。 | `number` | <code>8</code> | `--ant-padding-xs` |
| `paddingXXS` | 控制元素的极小内间距。 | `number` | <code>4</code> | `--ant-padding-xxs` |
| `screenLG` | 控制大屏幕的屏幕宽度。 | `number` | <code>992</code> | `--ant-screen-lg` |
| `screenLGMax` | 控制大屏幕的最大宽度。 | `number` | <code>1199</code> | `--ant-screen-lg-max` |
| `screenLGMin` | 控制大屏幕的最小宽度。 | `number` | <code>992</code> | `--ant-screen-lg-min` |
| `screenMD` | 控制中等屏幕的屏幕宽度。 | `number` | <code>768</code> | `--ant-screen-md` |
| `screenMDMax` | 控制中等屏幕的最大宽度。 | `number` | <code>991</code> | `--ant-screen-md-max` |
| `screenMDMin` | 控制中等屏幕的最小宽度。 | `number` | <code>768</code> | `--ant-screen-md-min` |
| `screenSM` | 控制小屏幕的屏幕宽度。 | `number` | <code>576</code> | `--ant-screen-sm` |
| `screenSMMax` | 控制小屏幕的最大宽度。 | `number` | <code>767</code> | `--ant-screen-sm-max` |
| `screenSMMin` | 控制小屏幕的最小宽度。 | `number` | <code>576</code> | `--ant-screen-sm-min` |
| `screenXL` | 控制超大屏幕的屏幕宽度。 | `number` | <code>1200</code> | `--ant-screen-xl` |
| `screenXLMax` | 控制超大屏幕的最大宽度。 | `number` | <code>1599</code> | `--ant-screen-xl-max` |
| `screenXLMin` | 控制超大屏幕的最小宽度。 | `number` | <code>1200</code> | `--ant-screen-xl-min` |
| `screenXS` | 控制超小屏幕的屏幕宽度。 | `number` | <code>480</code> | `--ant-screen-xs` |
| `screenXSMax` | 控制超小屏幕的最大宽度。 | `number` | <code>575</code> | `--ant-screen-xs-max` |
| `screenXSMin` | 控制超小屏幕的最小宽度。 | `number` | <code>480</code> | `--ant-screen-xs-min` |
| `screenXXL` | 控制超超大屏幕的屏幕宽度。 | `number` | <code>1600</code> | `--ant-screen-xxl` |
| `screenXXLMax` | 控制超超大屏幕的最大宽度。 | `number` | <code>1919</code> | `--ant-screen-xxl-max` |
| `screenXXLMin` | 控制超超大屏幕的最小宽度。 | `number` | <code>1600</code> | `--ant-screen-xxl-min` |
| `screenXXXL` | 控制超超超大屏幕的屏幕宽度。 | `number` | <code>1920</code> | `--ant-screen-xxxl` |
| `screenXXXLMin` | 控制超超超大屏幕的最小宽度。 | `number` | <code>1920</code> | `--ant-screen-xxxl-min` |
<!-- END GENERATED GLOBAL TOKEN REFERENCE -->
