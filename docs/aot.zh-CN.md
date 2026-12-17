---
order: 11
title: 提前编译（AOT）
---

# 提前编译（AOT）

AntDesign Blazor 可用于通过 WebAssembly AOT 发布的 Blazor WebAssembly 应用。AntDesign 包会针对 .NET 8 及更高版本的目标框架报告裁剪和 Native AOT 兼容性诊断。应用代码和其他依赖也会参与裁剪，因此请同时检查最终应用中的诊断信息。

## 使用 WebAssembly AOT 发布文档站点

文档站点是以静态文件托管的 Blazor WebAssembly 应用。请先为仓库使用的 .NET SDK 安装 WebAssembly 构建工具，再以 Release 模式发布 WASM 项目：

```sh
dotnet workload install wasm-tools
dotnet publish ./site/AntDesign.Docs.Wasm -c Release -p:EnableAOT=true -o ./cargo
```

仓库中的 `scripts/build-cloudflare-pages.sh` 默认也会启用 AOT。将环境变量 `ENABLE_AOT` 设为 `false` 可发布体积更小、构建更快的非 AOT 版本。AOT 编译发生在发布阶段，不会在开发构建时执行，并且可能需要数分钟。它能提升 CPU 密集型工作的执行速度，但会增加下载体积；请根据发布产物和实际工作负载决定是否启用。Docs WASM 项目在 AOT 后保留了链接后的 IL，因为 .NET 11.0.0 的 `ILStrip` 任务无法处理 SDK 为 `aot-instances.dll` 生成的空方法列表；AOT 原生代码仍会正常生成。

运行 `bash ./scripts/verify-aot-publish.sh`，可构建未裁剪 IL、裁剪 IL 和 AOT 三种版本，验证 AOT WebAssembly 产物，并将 `wwwroot` 总字节数及体积变化写入 `artifacts/aot-size-report.md`。体积比较会关闭预渲染，以一致地测量客户端发布产物。CI 工作流也会在作业摘要和构建产物中发布这份报告。

Docs WASM 站点会等到用户打开可编辑示例时才加载 Roslyn 程序集，并等到用户打开图表页面时才加载 Charts JavaScript。发布版 service worker 在安装时跳过这些资源，并在首次使用后缓存。这样可以减少首次访问的下载量；用户需要在联网时打开图表页面或运行示例，之后才能离线使用对应功能。

## 动态 API 中的裁剪与 AOT 诊断

组件库已在枚举辅助方法、内存表格查询和 QuickTable 属性 getter 中避免运行时表达式编译；已为已知事件和区域设置负载使用源生成 JSON 元数据；并移除了未使用的、基于反射的 `HttpClient` 辅助方法。表格的内存查询路径不再创建 `IQueryable` 包装，同时仍支持现有的 `IQueryable` 提供程序。组件测试套件覆盖了这些路径。

对于应用自定义模型，可在非泛型类或结构体上添加 `[GeneratePathAccessors]`。源生成器会在模块初始化时为其公共属性注册强类型 getter 和 setter。`PathHelper` 的泛型 getter 和 setter 会先使用这些注册，再进入反射兼容路径。表格解析 `DataIndex` 时也会先按模型类型和路径查找生成的 getter，再使用动态回退。需要手动指定属性路径时，可直接调用 `PathAccessorRegistry.RegisterGet` 和 `RegisterSet`。动态 `Type` 和 object 参数重载仍保留兼容行为。

对于运行时选择的组件，可在应用启动时调用 `ComponentTypeRegistry.Register<TComponent>(name)`，并设置 `Component.TypeName`。对于自动生成的表格列，请用 `TableColumnTypeRegistry.Register<TModel, TValue>(nameof(TModel.Property), parameterSelector)` 注册每个模型属性。selector 返回已配置列参数的名称和值；注册表通过闭合泛型组件调用来渲染 `Column<TValue>`，避免运行时组件类型反射。对于表单模型，可通过 `GenerateFormItemTemplateRegistry.Register<TModel>(template)` 注册 `RenderFragment<TModel>`；模板提供强类型控件和标签，注册后 `GenerateFormItem<TModel>` 不再反射模型属性。对于固定在 `ReuseTabs` 中的页面和路由快照恢复，可使用 `ReuseTabsPageRegistry.Register<TPage>(..., routeTemplate: "/route")`。在 .NET 6 及更高版本中，恢复路由快照需要注册页面类型；.NET Standard 的 JIT 兼容路径仍可按程序集名称解析未注册页面。该注册使库能通过闭合泛型工厂创建 `RouteData`。

