---
category: Components
type: Data Display
title: Carousel
cover: https://gw.alipayobjects.com/zos/antfincdn/%24C9tmj978R/Carousel.svg
---

A carousel component. Scales with its container.

## When To Use

- When there is a group of content on the same level.
- When there is insufficient content space, it can be used to save space in the form of a revolving door.
- Commonly used for a group of pictures/cards.


## API

### Carousel

| Property | Description | Type | Default | Version | [Global Config](/components/config-provider#component-config) |
| --- | --- | --- | --- | --- | --- |
| Arrows | Whether to show switch arrows. | bool | false |  | × |
| Autoplay | Whether to scroll automatically; `CarouselAutoplayOptions` can enable dot progress. | bool or `CarouselAutoplayOptions` | false |  | × |
| AutoplaySpeed | Delay between automatic slide changes, in milliseconds. | int | 3000 |  | × |
| AdaptiveHeight | Adjust the slide's height automatically. | bool | false |  | × |
| DotPlacement | Position of the dots: `top`, `bottom`, `start`, or `end`. | `CarouselDotPosition` | bottom |  | × |
| DotPosition | Deprecated alias for `DotPlacement`; also accepts `left` and `right`. | `CarouselDotPosition` | bottom | - | × |
| Dots | Whether to show the navigation dots. | bool | true |  | × |
| Draggable | Enable slide navigation by dragging with a mouse. | bool | false |  | × |
| Infinite | Whether to wrap around at the ends. | bool | true |  | × |
| Speed | Slide transition duration, in milliseconds. | int | 500 |  | × |
| Easing | CSS timing function used by the slide transition. | string | linear | 6.7.0 | × |
| Effect | Transition effect: `ScrollX` or `Fade`. | `CarouselEffect` | `ScrollX` |  | × |
| AfterChange | Called after a transition completes, with the active slide index. | `EventCallback<int>` | - | 6.7.0 | × |
| BeforeChange | Called before a slide changes, with the current and next indexes. | `Action<int, int>` | - | 6.7.0 | × |
| WaitForAnimate | Whether to wait for the current animation before accepting another change. | bool | false | 6.7.0 | × |

#### React Slick properties supported by Blazor

| Property | Description | Type | Default | Version | [Global Config](/components/config-provider#component-config) |
| --- | --- | --- | --- | --- | --- |
| Vertical | Scroll slides vertically. When omitted, `start`/`end` dot placement enables vertical scrolling. | bool? | inferred from DotPlacement | 6.7.0 | × |
| InitialSlide | Index of the initially selected slide. | int | 0 | 6.7.0 | × |
| SlidesToShow | Number of slides visible at once. | int | 1 | 6.7.0 | × |
| SlidesToScroll | Number of slides advanced per navigation action. | int | 1 | 6.7.0 | × |
| SlickGoTo | Slide index to navigate to when this value changes. | int? | - | 6.7.0 | × |
| Swipe | Enable touch swipe navigation. | bool | true | 6.7.0 | × |
| Accessibility | Enable keyboard navigation with the arrow keys. | bool | true | 6.7.0 | × |
| PauseOnHover | Pause autoplay while the pointer is over the Carousel. | bool | true | 6.7.0 | × |
| TouchThreshold | Swipe distance divisor; larger values require a shorter gesture. | int | 5 | 6.7.0 | × |

#### Blazor API additions

| Property | Description | Type | Default | Version | [Global Config](/components/config-provider#component-config) |
| --- | --- | --- | --- | --- | --- |
| ChildContent | Slides rendered by the Carousel. | `RenderFragment` | - |  | × |
| DotDuration | Legacy convenience alias for `Autoplay.DotDuration`. | bool | false | - | × |
| DotsClass | Additional class name for the dots. | string | - |  | × |
| RootClassName | Additional class name applied to the root. | string | - | 6.7.0 | × |
| Autoplay (`TimeSpan`) | Compatibility overload for the autoplay interval. | `TimeSpan` | - | - | × |

### Methods

| Method | Description |
| --- | --- |
| `GoTo(int slide, bool dontAnimate = false)` | Navigate to a slide, optionally without a transition. |
| `Next()` | Navigate to the next slide. |
| `Previous()` | Navigate to the previous slide. |

## Design Token

| Token | Description | Type | Default |
| --- | --- | --- | --- |
| arrowSize | Size of switch arrows. | number | 16 |
| arrowOffset | Offset of arrows from the Carousel edge. | number | 8 |
| dotWidth | Width of an indicator. | number \| string | 16 |
| dotHeight | Height of an indicator. | number \| string | 3 |
| dotGap | Gap between indicators. | number | 4 |
| dotOffset | Offset of indicators from the Carousel edge. | number | 12 |
| dotActiveWidth | Width of the active indicator. | number \| string | 24 |

`dotWidthActive` is deprecated; use `dotActiveWidth` instead.

Configure RTL through `ConfigProvider.Direction="RTL"`. Horizontal carousels apply React v6's RTL class and Slick direction; vertical carousels keep the vertical layout and use logical `start`/`end` dot placement.
