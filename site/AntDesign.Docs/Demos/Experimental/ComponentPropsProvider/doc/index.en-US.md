---
category: Experimental
type: Other
title: ComponentPropsProvider
subtitle: Cascaded component props
cols: 1
---

## Enable Props generation

Props generation is opt-in in the consuming project. Add an `AntDesignComponentProps` item to the application's `.csproj`:

```xml
<ItemGroup>
  <!-- Generate props for every supported AntDesign and application component. -->
  <AntDesignComponentProps Include="All" />
</ItemGroup>
```

To select multiple components, separate their names with a comma or semicolon. Fully qualified type names are also supported:

```xml
<ItemGroup>
  <AntDesignComponentProps Include="Button;Pagination,MyApp.Components.StatusCard" />
</ItemGroup>
```

You can also add one `AntDesignComponentProps` item per component.

Without an `AntDesignComponentProps` item, the generator emits no component props. Generated types are written into the consuming project's generated source. For example, AntDesign's `Button` props are in `AntDesign.Generated.AntDesign.ButtonProps`; a component in `MyApp.Components` gets `AntDesign.Generated.MyApp.Components.StatusCardProps`.

## When To Use

Use `ComponentPropsProvider` when a component renders child components internally and their source-generated `XxxProps` should be configured from outside, without exposing every child parameter on the parent component.

## Override rules

- Passing `XxxProps` to the `ComponentPropsCollection` constructor supplies default props to every child of the matching type.
- `[id] = props` only overrides the child with the matching `Id`.
- Props are merged in the order: outer provider, inner provider, then the id-specific entry. A later props object changes only the properties explicitly assigned to it.

One provider can contain multiple props types, while every `XxxProps` object remains strongly typed.

## Custom components

Custom components must use the code-behind style: declare the `partial` component class in a `.razor.cs` file and place its `[Parameter]` properties in that C# file. The generator creates matching `XxxProps` properties for public parameters declared by the component and its base classes. Parameters declared inside a `.razor` file's `@code` block are not discovered.