### 应用自定义数据与 JSON 元数据

只有当 AntDesign 需要序列化数据或通过运行时反射发现数据时，才需要这类元数据。静态类型的组件绑定本身不要求 JSON 元数据。在裁剪和 AOT 发布中，以下自定义负载需要提供源生成的 `JsonTypeInfo<T>`：

| 功能 | 需要应用元数据或注册的情况 |
| --- | --- |
| Upload 响应解析 | `UploadFileItem.GetResponse<T>()` 解析自定义响应模型时，调用 `GetResponseWithJsonTypeInfo<T>(jsonTypeInfo)`，或使用已配置该模型元数据的选项。 |
| Select `LabelInValue` | 启用 `LabelInValue` 时，为 `TItemValue` 设置 `LabelInValueValueJsonTypeInfo`；内置的 `string` 等值类型和自定义模型都适用。 |
| Draft 保存与恢复 | 为应用自定义草稿类型设置 `DraftMonitor.DataJsonTypeInfo`，或使用接受 `JsonTypeInfo<T>` 的 `IDraftService` 扩展方法。 |
| Table 查询状态 JSON | 使用 `QueryModelJsonConverter.Register<TItem>()` 注册闭合的 `QueryModel<TItem>`，然后为用到的 `SortModel<TField>` 和 `FilterModel<TField>` 注册生成的 JSON 元数据。这只影响查询状态的序列化和恢复，不影响表格在内存中的常规排序与筛选。 |
| DOM 事件负载 | 内置负载（`JsonElement`、`object`、`Window` 和 `KeyboardEventArgs`）已有元数据。使用自定义负载调用 `AddShared<T>` 或泛型 `AddEventListenerToFirstChild<T>` 重载前，通过 `DomEventJsonTypeInfoRegistry.Register<T>` 注册；也可以向后者直接传入 `JsonTypeInfo<T>`。 |
| `DictionaryConverter` 叶子值 | 基础类型、嵌套字典和集合会直接处理。若叶子值是自定义对象，请在该 converter 使用的 `JsonSerializerOptions` 中加入对应元数据。 |

如果运行时启用了 JSON 反射，这些功能在缺少元数据时仍保留基于反射的兼容行为。关闭 JSON 反射时，受影响的操作会抛出明确的配置异常。

这不意味着所有泛型组件都依赖 JSON 元数据。其他 AOT 注册要求只适用于动态或反射功能：运行时属性路径使用 `PathAccessorRegistry`，自动生成的表格列使用 `TableColumnTypeRegistry`，自动生成表单使用 `GenerateFormItemTemplateRegistry`，按字符串选择组件使用 `ComponentTypeRegistry`，固定页面和路由恢复使用 `ReuseTabsPageRegistry`。对于自定义 Select 标签转换，请设置 `CustomTagLabelToValue`，避免依赖 `TypeDescriptor` 查找。

旧版查询数据格式中的 `$type` 值包含程序集限定名称。在 Native AOT 下，如果没有注册查询、排序或筛选模型类型，操作会抛出明确异常，而不会尝试运行时构造类型。

Docs WASM service worker 会等到组件详情页请求时才加载较大的组件元数据 JSON 文件。WASM 发布会移除 Charts 包的 JavaScript source map；该文件只供开发者工具使用，运行时不需要。Demo 编译器会按需加载七个 Roslyn 和框架程序集；这些程序集同时列在 `BlazorWebAssemblyLazyLoad` 和 `TrimmerRootAssembly` 中。`LazyDemoCompiler.CompileAsync` 有针对性的 IL2026 抑制，因为这些程序集已明确保留以便稍后动态加载。AOT 发布产物中的 `_framework` 包含全部七个程序集。

.NET 11 分析器基线包含 80 个不同的 IL2xxx/IL3xxx 源代码位置。2026-11-28 的组件分析器构建和 Docs WASM 分析器构建均成功，IL 警告和错误均为 0。计数按唯一的源代码位置与诊断 ID 组合统计，不重复计算不同目标框架的输出。下列 API 仍有文档说明的动态兼容路径；方法级的窄范围抑制只覆盖这些回退实现，不会自动保留应用自定义类型。

