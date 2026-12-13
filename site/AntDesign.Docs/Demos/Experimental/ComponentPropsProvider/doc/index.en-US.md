---
category: Experimental
type: Other
title: ComponentPropsProvider
subtitle: Cascaded component props
cols: 1
---

## When To Use

Use `ComponentPropsProvider` when a component renders child components internally and their source-generated `XxxProps` should be configured from outside, without exposing every child parameter on the parent component.

## Override rules

- Passing `XxxProps` to the `ComponentPropsCollection` constructor supplies default props to every child of the matching type.
- `[id] = props` only overrides the child with the matching `Id`.
- Props are merged in the order: outer provider, inner provider, then the id-specific entry. A later props object changes only the properties explicitly assigned to it.

One provider can contain multiple props types, while every `XxxProps` object remains strongly typed.

## Custom components

Custom components must use the code-behind style: declare the `partial` component class in a `.razor.cs` file and place its `[Parameter]` properties in that C# file. The generator creates matching `XxxProps` properties for public parameters declared by the component and its base classes. Parameters declared inside a `.razor` file's `@code` block are not discovered.
