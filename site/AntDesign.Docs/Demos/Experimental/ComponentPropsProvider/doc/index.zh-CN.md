---
category: Experimental
type: 其他
title: ComponentPropsProvider
subtitle: 级联组件属性
cols: 1
---

## 何时使用

当一个组件内部渲染多个子组件时，使用 `ComponentPropsProvider` 从外层统一设置由源生成器生成的 `XxxProps`，而不需要在父组件上重复暴露子组件的每个参数。

## 覆写规则

- 在 `ComponentPropsCollection` 构造函数中传入 `XxxProps`，为对应类型的所有子组件提供默认属性。
- 使用 `[id] = props` 仅覆写 `Id` 匹配的子组件。
- 属性按“外层 Provider → 内层 Provider → Id 指定项”合并；后面的对象只覆盖其显式设置的属性。

一个 Provider 可以同时传入多个不同的 Props 类型，且每个 `XxxProps` 的属性仍由编译器进行类型检查。

## 自定义组件

自定义组件需要使用 code-behind 风格：在 `.razor.cs` 文件中声明 `partial` 组件类，并将带有 `[Parameter]` 的属性声明在该 C# 文件中。生成器会为组件及其基类中声明的公开参数生成对应的 `XxxProps` 属性；直接写在 `.razor` 文件 `@code` 块中的参数不会被发现。
