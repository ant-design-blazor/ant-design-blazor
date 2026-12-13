---
category: Components
type: Feedback
title: Drawer
cover: https://gw.alipayobjects.com/zos/alicdn/7z8NJQhFb/Drawer.svg
---

A panel which slides in from the edge of the screen.

## When To Use

A Drawer is a panel that is typically overlaid on top of a page and slides in from the side.
It contains a set of information or actions.  
Since the user can interact with the Drawer without leaving the current page,
tasks can be achieved more efficiently within thesame context.

- Use a Form to create or edit a set of information.
- Processing subtasks. When subtasks are too heavy for a Popover and we still want to keep the subtasks in the context of the main task,
  Drawer comes very handy.
- When the same Form is needed in multiple places.

## API

### Drawer

| Property      | Description                                                                                    | Type           | Default Value |
| ------------- | ---------------------------------------------------------------------------------------------- | -------------- | ------------- |
| Open | Use `@bind-Open` for two-way visibility binding. Alias of `Visible`. | `bool?` | false |
| AfterOpenChange | Called after opening or closing finishes, with the resulting visibility. | `EventCallback<bool>` | - |
| DestroyOnHidden | Remove content after closing. | `bool` | false |
| Inline | Render inside a positioned parent. | `bool` | false |
| Size | Use `default` (378px), `large` (736px), a number in pixels, or a CSS length. Takes precedence over `Width` and `Height`. | `string` | - |
| RootStyle | Styles on the outer drawer. | `string` | - |
| GetContainer | Mount the drawer in this element. | `ElementReference?` | - |
| DrawerRender | Wrap the entire panel. | `RenderFragment<RenderFragment>` | - |
| ClosePlacement | Place the close button at `Start` or `End` of the header. | `DrawerClosePlacement` | Start |
| CloseDisabled | Disable the close button. | `bool` | false |
| CloseIcon | Custom close icon. | `RenderFragment` | - |
| ForceRender | Keep the panel mounted. Set to false to defer the first render until opening. | `bool?` | - |
| Title         | the title for drawer                                                                           | string or slot | -             |
| BodyStyle     | Style of the drawer content part                                                               | object         | -             |
| HeaderStyle   | Style of the header content part                                                               | object         | -             |
| Closable      | Whether a close (x) button is visible on top right of the Drawer dialog or not.                | boolean        | true          |
| ChildContent  | Subcomponent                                                                                   | RenderFragment | -             |
| Content       | Content for Drawer. When given with ChildContent this is shown above ChildContent.             | OneOf<RenderFragment, string> | -             |
| MaskClosable  | Clicking on the mask (area outside the Drawer) will close the Drawer or not.                   | boolean        | true          |
| Mask          | Whether to show mask or not. When true the area around the Drawer will darken when Visible.    | boolean        | true          |
| MaskBlur      | Blur the page content behind the drawer mask.                                                  | boolean        | false         |
| Loading       | Replace the drawer body content with an active skeleton while loading.                         | boolean        | false         |
| Placement     | The placement of the Drawer, option could be `left` , `top`,`right`,`bottom`                   | string         | `right`       |
| Width         | Width of the Drawer. Only used when placement is 'left' or 'right'.                            | string            | 378           |
| Height        | Height of the Drawer. Only used when Placement is 'top' or 'bottom'                            | string            | 378           |
| ZIndex        | The z-index of the Drawer.                                                                     | int            | 1000          |
| OffsetX       | The the X coordinate offset(px). Only used when placement is `'left'` or `'right'`.            | int            | 0             |
| OffsetY       | The the Y coordinate offset(px). Only used when placement is `'top'` or `'bottom'`.            | int            | 0             |
| Visible       | Whether the Drawer dialog is visible or not.                                                   | boolean        | -             |
| Keyboard | Press Escape to close the drawer. | bool | true |
| Handler       | Content that renders as a sibling to the content of the Drawer                                 | RenderFragment | -             |
| OnClose       | Specify a callback that will be called when a user clicks mask, close button or Cancel button. | EventCallback  | -             |
| OnOpen        | Specify a callback that will be called after drawer rendered                                   | Func<Task>     | -             |
| MaskStyle     | Style for Drawer's mask element.                                                               | string         | -             |
| BodyStyle     | Style of the drawer content part                                                               | string         | -             |
| WrapClassName | The class name of the container of the Drawer dialog.                                          | string         | -             |
| Resizable     | Enable resizing by dragging the drawer edge.                                                    | bool           | false         |
| MaxSize       | Maximum width or height in pixels while resizing.                                               | int?           | -             |
| OnResizeStart | Callback invoked when resizing starts.                                                          | EventCallback  | -             |
| OnResize      | Callback invoked while resizing, with the new size in pixels.                                  | `EventCallback<int>` | -        |
| OnResizeEnd   | Callback invoked when resizing ends.                                                            | EventCallback  | -             |
| ClassNames    | Custom classes for the `root`, `mask`, `wrapper`, `section`, `header`, `title`, `extra`, `close`, `body`, `footer`, and `dragger` semantic slots. | `IReadOnlyDictionary<string, string>` | - |
| Styles        | Custom inline styles for the same semantic slots. `content` is supported as a deprecated alias for `section`. | `IReadOnlyDictionary<string, string>` | - |