| 兼容路径（此前的诊断 ID） | 调用路径与影响 | AOT 安全方案或限制 |
| --- | --- | --- |
| `PathHelper`（`IL2026`、`IL2075`、`IL3050`） | 运行时字符串路径会创建表达式、从 `Expression.Type` 查找成员或索引器访问器，并推断 lambda 委托类型。裁剪可能移除按名称访问的成员；Native AOT 无法保证任意运行时委托类型均已生成。 | 优先使用源生成的 `PathAccessorRegistry` 映射。已注册路径使用强类型访问器；未注册路径仍走兼容回退，应用需保留所引用的成员。 |
| `ReuseTabsService`（`IL2026`） | 固定页面发现会扫描 `Assembly.ExportedTypes` 并读取页面特性；裁剪可能移除仅通过扫描发现的页面。 | 通过 `ReuseTabsPageRegistry` 注册页面。未注册时，JIT 应用仍可使用程序集扫描。 |
| `GenerateFormItem`（`IL2055`、`IL2070`、`IL3050`） | 默认表单生成会递归反射嵌套模型属性，并根据运行时属性类型构造输入控件、回调和表达式类型。裁剪后的模型可能缺少属性，Native AOT 也可能没有对应的闭合控件。 | 通过 `GenerateFormItemTemplateRegistry.Register<TModel>` 注册完全强类型的模板。未注册的自动表单仍保留动态兼容路径。 |
| `FormItem` / `FormValidateHelper`（`IL2077`、`IL2075`、`IL2072`） | 特性验证会从应用模型类型读取枚举和成员元数据；任意 `Fields` 字符串都可能选择运行时属性或字段。 | 注册生成或手动配置的路径访问器，并保留验证用到的枚举字段。旧的字符串字段回退仍受支持，但应用需保留相关公共成员。 |
| `Column<TData>` / `FilterTypeResolver`（`IL2091`） | 旧版枚举筛选器通过泛型辅助方法读取枚举名称和显示特性。 | 提供强类型 `IFieldFilterTypeResolver` 或静态注册的列渲染器；继续使用兼容路径时，需保留枚举公共字段和显示元数据。 |
| `Table.RenderRegisteredColumn`（`IL2072`、`IL2070`） | 自定义 `IColumn` 实现会被打开，并从运行时类型发现其 `[Parameter]` 属性。 | 内置快速渲染列和强类型 renderer 注册使用静态组件调用。使用回退的自定义组件必须保留组件类型和参数元数据。 |
| `GenerateColumns`（`IL2110`、`IL2111`） | 回退路径会反射运行时闭合的 `Column<TData>` 参数元数据。 | 使用 `TableColumnTypeRegistry` 注册静态闭合的列渲染器。 |
| `Column<TData>` 旧版表达式（`IL3050`） | 字段表达式会重新绑定到 `Table` 提供的运行时 `ItemType`，可能需要运行时生成委托类型。 | 优先使用 `PropertyColumn<TItem,TProp>` 或生成的路径访问器。运行时选择字段表达式的旧路径仍是动态的。 |

