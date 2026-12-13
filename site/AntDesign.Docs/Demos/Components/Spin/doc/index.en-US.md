---
category: Components
type: Feedback
title: Spin
cover: https://gw.alipayobjects.com/zos/alicdn/LBcJqCPRv/Spin.svg
---

A spinner for displaying loading state of a page or a section.

## When To Use

When part of the page is waiting for asynchronous data or during a rendering process, an appropriate loading animation can effectively alleviate users' inquietude.

## API

| Property | Description | Type | Default Value |
| --- | --- | --- | --- |
| Fullscreen | Display the indicator over the viewport with a backdrop. | `bool` | false |
| Percent | Use 0 for dots, 1–100 for progress, or `auto` for an estimate. | `OneOf<double, string>` | 0 |
| Delay | specifies a delay in milliseconds for loading state (prevent flush) | number (milliseconds) | - |
| Description | customize loading description content | string | - |
| Indicator | Custom loading indicator | RenderFragment | - |
| ClassNames | CSS classes keyed by Spin semantic DOM parts (`root`, `section`, `indicator`, `description`, `container`) | `IReadOnlyDictionary<string, string>` | - |
| Styles | Inline CSS declarations keyed by Spin semantic DOM parts (`root`, `section`, `indicator`, `description`, `container`) | `IReadOnlyDictionary<string, string>` | - |
| Size | size of Spin, options: `small`, `default` and `large` | string | `default` |
| Spinning | whether Spin is spinning | boolean | true |
| Tip | customize description content when Spin has children; use `Description` instead | string | - |
| WrapperClassName | className of wrapper when Spin has children | string | - |