### DrawerService

| Property    | Description               | Type                            | Return Value   |
| ----------- | ------------------------- | ------------------------------- | -------------- |
| CreateAsync | create and open an Drawer | `DrawerConfig`                  | `DrawerRef`    |
| CreateAsync | create and open an Drawer | `DrawerConfig` , TContentParams | `DrawerRef<R>` |

### DrawerOptions

| Property          | Description                                                                     | Type                                     | Default Value |
| ----------------- | ------------------------------------------------------------------------------- | ---------------------------------------- | ------------- |
| Content           | The drawer body content.                                                        | `OneOf<RenderFragment, string>`          | -             |
| ContentParams     | The component inputs the param / The Template context.                          | `D`                                      | -             |
| Closable          | Whether a close (x) button is visible on top right of the Drawer dialog or not. | `boolean`                                | `true`        |
| MaskClosable      | Clicking on the mask (area outside the Drawer) to close the Drawer or not.      | `boolean`                                | `true`        |
| Mask              | Whether to show mask or not.                                                    | `boolean`                                | `true`        |
| CloseOnNavigation | Whether to close the drawer when the navigation history changes                 | `boolean`                                | `true`        |
| Keyboard          | Whether to support keyboard esc off                                             | `boolean`                                | `true`        |
| MaskStyle         | Style for Drawer's mask element.                                                | `string`                                 | `{}`          |
| BodyStyle         | Body style for Drawer body element. Such as height, padding etc.                | `string`                                 | `{}`          |
| HeaderStyle       | Header style for Drawer header element. Such as height, padding etc.            | `string`                                 | `{}`          |
| Title             | The title for Drawer.                                                           | `OneOf<RenderFragment, string>`          | -             |
| Width             | Width of the Drawer dialog.                                                     | string                                    | `378`         |
| Height            | Height of the Drawer dialog, only when placement is `'top'` or `'bottom'`.      | string                                    | `378`         |
| WrapClassName     | The class name of the container of the Drawer dialog.                           | `string`                                 | -             |
| ZIndex            | The `z-index` of the Drawer.                                                    | `int`                                    | `1000`        |
| Placement         | The placement of the Drawer.                                                    | `'top' \| 'right' \| 'bottom' \| 'left'` | `'right'`     |
| OffsetX           | The the X coordinate offset(px), only when placement is `'left'` or `'right'`.  | `int`                                    | `0`           |
| OffsetY           | The the Y coordinate offset(px), only when placement is `'top'` or `'bottom'`.  | `int`                                    | `0`           |

### DrawerRef

| Property   | Description       | Type |
| ---------- | ----------------- | ---- |
| CloseAsync | close the drawer. |      |
| OpenAsync  | open the drawer.  |      |