- `PathHelper` 根据运行时 `Type` 和字符串路径构造表达式，包括 nullable 和索引器访问（`IL2026`、`IL2075`、`IL3050`）。此兼容 API 的其他委托形状和访问成员无法静态确定。使用裁剪时，请保留相关成员；Native AOT 下避免依赖运行时生成任意闭合委托类型。
- `QueryModelJsonConverter` 在裁剪和 Native AOT 发布中使用已注册的闭合 converter 以及生成的排序/筛选元数据。在 .NET 8 及更高版本中，如果 JSON 反射已关闭且缺少注册，会抛出明确的 `NotSupportedException`；若 JSON 反射开启，则 JIT 应用仍可使用旧的运行时类型解析和 converter 构造回退。
- 动态组件、表格列和页面 API 仍保留接受运行时类型的兼容回退：`DynamicComponent`、`ReuseTabs` 页面特性扫描、表格关系列和 `GenerateFormItem`（`IL2026`、`IL2070`、`IL2072`、`IL3050`）。`RelationColumnAttribute` 会将 `DynamicallyAccessedMembers(All)` 从 `typeof(...)` 构造参数传递到它要渲染的组件类型。请尽量使用上面的静态注册表。`GenerateFormItem` 仍会反射应用模型属性，并动态构造泛型输入控件，因此应用需要保留模型和控件类型。它的运行时 `MakeGenericType` 路径仍是 `IL2055`/`IL3050` 边界。`FilterInputs` 和枚举列也会把泛型模型/值类型传递给反射其成员的组件（`IL2091`）。`GenerateColumns` 会反射运行时创建的列组件元数据；该反射路径读取 `Column.ItemType` 的 DAM 注解（`IL2110`/`IL2111`）。表格枚举值路径也会传递模型 DAM 要求（`IL2077`）。
- 现有 `IDomEventListener.AddShared<T>` 和泛型 `AddEventListenerToFirstChild<T>` 重载会为内置事件类型（`JsonElement`、`object`、`Window` 和 `KeyboardEventArgs`）使用源生成 JSON 元数据。调用这些 API 处理自定义负载前，请用 `DomEventJsonTypeInfoRegistry.Register<T>` 注册元数据；也可以向 `AddEventListenerToFirstChild<T>` 重载直接传入元数据。
- Draft 序列化提供 `DraftMonitor.DataJsonTypeInfo` 和接受 `JsonTypeInfo<T>` 的 `IDraftService` 扩展方法。裁剪或 AOT 应用应使用这些 API 和生成元数据。原有重载在运行时启用 JSON 反射时仍保留基于反射的行为；Native AOT 或关闭反射的运行时会抛出明确异常，提示调用元数据重载。其 IL2026 兼容回退抑制仅限于受保护的序列化调用。
- `FormValidationRule.Fields` 会先查询 `PathAccessorRegistry` 中强类型注册的 getter 和声明值类型。可在模型上添加 `[GeneratePathAccessors]` 为公共属性生成访问器；其他成员可手动调用 `RegisterGet<TModel,TValue>`。旧回退接受任意字符串成员名，并使用运行时公共属性/字段反射。该回退带有 DAM 要求和范围受限的 IL2075/IL2072 抑制；裁剪应用应注册访问器或保留模型的公共成员。
- Select 值标签序列化可通过 `LabelInValueValueJsonTypeInfo` 接收调用方提供的 JSON 元数据。关闭 JSON 反射且未提供元数据时会抛出配置异常。JSON 反射开启时仍保留带有窄范围 IL2026 抑制的兼容回退。`SelectBase.GetItemValueFromLabel` 对内置标量、枚举、`Guid`、`DateOnly` 和 `TimeOnly` 使用静态转换；AOT 代码使用自定义值类型时应设置 `CustomTagLabelToValue`。Dictionary 叶子值仍需调用方提供 JSON 元数据。`UploadFileItem.GetResponse<T>(JsonSerializerOptions)` 在 JSON 反射开启时仍保留反射兼容行为；裁剪和 AOT 应用请使用 `GetResponseWithJsonTypeInfo<T>` 或已配置元数据的选项。Docs 上传示例使用共享的源生成响应 context。`FormValidateHelper` 会读取应用模型中的 DataAnnotations、显示特性、枚举名称和属性（`IL2075`）；请保留验证使用的元数据。
- `HtmlRenderer` 接收运行时组件类型，并在传给 Blazor renderer 前用 `DynamicallyAccessedMembers(All)` 标注该类型。调用方仍需保留运行时选择的组件类型。
- 当前 Docs 部署使用 WebAssembly AOT 并可成功发布。由于引用了 `browser-wasm` 项目，`AntDesign.Docs.WebApp` 不支持 NativeAOT 发布（`NETSDK1203`）。对独立的 `AntDesign.Docs.Server` 设置 `PublishAot=true` 时，会在传递依赖的 `netstandard2.0`/`netstandard2.1` 项目中遇到 `NETSDK1207`。因此仓库当前没有经过验证的 NativeAOT Docs 服务端配置。要验证服务端 NativeAOT，需要隔离主机的 AOT 属性与非 AOT 项目引用，或使用只针对受支持框架的主机依赖图。

分析器抑制仅限于实现这些文档所述兼容路径的方法体；它们不表示运行时会保留任意调用方选择的类型，也不等于完全支持这些类型。静态注册是可选的，但必须涵盖应用使用的所有运行时选择模型和组件类型。当前访问器生成器未生成的 `GenerateFormItem` 和任意嵌套路径形状，仍需调用方保留相关成员或补充生成映射。

WebAssembly AOT 与 ASP.NET Core Native AOT（`PublishAot`）不同。Docs 站点使用 Blazor WebAssembly；Blazor Server 托管模型不支持在 server 或 WebApp 主机上启用 `PublishAot`。
