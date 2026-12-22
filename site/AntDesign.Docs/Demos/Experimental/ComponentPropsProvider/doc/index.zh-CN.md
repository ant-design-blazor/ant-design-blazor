---
category: Experimental
type: 其他
title: ComponentPropsProvider
subtitle: 级联组件属性
cols: 1
---

## 启用 Props 生成

Props 生成在使用 AntDesign 的项目中按需启用。在应用的 `.csproj` 中添加 `AntDesignComponentProps` 项：

```xml
<ItemGroup>
  <!-- 为所有支持的 AntDesign 组件和应用组件生成 Props。 -->
  <AntDesignComponentProps Include="All" />
</ItemGroup>
```

也可以按组件筛选。多个组件名之间可以使用逗号或分号分隔，也支持完整类型名：

```xml
<ItemGroup>
  <AntDesignComponentProps Include="Button;Pagination,MyApp.Components.StatusCard" />
</ItemGroup>
```

也可以为每个组件单独添加一个 `AntDesignComponentProps` 项。

不添加 `AntDesignComponentProps` 时不会生成组件 Props。生成类型位于使用方项目的生成源代码中。例如，AntDesign 的 `Button` 对应 `AntDesign.Generated.AntDesign.ButtonProps`；命名空间为 `MyApp.Components` 的组件会生成 `AntDesign.Generated.MyApp.Components.StatusCardProps`。

## 何时使用

当一个组件内部渲染多个子组件时，使用 `ComponentPropsProvider` 从外层统一设置由源生成器生成的 `XxxProps`，而不需要在父组件上重复暴露子组件的每个参数。

## 覆写规则

- 在 `ComponentPropsCollection` 构造函数中传入 `XxxProps`，为对应类型的所有子组件提供默认属性。
- 使用 `[id] = props` 仅覆写 `Id` 匹配的子组件。
- 属性按“外层 Provider → 内层 Provider → Id 指定项”合并；后面的对象只覆盖其显式设置的属性。

一个 Provider 可以同时传入多个不同的 Props 类型，且每个 `XxxProps` 的属性仍由编译器进行类型检查。

## 自定义组件

自定义组件需要使用 code-behind 风格：在 `.razor.cs` 文件中声明 `partial` 组件类，并将带有 `[Parameter]` 的属性声明在该 C# 文件中。生成器会为组件及其基类中声明的公开参数生成对应的 `XxxProps` 属性；直接写在 `.razor` 文件 `@code` 块中的参数不会被发现。
