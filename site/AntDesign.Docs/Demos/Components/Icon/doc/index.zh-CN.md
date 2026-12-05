---
category: Components
type: 通用
title: Icon
subtitle: 图标
cover: https://gw.alipayobjects.com/zos/alicdn/rrwbSt3FQ/Icon.svg
cols: 1
---

语义化的矢量图形。

## API

### 通用图标 {#common-icon}

| 参数 | 说明 | 类型 | 默认值 | 版本 | [全局配置](/zh-CN/components/configprovider#api) |
| --- | --- | --- | --- | --- | --- |
| className | Icon 的 className | string | - |  | × |
| rotate | 图标旋转角度（IE9 中无效） | number | - |  | × |
| spin | 是否旋转图标并显示动画 | boolean | false |  | × |
| style | 图标的样式属性，例如 `fontSize` 和 `color` | CSSProperties | - |  | × |
| `twoToneColor` | 仅双色图标支持。指定主色，也可同时指定主色和次色 | string \| [string, string] | - |  | × |

生成图标的名称使用与 React 相同的主题后缀：`Outlined`、`Filled` 和 `TwoTone`。编译时已知图标时可使用具名组件；需要在运行时选择图标时，可通过 `Icon` 的 `Type` 和 `Theme` 指定。

```razor
@using AntDesign.Icons

<Space>
    <StarOutlined />
    <StarFilled />
    <StarTwoTone TwoToneColor="#eb2f96" />
</Space>
```

<details class="docs-blazor-api"><summary>Blazor 特有及继承参数</summary>

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| Alt | 图标备用文本 | string | - |
| AriaLabel | `aria-label` 属性值 | string | - |
| Id | 应用于图标包装元素的 ID | string | - |
| AdditionalAttributes | 应用于图标包装元素的额外 HTML 属性，例如 `data-*` 属性 | `IReadOnlyDictionary<string, object>` | - |
| Fill | SVG 填充色 | string | `currentColor` |
| Height | SVG 高度 | string | `1em` |
| OnClick | 点击回调 | `EventCallback<MouseEventArgs>` | - |
| OnKeyDown | 交互式图标的按键回调 | `EventCallback<KeyboardEventArgs>` | - |
| Role | SVG 包装元素的 role；设为空字符串可从辅助技术中隐藏 | string | `img` |
| StopPropagation | 是否阻止点击事件冒泡 | bool | false |
| TabIndex | 包装元素的 `tabindex` 值 | string | - |
| Theme | 图标主题 | `IconThemeType` | `Outline` |
| TwoToneSecondaryColor | 可选的显式次色；设置后不再计算次色 | string | - |
| Type | 要渲染的生成图标名称 | string | - |
| Width | SVG 宽度 | string | `1em` |

</details>

### 自定义图标 {#custom-icon}

使用 `Component` 在图标包装元素内渲染自定义 `RenderFragment`。如果自定义 SVG 组件需要 `Icon` 提供的 `width`、`height`、`fill`、`focusable` 和 `aria-hidden` 属性，请使用 `ComponentTemplate`。

| 参数 | 说明 | 类型 | 默认值 | 版本 | [全局配置](/zh-CN/components/configprovider#api) |
| --- | --- | --- | --- | --- | --- |
| component | 用作根节点的组件 | ComponentType&lt;CustomIconComponentProps> | - |  | × |
| rotate | 图标旋转角度（IE9 中无效） | number | - |  | × |
| spin | 是否旋转图标并显示动画 | boolean | false |  | × |
| style | 图标的样式属性，例如 `fontSize` 和 `color` | CSSProperties | - |  | × |

```razor
<Icon Component="HeartSvg" />

@code {
    private RenderFragment HeartSvg => @<svg viewBox="0 0 1024 1024" fill="currentColor">
        <path d="M512 900 150 540C-20 360 110 120 330 120c80 0 140 40 182 95 42-55 102-95 182-95 220 0 350 240 180 420L512 900z" />
    </svg>;
}
```

### 关于 SVG 图标 {#about-svg-icons}

图标目录以内联 SVG 渲染，不依赖图标字体。这种方式具有以下特点：

- 无需 CDN 字体文件或本地部署字体资源，可离线渲染。
- 在不同显示尺寸下保持清晰。
- 颜色默认继承 `currentColor`，也可通过 `Style` 和 `TwoToneColor` 覆盖。
- 可通过 `Component` 或 `ComponentTemplate` 渲染自定义 SVG。

可参考 [SVG 图标讨论](https://github.com/ant-design/ant-design/issues/10353) 了解 React 图标迁移背景。Blazor 使用生成的 Razor 组件和内联 SVG，无需 React 专用的 webpack/Vite loader 或 CSS-in-JS 分层配置。`AntDesign.Icons` NuGet 包提供生成图标目录；运行时选择名称时使用 `Icon.Type`，编译时确定图标时使用具名图标组件。

两种用法都支持通过行内样式设置尺寸和颜色：

```razor
@using AntDesign.Icons

<MessageOutlined Style="font-size: 16px; color: #08c;" />
<Icon Type="message" Theme="IconThemeType.Outline" Style="font-size: 16px; color: #08c;" />
```

### 设置双色图标颜色 {#set-two-tone-color}

生成式组件提供 `Class`、`Style`、`Spin`、`Rotate`、`Role`、`AriaLabel` 和 `AdditionalAttributes`。双色图标的 `TwoToneColor` 可传入主色，或主色与次色组成的数组。只传主色时，通过 `AntDesign.Colors.ColorPalette.Generate(primary)[0]` 计算次色；不传颜色时保留 SVG 原色。主题色板也使用同一套 Ant v6 颜色算法。例如，`#52c41a` 对应 `#f6ffed`。`IconColorPalette.GetSecondaryColor` 和 `IconService.GetSecondaryColor` 保留为兼容包装。

```razor
@using AntDesign.Icons

<SmileTwoTone TwoToneColor="#eb2f96" />
<HeartTwoTone TwoToneColor='@(new[] { "#1677ff", "#e6f4ff" })' />
<Icon Type="heart" TwoToneColor='@(new[] { "#1677ff", "#e6f4ff" })' />
```

### 自定义字体图标 {#custom-font-icon}

`IconFont` 继承 `Icon` 的显示参数并引用 SVG symbol。可使用应用已加载的资源，也可通过 `ScriptUrl` 在交互式渲染后加载。

在 [iconfont.cn](https://www.iconfont.cn/) 创建项目、选择应用需要的 symbol 并生成 JavaScript 资源，再将各 symbol 名称作为 `Type` 使用：

```razor
<IconFont Type="icon-example" ScriptUrl="//at.alicdn.com/t/font_example.js" />
```

从 `@ant-design/icons@4.1.0` 起，`ScriptUrl` 也支持传入资源数组。helper 会反向、逐个加载脚本，使同名 symbol 按传入数组的顺序覆盖。不同 `IconFont` 实例会共享正在加载的脚本请求；某个资源加载失败不会阻止其余 URL。

| 参数 | 说明 | 类型 | 默认值 | 版本 | [全局配置](/zh-CN/components/configprovider#api) |
| --- | --- | --- | --- | --- | --- |
| `extraCommonProps` | 定义组件的额外属性 | `{ [key: string]: any }` | `{}` |  | × |
| `scriptUrl` | iconfont.cn 项目生成的 URL；`@ant-design/icons@4.1.0` 起支持 string[] | <code>string &#124; string[]</code> | - |  | × |

<details class="docs-blazor-api"><summary>Blazor 特有参数</summary>

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| IconFont | 图标字体 symbol 名称，供 `IconFont` 使用 | string | - |
| Type | Symbol 名称，参数变化时同步更新 | string | - |

</details>

### 自定义 SVG 图标 {#custom-svg-icon}

React 的 `component` 属性接收 SVG React 组件。在 Blazor 中，独立或行内 SVG 可使用 `Component`；如果子组件需要接收 `Icon` 转发的 SVG 属性，则使用 `ComponentTemplate`。以下 loader 配置仅供 React 项目参考；Blazor 直接渲染行内 SVG，无需配置 webpack 或 Vite loader。

如果 React 项目使用 `webpack`，可以配置 [@svgr/webpack](https://www.npmjs.com/package/@svgr/webpack)，将 SVG 文件作为 React 组件导入。选项说明请参阅 [SVGR 文档](https://github.com/smooth-code/svgr#options)。

```js
// webpack.config.js
module.exports = {
  // ... other config
  test: /\.svg(\?v=\d+\.\d+\.\d+)?$/,
  use: [
    {
      loader: 'babel-loader',
    },
    {
      loader: '@svgr/webpack',
      options: {
        babel: false,
        icon: true,
      },
    },
  ],
};
```

如果 React 项目使用 `vite`，可以配置 [vite-plugin-svgr](https://www.npmjs.com/package/vite-plugin-svgr)。选项说明请参阅 [SVGR 文档](https://github.com/smooth-code/svgr#options)。

```js
// vite.config.js
export default defineConfig(() => ({
  // ... other config
  plugins: [svgr({ svgrOptions: { icon: true } })],
}));
```

```jsx
import React from 'react';
import Icon from '@ant-design/icons';
import MessageSvg from 'path/to/message.svg'; // 你的 '*.svg' 文件路径

// import MessageSvg from 'path/to/message.svg?react'; // 使用 vite 你的 '*.svg?react' 文件路径.
import ReactDOM from 'react-dom/client';

// in create-react-app:
// import { ReactComponent as MessageSvg } from 'path/to/message.svg';

ReactDOM.createRoot(mountNode).render(<Icon component={MessageSvg} />);
```

下表沿用 React SVG 属性 API：

| 参数 | 说明 | 类型 | 只读 | 版本 | [全局配置](/zh-CN/components/configprovider#api) |
| --- | --- | --- | --- | --- | --- |
| className | `svg` 元素计算后的类名 | string | - |  | × |
| fill | 定义 `svg` 元素的填充颜色 | string | `currentColor` |  | × |
| height | `svg` 元素的高度 | string \| number | `1em` |  | × |
| style | `svg` 元素计算后的样式 | CSSProperties | - |  | × |
| width | `svg` 元素的宽度 | string \| number | `1em` |  | × |

<details class="docs-blazor-api"><summary>Blazor 专属 SVG 参数映射和用法</summary>

Blazor 将这些 SVG 属性映射到以下组件参数：

| React 属性 | Blazor 参数 |
| --- | --- |
| `className` | `Class` |
| `fill` | `Fill` |
| `height` | `Height` |
| `style` | `Style` |
| `width` | `Width` |

可使用 `ComponentTemplate` 将这些属性转发给生成式图标：

| Blazor 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| ComponentTemplate | 接收 SVG 属性的自定义组件模板；可将上下文传给生成式图标的 `AdditionalAttributes` | `RenderFragment<IReadOnlyDictionary<string, object>>` | - |

```razor
<Icon>
    <ComponentTemplate Context="attributes">
        <svg @attributes="attributes" viewBox="0 0 1024 1024" fill="currentColor">
            <path d="M512 80 64 944h896L512 80z" />
        </svg>
    </ComponentTemplate>
</Icon>
```

将模板属性应用到根 `<svg>`，`Icon` 才能向它提供尺寸和无障碍属性。保留 `viewBox` 以维持缩放比例；当图形需要继承周围文字颜色时，使用 `currentColor`。有含义的图标可在 `Icon` 上设置 `AriaLabel`；纯装饰图标可设置 `Role=""`。

如果 SVG 包含多个路径，应将转发属性应用到外层 `<svg>`，而不是单个 `<path>`。这样可以让尺寸、焦点行为和无障碍状态作用于整个图标。点击和键盘交互应由 `Icon` 包装元素处理，不要让单个路径获得焦点。

</details>

## 常见问题

### 为什么图标样式有时会导致全局样式异常？ {#faq-icon-bad-style}

相关问题：[#54391](https://github.com/ant-design/ant-design/issues/54391)。

启用 `layer` 时，图标样式可能会覆盖 `@layer antd`，导致所有组件的样式异常。

可以通过以下两步解决：

1. 将 `@ant-design/icons@6.x` 与 `antd@6.x` 配合使用。
2. 避免使用 `message`、`Modal` 和 `notification` 的静态方法，改用 Hook API 或 `App` 提供的实例。

如果必须使用静态方法，可以将任意图标组件直接放在 `App` 下，避免静态方法带来的样式影响：

```diff
<StyleProvider layer>
  <ConfigProvider>
    <App>
+     {/* any icon */}
+     <RightOutlined />
      {/* your pages */}
    </App>
  </ConfigProvider>
</StyleProvider>
```

**Blazor 说明：** 以上 React CSS-in-JS 和 `StyleProvider` 解决方法不适用于 Blazor。生成的 `AntDesign.Icons` 组件会直接渲染 SVG。若 Blazor 页面样式缺失，请检查 Ant Design Blazor 样式表及配置的主题资源是否正确加载。
