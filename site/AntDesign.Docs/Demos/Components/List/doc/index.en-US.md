---
category: Components
type: Data Display
title: List
cols: 1
cover: https://gw.alipayobjects.com/zos/alicdn/5FrZKStG_/List.svg
tag: DEPRECATED
---

Simple List.

> **Deprecated:** List is deprecated and is planned for removal in the next major version. Use [Listy](/components/listy) for new work. See [How to migrate from List](#faq-migrate-from-list).

## When To Use

A list can be used to display content related to a single subject. The content can consist of multiple elements of varying type and size.

## API

### List

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| Bordered | Toggles rendering of the border around the list | bool | false |  |
| Footer | List footer renderer | `RenderFragment` | - |  |
| Grid | Responsive grid configuration | `ListGridType` | - |  |
| Header | List header renderer | `RenderFragment` | - |  |
| ItemLayout | The layout of list items | `ListItemLayout` | `Horizontal` |  |
| DataSource | The items rendered by the list | `IEnumerable<TItem>` | - |  |
| Loading | Shows a loading indicator while the contents of the list are being fetched | bool | false |  |
| LoadMore | Shows load-more content | `RenderFragment` | - |  |
| Pagination | Pagination configuration; set to `null` to hide pagination | `PaginationOptions` | - |  |
| NoResult | Legacy parameter; currently unused | string | - |  |
| Size | Size of list | `ListSize` | `Default` |  |
| Split | Toggles rendering of the split under the list item | bool | true |  |
| ChildContent | Template used to render each item in `DataSource` | `RenderFragment<TItem>` | - |  |

### pagination

Properties for pagination.

| Property | Description                          | Type                        | Default  |
| -------- | ------------------------------------ | --------------------------- | -------- |
| position | specify the position of `Pagination` | `top` \| `bottom` \| `both` | `bottom` |
| align | Specify the alignment of `Pagination` | `start` \| `center` \| `end` | `end` |

More about pagination, please check [`Pagination`](/components/pagination/).

### List grid props

| Property | Description              | Type   | Default | Version |
| -------- | ------------------------ | ------ | ------- | ------- |
| column   | column of grid           | number | -       |         |
| gutter   | spacing between grid     | number | 0       |         |
| xs       | `<576px` column of grid  | number | -       |         |
| sm       | `≥576px` column of grid  | number | -       |         |
| md       | `≥768px` column of grid  | number | -       |         |
| lg       | `≥992px` column of grid  | number | -       |         |
| xl       | `≥1200px` column of grid | number | -       |         |
| xxl      | `≥1600px` column of grid | number | -       |         |
| xxxl     | `≥1920px` column of grid | number | -       | 6.3.0   |

`xxxl` is available in React 6.3.0 and later; `ListGridType` in this Blazor version currently supports breakpoints through `xxl` only.

### List.Item

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| Actions | The actions content of the list item. | `RenderFragment[]` | - |  |
| ClassNames | Customize the `actions` and `extra` semantic slots | `IReadOnlyDictionary<string, string>` | - | 6.0.0 |
| OnClick | Callback when the list item is clicked | `EventCallback` | - |  |
| NoFlex | Disable the default flex layout for this item | bool | false |  |
| Extra | Extra content for the list item | `RenderFragment` | - |  |
| Styles | Customize inline styles for the `actions` and `extra` semantic slots | `IReadOnlyDictionary<string, string>` | - | 6.0.0 |

### List.Item.Meta

| Property    | Description                  | Type              | Default | Version |
| ----------- | ---------------------------- | ----------------- | ------- | ------- |
| Avatar | Avatar URL | string | - |  |
| AvatarTemplate | Custom avatar content; takes priority over `Avatar` | `RenderFragment` | - |  |
| Description | Item description | string | - |  |
| DescriptionTemplate | Custom description content; takes priority over `Description` | `RenderFragment` | - |  |
| Title | Item title | string | - |  |
| TitleTemplate | Custom title content; takes priority over `Title` | `RenderFragment` | - |  |

### Blazor-specific List parameters

Blazor renders items through `DataSource` and `ChildContent` rather than React's `dataSource` and `renderItem` pair. `ListItem.OnClick`, `ListItem.NoFlex`, and `List.NoResult` are Blazor-specific parameters. `Loading` accepts a `bool` (React also accepts `SpinProps`), and set `Pagination` to `null` to hide it (React uses `false`). Configure the empty text through the locale provider; React exposes it as `locale.emptyText`. `RowKey` is not needed for the template-driven Blazor list.

## FAQ

### Is there a replacement for the deprecated List component?

Yes. Use [Listy](/components/listy), available since Ant Design 6.6.0. It is the successor to List, with virtual scrolling, sticky group headers, programmatic scrolling, and flexible item rendering.

### How do I migrate from List? {#faq-migrate-from-list}

List layouts vary by scenario, so there is no one-to-one migration. Listy's `itemRender` lets you compose the former preset structures directly.

- **Data and rendering:** map `dataSource` to `items` and `renderItem` to `itemRender`. `rowKey` keeps its meaning but is required in Listy; pass `rowKey="key"` if you relied on the old default. Use `virtual` with `height` for large lists.
- **Row content:** compose `List.Item`, `List.Item.Meta`, `actions`, and `extra` inside `itemRender`.
- **Surrounding content:** place `header` and `footer` around Listy, wrap it with [Spin](/components/spin) for loading, and combine sliced `items` with [Pagination](/components/pagination) for pagination. See the [infinite loading example](/components/listy#listy-demo-infinite) for load-more behavior.
- **Grid layouts:** use [Row and Col](/components/grid) with [Card](/components/card) instead of migrating List's `grid` option.
