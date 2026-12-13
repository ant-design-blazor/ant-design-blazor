---
category: Components
type: 数据展示
title: Carousel
subtitle: 走马灯
cover: https://gw.alipayobjects.com/zos/antfincdn/%24C9tmj978R/Carousel.svg
---

旋转木马，一组轮播的区域。

## 何时使用

- 当有一组平级的内容。
- 当内容空间不足时，可以用走马灯的形式进行收纳，进行轮播展现。
- 常用于一组图片或卡片轮播。



## API

### Carousel

| 参数 | 说明 | 类型 | 默认值 | 版本 | [全局配置](/components/config-provider#component-config) |
| --- | --- | --- | --- | --- | --- |
| Arrows | 是否显示切换箭头。 | bool | false |  | × |
| Autoplay | 是否自动切换；可通过 `CarouselAutoplayOptions` 启用指示点进度。 | bool 或 `CarouselAutoplayOptions` | false |  | × |
| AutoplaySpeed | 自动切换间隔，单位为毫秒。 | int | 3000 |  | × |
| AdaptiveHeight | 根据当前面板自动调整高度。 | bool | false |  | × |
| DotPlacement | 指示点位置：`top`、`bottom`、`start` 或 `end`。 | `CarouselDotPosition` | bottom |  | × |
| DotPosition | `DotPlacement` 的弃用别名，也支持 `left` 和 `right`。 | `CarouselDotPosition` | bottom | - | × |
| Dots | 是否显示导航指示点；选项对象可设置 `ClassName`。 | bool 或 `CarouselDotsOptions` | true |  | × |
| Draggable | 是否允许通过鼠标拖动切换面板。 | bool | false |  | × |
| Infinite | 是否在首尾循环切换。 | bool | true |  | × |
| Speed | 面板切换动画时长，单位为毫秒。 | int | 500 |  | × |
| Easing | 面板切换使用的 CSS 时间函数。 | string | linear | 6.7.0 | × |
| Effect | 切换效果：`ScrollX` 或 `Fade`。 | `CarouselEffect` | `ScrollX` |  | × |
| Fade | 启用渐显效果，等同于设置 `Effect="CarouselEffect.Fade"`。渐显时每次切换一张。 | bool | false |  | × |
| AfterChange | 切换动画完成后触发，参数为当前面板索引。 | `EventCallback<int>` | - | 6.7.0 | × |
| BeforeChange | 面板切换前触发，参数为当前和目标面板索引。 | `Action<int, int>` | - | 6.7.0 | × |
| WaitForAnimate | 是否等待当前动画结束后再接受下一次切换。 | bool | false | 6.7.0 | × |

#### Blazor 支持的 React Slick 参数

| 参数 | 说明 | 类型 | 默认值 | 版本 | [全局配置](/components/config-provider#component-config) |
| --- | --- | --- | --- | --- | --- |
| Vertical | 是否纵向滚动；未设置时，`start`/`end` 指示点位置会启用纵向滚动。 | bool? | 根据 DotPlacement 推断 | 6.7.0 | × |
| InitialSlide | 初始选中的面板索引。 | int | 0 | 6.7.0 | × |
| SlidesToShow | 同时显示的面板数量。 | int | 1 | 6.7.0 | × |
| SlidesToScroll | 每次导航切换的面板数量。 | int | 1 | 6.7.0 | × |
| Swipe | 是否启用触屏滑动切换。 | bool | true | 6.7.0 | × |

#### Blazor 扩展参数

| 参数 | 说明 | 类型 | 默认值 | 版本 | [全局配置](/components/config-provider#component-config) |
| --- | --- | --- | --- | --- | --- |
| ClassNames | 语义节点类名 `root`, `list`, `track`, `slide`, `prevArrow`, `nextArrow`, `dots` | `IReadOnlyDictionary<string, string>` | - |  | × |
| Styles | 语义节点样式 `root`, `list`, `track`, `slide`, `prevArrow`, `nextArrow`, `dots` | `IReadOnlyDictionary<string, string>` | - |  | × |
| ChildContent | Carousel 中显示的面板内容。 | `RenderFragment` | - |  | × |
| DotDuration | `Autoplay.DotDuration` 的旧式便捷参数。 | bool | false | - | × |
| DotsClass | 指示点的旧式额外类名，建议改用 `Dots.ClassName`。 | string | - |  | × |
| RootClassName | 根节点的额外类名。 | string | - | 6.7.0 | × |
| Autoplay (`TimeSpan`) | 兼容旧版的自动切换时间间隔写法。 | `TimeSpan` | - | - | × |

### 方法

通过 `@ref` 调用 `Next()`、`Previous()` 前后翻页。使用 `GoTo(index)` 跳转到指定面板，索引从 0 开始。`GoTo(index, dontAnimate: true)` 会跳过本次过渡动画。
