# Blazor v6 组件文档检查进度（更新至 2026-12-17）

## 组件静态 CSS 的实现映射与 Form 字段保留

- 对照 React 6.7.3 的 `zeroRuntime` / `@ant-design/static-style-extract` 文档后确认，目前是 React 官方提取器在构建期从 React 源码生成 CSS，Blazor 包加载这些静态产物；这属于产物和行为层面的映射，不是 Blazor 原生 extractor。Theme Preview 清单记录 React revision `bf7ab6fd4f786344d96bc8b818e14bdb09150522`、提取器 2.1.0 和 CSS-in-JS 2.1.2。Blazor 组件本身不在浏览器运行时生成组件 CSS，因此没有单独的 `ZeroRuntime` 开关。C# `CreateStyles` 仍按调用即时编译，按用户要求不需要每个定义单独输出文件。中英文文档已改为明确区分这些路径。
- Form 和 FormItem 新增 React `preserve` 对应项，Form 默认为 true，FormItem 可继承或单独覆盖；`Preserve=false` 时字段卸载恢复字段挂载时捕获的值（包括 null 初值），`ClearOnDestroy` 则清空值。新增真实条件卸载 bUnit 回归覆盖修改后恢复初值；FormItem/EditContext 定向回归 27/27 通过。只读或索引路径仍需扩展验证。
- Form 与 FormItem 新增 React `feedbackIcons` 对应回调。支持表单级继承、字段级覆盖、通过 `FormFeedbackContext` 读取状态/错误/警告，以及用 `FormFeedbackIcon.Hidden` 隐藏内置图标。更新了双语 API 文档和可交互示例，FormItem 定向测试 21/21 通过，文档项目 net11 构建 0 错误。
- 文档 demo 加载占位已覆盖 `DocDemoView`，常规代码盒继续使用可见区域触发的 Skeleton 懒加载。Notification 按 React 6.7.3 顺序补齐堆叠折叠、自动关闭进度条、自定义进度颜色、语义节点 class/style 示例。堆叠能力之前已在组件中实现，此次补充可交互 demo。Docs net11 Debug/Release 构建均 0 错误，Notification 定向测试 11/11 通过，5945 页面返回 200 且菜单已包含新增示例。
- 尚待浏览器验证切换主题时实际静态 CSS 文件及 ConfigProvider 作用域变量是否始终一致；Form `preserve=false` 对复杂只读/索引路径的行为也需扩展回归。

## Segmented 切换

在 .NET 11 Release 文档站的首页主题预览中，切到 Dashboard，依次点击 Sales、Expenses、Sales。用 Chromium 的 performance.now() 记录同步点击处理时间，用 requestAnimationFrame 记录滑块和原生单选框。位置按组内容宽度换算为 CSS 像素。

| 检查项 | 修改前 | 修改后 |
| --- | --- | --- |
| 三次点击的同步处理时间 | 1113、1104、1107 ms | 首轮 3、2、2 ms，复测 4、3、3 ms |
| Sales 到 Expenses | 起点 96，先退到 14，再到 192 | 始终在 96 到 192 之间 |
| Expenses 到 Sales | 起点 192，先退到 65，再到 96 | 始终在 192 到 96 之间 |
| 选中状态 | 动画期间短暂回到 Overview | 原生单选框立即选中目标，动画由主题控制，默认约 300 ms |

- 连续五次快速切换及四次鼠标点击均停在最后选项，输入框和选中样式一致，动画结束后没有残留滑块。
- 已检查受控、禁用、动态增加选项、键盘方向键、自定义内容、图标、RTL 和减少动态效果。
- 中英文页面均用真实的 List 和 Kanban 示例显示 root、item、label、icon，悬停 icon 可高亮两处图标。颜色浮层实测 120 × 120 px。
- 首页主题图标和操作按钮共 17 个 Tooltip 已检查，Cartoon 文字保持单行。Listy 虚拟列表在 10,000 条记录下渲染 41 行，加载示例从 50 条增加到 100 条。

## 导航和交互复测

| 场景 | 核验结果 |
| --- | --- |
| 文档导航 | 中文和英文各从首页点击 Components，直接显示 74 张卡片。依次进入更新日志、总览和 Button，每次只有当前项高亮。侧栏前两项为独立链接，第三项开始分组。更新日志版本来自 Blazor 发布标签。 |
| 面包屑 | Dashboard 的 Design 下拉框收起时，子项的可见性过渡会多持续约 200 ms。现已在关闭时将外层透明度设为 0，并禁用指针事件。逐帧检查确认文本与菜单背景一起消失。 |
| Segmented | 本轮再测三次同步点击各 3 ms，Sales 和 Expenses 之间的滑块位置始终在 96 到 192 px 之间。 |
| SubMenu 和 Collapse | 与 React 6.7.3 的示例比较，默认高度与透明度过渡均为 200 ms。实测展开、收起、快速反向切换、嵌套、手风琴、受控模式、键盘和减少动态效果。可设置 Animation=false 关闭动画。 |

## Form.Disabled 上下文

- 为 Form 增加公开的 `Disabled` 参数，并通过 `FormDisabled` 级联给共享输入基类、Button、ColorPicker、Rate、InputOTP、Mentions、Upload、Tree 和 Transfer。补齐未包在 RadioGroup 中的 Radio 对 Form 禁用上下文的响应；显式传入 `Disabled=false` 仍可覆盖 Form 状态。
- 重写 Disabled 示例以使用真实 `<Form Disabled>` 和 FormItem，不再给每个子控件重复传入状态；示例覆盖 Input、Radio、Select、DatePicker、InputNumber、TextArea、Switch、Upload、Button、Slider、ColorPicker、Rate、Mentions、Transfer 和 Tree。
- ConfigProvider 新增 React `componentDisabled` 对应的 `ComponentDisabled` 参数（5.3.0），与 Form 共用 `FormDisabled` 级联；Form 未显式设置时继承 Provider，显式 `Disabled=false` 可覆盖，嵌套 Provider 也可覆盖。中英文文档 API 与可交互示例已补齐。
- .NET 11 定向测试验证 Form 与 Provider 的继承/覆盖、嵌套 Provider、独立 Radio 和 Input、RadioGroup、Button、Upload、Transfer 的禁用状态，2 项通过。首次宽回归暴露 `RangePicker.Disabled` 与输入基类参数重名；移除基类参数声明并在具体输入基类重新暴露后保留其 `bool | bool[]` API，修复后 Form/ConfigProvider 相关回归 463/463 通过。旧校验测试也补上新的动画 JS interop mock。全套组件兼容性、浏览器控件外观和 Tree / TreeSelect / Cascader 场景仍需复核。
- StyleGen 补充 ConfigProvider 所属类型后，当前有效 Property 未定位 419 行，类型/语义形态差异 221 行；ConfigProvider `componentDisabled` 已对齐，另有 16 行未定位（多数为缺少 Blazor 等价项的全局 API 或 hook）。Form 未定位 56 行，含内部字段库类型，须继续逐项分类，不能当作真实缺失总数。72 个中英文路由结构复扫 0 个问题。

## FormItem 校验消息动画

- 按 React 6.7.3 的 `ErrorList` / `explain` 动画分层修正：消息容器只淡入淡出；消息项独立执行高度收缩、透明度和 `translateY(-5px)` 过渡。移除原先对容器高度的动画，避免验证消息出现时挤压整个 FormItem。
- 覆盖新增、内容替换、移除时的状态同步；新增 JS 动画测试 2/2 通过，FormItem/验证消息 .NET 定向回归 16/16 通过。浏览器逐帧对照 React 的动画时序仍待复核。

## antd-style Create Styles 编程模型

- `StyleFactory.CreateStyles` 以 C# 匿名对象作为样式定义入口，生成带哈希的样式类；支持 token/CSS 变量、`CssStyleRule` 嵌套选择器、伪类、媒体查询、`Cx` 类名组合及等价结果缓存。`CssStyleObject.From` 用于把扁平匿名对象转成 inline CSS 声明；数值按 CSS 单位规则处理。
- 主题迁移预览页和独立 `AntDesign.ThemePreview` 现在都通过匿名对象调用 `CreateStyles`，输出生成的 CSS 并实际应用生成类；示例组合真实 Button、Alert、Input 组件。文档站预览切换到 Dark 后 scope、主题元信息和 CSS 变量均更新，背景变量从 `#ffffff` 变为 `#141414`。
- StyleFactory 定向测试 6/6 通过；独立主题预览站 Debug 构建 0 错误（含现存兼容性、弃用及组件参数分析告警）。本地文档预览服务器继续运行在 5945。此 API 覆盖 `createStyles` 的 C# 对象样式模型；React hook、组件属性推导和浏览器专属运行时能力不作一对一映射。
- 首页 Theme Preview 的样式表现已从文档专用 `CssInJs` 生成器迁移到主题感知的 `StyleFactory.CreateStyles`；生成类按样式键索引的兼容用法保留，样式文本使用 `StyleSheetResult.Css` 输出。文档站 net11 Debug 构建通过，StyleFactory 定向测试 6/6 通过。

## 验证范围和后续顺序

上一批按 React 6.7.3 发布标签重新生成 234 个全局默认值、72 个组件的样式、14 套预览主题及紧凑样式。组件文档 Token 对应 584/584 行，全局 Token 使用项对应 1473/1473 行。数据来自 [第一阶段生成报告](phase1-progress.json)，覆盖率只衡量生成数据的一致性，逐组件的视觉和交互仍需检查。

上一批已验证全局变量。14 个预设的全局 CSS 变量实测 7505 项，其中 MUI 537 项，其他预设各 536 项。修复 V4 兼容预设的 21 处差异后复测无偏差。局部组件覆盖值和弹层仍需逐项核对。

- Select 多选示例在 347 px 宽度下，两端输入框高 32 px，弹层 347 × 264 px，选项高 32 px，渲染 10 项，选中 a10 和 c12。Blazor 标签宽 53 和 51 px，独立 React 样例均为 50 px。临时统一字体与数字排版后两端均为 50 px，已撤销临时样式。下一步以真实 React 文档字体为准再核对。
- Icon 的 842 个图标名称和顺序逐项相符，148 个双色图标都有多条带填充色的 SVG 路径。搜索和复制复测见下文。
- [执行顺序与验收条件](phase1-execution.md)和[72 个组件的 API 复核清单](phase1-worklist.md)记录下一批共用能力与组件修复顺序。

## 2026-12-13 注册、语义预览和交互

- dim-sum 的生成索引按组件名称注册主预览，附加预览按源文件取类型，由 DynamicComponent 渲染。恢复 List 的 14 个普通示例和语义预览，补齐 AutoComplete、Descriptions、Empty、Splitter 的 API 入口。修复重复的语义标题、选择器和未配对的示例。
- 144 个路由的首屏检查从 34 个组件待查降到 0，覆盖先前的 32 个语义入口、4 个 API 入口和 List 示例问题，部分组件同时涉及多项。63 个页面含语义预览，包含本地补充的 App、Carousel。Card、FloatButton、Tag 另有子组件预览。
- Chromium 加载英文 WebAssembly 页面，按预览点击固定按钮并比较目标的 outline、box-shadow。重试浏览器断开和超时的页面后，66 个预览均有至少一个目标发生样式变化。中文复测 Descriptions、Select、Checkbox、Cascader、Dropdown、Menu，6 个预览均能固定和取消。初始状态可见或经脚本打开的目标命中 371/457，余下 86 项需分状态核实。弹层挂到示例外时还需验证归属和高亮范围。
- Descriptions 新增 Extra、ClassNames、Styles，四种布局覆盖六个语义节点和样式优先级。修复 Cascader、TreeSelect 重复设置类名时的异常及 SubMenu 弹层方向类问题。公开 Property 待定位行从 670 降到 667，仍需按真实所属类型和行为复核。
- Icon 搜索保留原始输入，粘贴 `<CheckCircleTwoTone />` 显示三种变体，`llm` 显示 10 项，未匹配时显示空状态。点击双色图标，在浏览器替身捕获复制参数 `<CheckCircleTwoTone />`，观察到成功提示和约两秒后取消标记。未写入系统剪贴板。
- .NET 11 Release 文档站构建成功（574 个警告），146 项 .NET 定向测试和 266 项 StyleGen 测试通过。完整构建回归和视觉比对仍待执行。复测命令见[执行策略](phase1-execution.md)。

## 图标渲染和筛选复测

- 直接使用图标包已提供的标准 SVG 属性，自定义颜色、旋转和尺寸继续合并。IconFont 的旋转只作用于 SVG。补齐自定义属性、还原默认值和全部 848 个图标包条目的根属性测试。含 Icon 的 .NET 定向回归通过 1,891 项。
- 在同一 Chromium 窗口依次切换实底、双色、线框、全部，输入 `<CheckCircleTwoTone />`，点击清空。从事件发出到下一帧检查到预期数量，线框切回全部由 3,209 ms 降至 237 ms，清空由 3,922 ms 降至 462 ms。单次观测仅用于比较本次改动，清空仍有可感知耗时。
- 独立脚本以 React 6.7.3 依赖中的图标组件渲染参考 HTML。中英文页面在筛选前、清空后分别比对全部 842 个展示项的顺序、包装元素、SVG 属性和路径，均无差异。只排除 Blazor 内部引用属性与属性顺序。另验证线框 445、实底 249、双色 148 项和粘贴搜索。连续筛选脚本中两种语言切回全部均为 394 ms，清空分别为 479 和 475 ms。

## Select 条件节点和绑定复测

- 对照 React 的 SelectSemanticTemplate，预览占位符时临时清空展示值，移开或取消固定后恢复原选择。允许语义预览根据当前节点渲染内容，弹层挂在预览内部时只使用局部高亮样式。
- 在中英文页面各选中非默认选项 thinkasany，单选 10/10、多选 13/13 个节点均通过固定和取消测试。检查 ClassNames 到达目标、可见性、2 px 轮廓、弹层外部无同类高亮、原选中项保留。默认单选状态首次定位为 9/10，切换到占位符后补齐 1 项，整个清单初次未命中的 86 项剩下 85 项待复核。仍需验证所有 Styles 覆盖、跨主题和视觉差异。
- 修正响应式多选的宽度计算，前缀在内容区之外。300 px 宽的预览中选两项时，已实测一枚带移除按钮的标签保持可见。增加恰好容纳、容器缩窄和汇总标签宽于单枚标签的断言。修复无候选项时删除最后一个自建标签未通知绑定方的问题。
- 补齐测试中的弹层定位与失焦调用，按 v6 的输入框、点击、宽度和虚拟列表属性验证。分别检查默认按值和显式按标签过滤。首页预设校验等待 ConfigProvider 切到目标配置后再断言。含 Select、Icon、主题和文档的 .NET 定向测试通过 2,025 项。

## 2026-12-13 选择器和共享弹层

- AutoComplete、Cascader、TreeSelect 和 Select 共用预览容器，各自渲染真实组件。空值展示后恢复用户选择，弹层挂在本例内。修复受控弹层更新、只读打开状态、单选时不必要的标签测量、级联列裁切和多余焦点框。TreeSelect 展开时激活选中项或首个可选节点，移动指针后解除初始高亮。
- AutoComplete 补齐前缀、清空、搜索、焦点、键盘、挂载容器和宽度设置。浏览器验证输入 zx 后出现三个新选项，清空后不保留空面板。144 个中英文 SSR 页面已重新扫描，AutoComplete 未匹配属性从 20 行减至 13 行，全表从 667 行减至 660 行。均需按类型和行为继续核实。
- 两种语言各验证 77 次节点状态，分别为 AutoComplete 9、Cascader 10 + 13、TreeSelect 9 + 13、Select 10 + 13。逐个检查 ClassNames、Styles、固定和解除高亮、选值保留与弹层高亮范围。初次未命中的 86 项已复核 22 项，余 64 项。下一批优先检查 DatePicker 和 TimePicker 的弹层。
- 同一 Chrome 下对照 React 6.7.3 源码中的四个语义示例，使用 1440 × 930、DPR 1、Arial、英文浅色、默认展开状态。只调整外部宿主的小数像素起点。四个弹层均左对齐且间隔 4 px。按上述顺序宽高分别为 200 × 104、245 × 180、300 × 128、300 × 104，和 React 一致。每张 324 × 236 的截图中，RGB 任一通道差值超过 16 的像素均为 0。Blazor 文档继承 tabular-nums / tnum，React 独立示例为 normal，仍需验证文档原生字体和其他主题。
- .NET 11 Release 增量构建通过。含选择器、Tree、共享弹层、菜单、主题、Icon 和文档的 2,111 项定向测试以及 266 项 StyleGen 测试通过。跨主题、RTL、完整键盘操作及全量回归仍待验证。

## 2026-12-13 日期与时间选择器

- 复用 React 的单选和范围模式，分别渲染 DatePicker、TimePicker 和 RangePicker。两个页面改用 GetPopupContainer 绑定预览内的容器并保留选择器字符串方式。文档语言决定一周的起始日与按钮文案。弹层翻转时先应用最终方向，再计算进入动画的原点。
- 修复日期面板表头、表体、内容、单元格和底部的语义映射。React 的两个模板分别展示 11 和 9 个独立位置，旧清单的 popup 与 popup.root 都指向同一元素。表中按公开预览去重，保留兼容别名并用 bUnit 检查类名与样式。此前未定位的 14 项包括 12 个真实节点和 2 个别名，原始 86 项中余 50 项待复核。
- 日期范围需要确认时先保留暂选值，确认后更新绑定。日期快捷按钮与确认按钮共用底栏。时间范围按焦点显示一个面板，时分秒补零，非默认步长使用实际显示的时间。用 03、15、10 三个选项验证提交结果。共享日历的日号按配置的 .NET 日历计算，覆盖波斯历与中国农历。
- .NET 11 Release 增量构建无错误，有警告。2,670 项定向测试通过。六个组件在中英文各通过 117 次节点检查，含日期 22 次、时间 18 次。英文 Cascader 首次导航遇到浏览器 ERR_NETWORK_IO_SUSPENDED，单独重跑通过。另在可见浏览器中确认选择 12 月 3 日后按钮禁用，选择 6 日后启用，确认后范围保留。
- 延用上批 1440 × 930、DPR 1、Arial 的英文浅色默认展开截图条件。修复月份与年份按钮间多余的空白、时间面板容器层次及输入框宽度。日期与时间的弹层分别为 288 × 352、168 × 271，间距 4 px。两张 324 × 420 截图及前述四个选择器截图中，RGB 任一通道差值超过 16 的像素均为 0。此处仅对比初始单选状态。
- API 复核清单重新扫描 144 个 SSR 页面。未匹配属性从 660 行降至 658 行，GetPopupContainer 余 ConfigProvider、Mentions、Slider、Tour 待核。后续优先验证共享输入与浮层、暗色和紧凑主题、RTL、范围切换及键盘行为。

## 2026-12-13 输入、提及与颜色浮层

- Input、TextArea、Search、InputPassword、Mentions、ColorPicker 和 Popover 将 ClassNames 与 Styles 传给真实节点。Search 的 button.* 传到 Button，ColorPicker 的 popup.* 传到 Popover，使用上游 6.7 的 popup.container。补充中英文 API 说明和可操作示例。
- Mentions 的键盘事件限定到正在显示建议的输入框，按前缀末端定位。验证方向键切换、回车插入、光标、Esc、清空和忽略延迟返回的旧建议。InputPassword 增加显隐回调。移除清除图标时，输入框保留根节点类名。
- 英文亮色与中文暗色紧凑模式分别验证 26 处类名、内联样式、固定与取消高亮，含 Input 11、Mentions 4、ColorPicker 6、Popover 5。英文 Mentions 键盘检查有一次超时，改用明确聚焦和逐步断言后两组重跑均通过。复核了最初未命中的 8 项，原始 86 项余 42 项。144 个预渲染页面的结构检查未报错。未匹配属性由 658 行降至 641 行，含事件候选 61 行。另有 71 行语义差异仍需逐项验证。
- React 端采用 dumi 的 Tailwind 基础样式，保持 1440 × 930、DPR 1、Arial 和英文亮色。Input 的首个输入框裁图 376 × 48。Mentions 浮层相对触发器坐标 (47, 31)，尺寸 114 × 136。ColorPicker 浮层坐标 (0, 44)，尺寸 258 × 260。以上三张和此前六个选择器的默认状态截图中，RGB 任一通道差值超过 16 的像素均为 0。尚未覆盖暗色截图、RTL、嵌套主题和输入法组合输入。
- .NET 11 Release 增量构建通过，有警告。ColorPicker 测试曾在重绘时点到旧的预设按钮，改用同一次渲染调度查找并点击。2,759 项定向测试、266 项 StyleGen 测试通过。按 phase1-execution.md 中的命令复测交互与同条件截图。

## 2026-12-13 Image 与预览组

- ImagePreviewGroup 支持只传 Items、首次渲染即打开和 GetContainer=false 就地渲染。未绑定时默认关闭，单击子图片仍可打开。移除相册示例中隐藏的缩略图，修复无触发元素时全屏预览调用 getComputedStyle 失败的问题。补齐分组模板、遮罩设置、根类名和中英文 API。另修复带语言前缀的 Error 页面缺少路由参数，两个语言路由均返回 200。
- 英文亮色和中文暗色紧凑模式各验证 13 个节点的类名、内联样式、固定、取消和高亮范围。进度内容有实际尺寸，缩略图宽度由 168 px 恢复到指定的 200 px。嵌入相册切至第二张，缩放、关闭、重开后保留索引并重置缩放。独立相册从 1 / 3 切到 2 / 3，Esc 关闭，页面内相册仍可见。初次未定位的 86 项中余 35 项。
- 同一 Chrome、1440 × 930、DPR 1、Arial、英文亮色。以两端相同的外部容器截取 618 × 372 的相册，使用同一张 SVG。统一页脚行高，计数改为单个文本节点后，斜杠处 22 个超阈值像素降至 0。该对比不含上方缩略图和进度示例。
- 打开第二张图片，用文档顶部菜单从亮色依次切换到暗色、暗色紧凑、亮色紧凑、亮色，索引始终保留在 2 / 2。预览的容器背景变量在 #ffffff 与 #141414 之间切换，计数行高在 21 px 与 18 px 之间切换。未覆盖嵌套主题和 RTL。
- API 扫描器按预览配置的实际所属类型查找，解析四级及以下的配置标题，不再把子图片的模板误计为分组模板。Image 53 行有效属性均有候选，其中 15 行存在类型、模板或事件契约差异，如分组 OnOpenChange 没有附带当前索引。全局待定位属性从 641 降至 610，带差异标记的行从 71 增至 86。归属修正不代表行为已验收。
- .NET 11 Release 增量构建通过，有警告。2,783 项定向测试和 267 项 StyleGen 测试通过。144 个 SSR 页面结构检查未报错。下一批先查 FloatButton 和 Carousel。

## 2026-12-13 FloatButton、Carousel 与移动首页

- React 6.7.3 的 FloatButton 和 Group 分别列出 3 和 8 个语义节点。原预览为两者各列 10 项，条目跨组重复。改为独立映射，每个按钮组子项均接收 ClassNames 和 Styles，触发器使用单独的上下文。方形紧凑排列，圆形各自带阴影。验证组内点击保持展开，组外点击关闭，重复开合、悬停收起和拖拽 50 × 70 px。中英文 API 已换成 Blazor 参数与绑定类型。
- Carousel 的 7 个节点为 Blazor 附加预览，示例取自 React arrows 的首个轮播。验证上一页、下一页、末页指示点和禁止越界，包含选中与可见面板的区别。新增 Fade 和跳过本次动画的 GoTo 重载。自动播放到最后一页时，剩余数量不够一步也能到达。切换紧凑模式曾导致列表宽 586px 而面板仍宽 578px，现监听容器尺寸。亮色、暗色、暗色紧凑、亮色紧凑之间切换时保持第三页对齐。
- 390 × 844 的首页移除多余的 Dots 简写，避免向 OneOf 参数传入装箱 bool 导致渲染失败。5 个指示点可用，依次检查 DatePicker、FloatButton、Masonry 和返回第一页。主题工具栏窄屏允许换行，14 个色块均在视口内，页面不再横向溢出。
- 1440 × 930、DPR 1、Arial、英文亮色。与上游同条件截图逐像素比较，最终复拍的单按钮、方形按钮组和走马灯均没有 RGB 任一通道差值大于 16 的像素。上一次按钮组对比在触发按钮左上圆角发现 2 个超阈值像素。暗色视觉、嵌套主题、RTL、其余方向及全部 API 尚待复核。
- 英文亮色和中文暗色紧凑模式每种语言各验证 18 个节点的类名、内联样式、固定高亮和取消。初次未定位项由 35 降到 23，其中包括按预览范围排除的重复条目。公开属性扫描待定位从 610 降到 609，另有 86 行已匹配但语义或类型待核对。下一批处理 Tag、Tour 和 Transfer。
- .NET 11 Release 增量构建通过，有警告。2,811 项定向测试和 267 项 StyleGen 测试通过，覆盖容器变化、卸载后释放监听器、受控菜单及自动播放末页。144 个 SSR 页面结构检查未报错。

## 2026-12-13 Tag、Tour 与 Transfer

- 单个 Tag 和 CheckableTagGroup 分别提供 4 和 2 个语义节点。预览按所属组件列出节点。修正可选标签选中后前景与背景同色的问题，验证关闭、选中和空格取消。
- Tour 复用真实步骤、封面和指示点。Inline 模式在定位父元素内计算目标和遮罩，不锁定整页滚动。增加全局方向、箭头、关闭图标及逐步覆盖，验证前进、返回、完成、关闭和重开。英文页在打开时切换亮色、暗色、暗色紧凑与亮色紧凑。共享 Button 移除行内按钮两侧多余的空白节点。
- Transfer 的单向、操作和大数据示例改用组件自身的 OneWay、Actions 和 Pagination。保留 Operations、原模板构造函数并增加 TargetKeysChanged 和按指定键批量选择。复测仅派发 input 事件时的过滤、双向移动、禁用行点击、单向移除与重新添加、自定义异步操作和 2,000 条数据的第二页选中 10 条。Input 的 BindOnInput 在输入和组合输入结束时更新绑定，单测覆盖模拟粘贴和中文组合输入。
- 英文亮色及中文暗色紧凑模式分别检查 47 个节点的类名、样式、固定高亮和取消。初次未定位的条目由 23 降为 13，含按预览范围去除的重复项。以 1440 × 930、DPR 1、Arial 对照 React 6.7.3 英文亮色预览，RGB 任一通道差值超过 16 的像素为 Tag 0/6,300，标签组 0/14,016，Tour 8/98,000（指示点），Transfer 24/125,552（目标计数）。暗色截图、嵌套主题、RTL 和其余交互仍需复核。
- API 扫描分开匹配 TourStep 和 TransferSidePanelContext，待定位从 609 行降到 596 行。已匹配但形态待核从 86 增至 97 行，含箭头、遮罩、目标引用、操作模板和分页。Tour 的 gap、滚动配置、挂载容器和上下步按钮配置仍待定位。下一批先查 Menu、Tabs 与 Slider。
- .NET 11 Release 增量构建通过，有警告。2,886 项定向测试和 268 项 StyleGen 测试通过，144 个中英文 SSR 路由结构检查未报错。复现命令见 [第一阶段同步顺序](phase1-execution.md)。

## 2026-12-13 Menu、Tabs 与 Slider

- Menu 区分根菜单和子菜单的选择器，兼容 `popup` 与 `popup.root`，使用组件宽度变量和横向菜单的内边距定位弹层。复测横向 10、纵向 12、内嵌 11 个节点和每种模式的选中切换。增加受控展开、悬停延时、预渲染、偏移和展开图标，修正多选丢键及取消选择未通知绑定方。点击、选中、取消事件带键路径和选中键快照。
- Tabs 将 body 与 content 分别挂到内层容器和页签面板，保留旧的 holder 与 tabpane 类名，使用组件 CSS 变量，切换及滚动后重算溢出项。编辑卡片支持配置添加、移除与更多图标，页签栏和溢出菜单共用可取消的关闭流程。检查 8 个节点，在 30 个页签中验证禁用第 28 号、从第 1 号切到第 29 号再返回、从溢出菜单移除非活动页签。监听页签列表和视口尺寸，修复字体与主题异步加载后指示条停在 88 px 的问题。中文暗色紧凑实测宽度依次为 88、72、61 px，最终与选中页签一致。复测页签增宽与还原、容器收窄与还原、卡片示例切换，亮色和暗色紧凑下内容内边距分别为 16 和 8 px。
- Slider 的单值、双值和多值使用统一的指针和键盘路径。修正多个区间相对零宽容器定位的问题，聚合轨道与每段轨道分别接收样式。检查 5 个节点及 20–30–50 三个手柄的轨道位置，实测方向键、翻页键、拖到 40 和点回 32。单测覆盖触摸、取消、快速释放、焦点、反向和禁用行为。
- 英文亮色与中文暗色紧凑各验证 46 个节点状态。初次未定位的条目由 13 降至 7。以 1440 × 930、DPR 1、Arial 对照 React 6.7.3 英文亮色预览，RGB 任一通道差值超过 16 的像素为 Menu 0/114,080，Slider 0/6,816，Tabs 1,917/127,160。Tabs 指示条已从 83 px 修正到 85 px，与 React 一致。溢出菜单相对页签容器的横坐标仍为 416 px，React 为 415 px，纵坐标和尺寸一致。暗色像素对照、嵌套主题、RTL 和其余 API 仍需复核。
- API 按声明类型和所属表核对 Menu 系列、TabPane、TabsMore 与 Slider，保留组件模板、事件签名、推导范围和提示配置的差异标记。待定位由 596 行降至 562 行，已匹配但形态待核由 97 行增至 118 行。Tabs 的 `MoreProps.DropdownProps` 尚未全量映射。接下来先处理 Drawer、Modal 和 Spin 的条件节点。
- .NET 11 Release 增量构建通过，有警告。受磁盘限制，最后一轮使用单进程构建并关闭分析器，保留源码生成。2,962 项定向测试和 269 项 StyleGen 测试通过。144 个中英文 SSR 路由结构检查未报错。复现命令见 [第一阶段同步顺序](phase1-execution.md)。

## 2026-12-13 Drawer、Modal 与 Spin

- Drawer 按方向使用默认 378 px、大号 736 px 或指定的 CSS 尺寸。浏览器在 1280 px 视口依次验证 378、736、256、500 px、50% 和 20vw，最后两项分别为 640 和 256 px。覆盖右侧和顶部边缘拖拽、关闭重开、Esc，以及关闭图标后置、禁用、模板与延迟销毁的组件测试。拖拽位置采用 v6 生成样式。已有业务如需原默认尺寸，可显式设置 `Width="256"` 或 `Height="256"`。
- Modal 的九个节点分别接收 ClassNames 和 Styles。局部预览关闭后根容器不再拦截重新打开按钮。默认示例实测打开时锁定滚动、Tab 和 Shift+Tab 循环访问关闭与页脚按钮、Esc 关闭并恢复滚动。修正页脚多余包裹和按钮间空白文本，按计算样式检查实际间距。自定义挂载容器和服务弹窗仍需更多浏览器回归。
- Spin 补全手动、自动百分比进度与全屏示例。延时和自动计时在交互接管后启动，停止时取消。修正 100% 时 SVG 的浮点余量，消除尺寸示例对全页加载器的 16 px 间距污染。保留 mask、tip 兼容映射。中英文首屏分别包含 Drawer 19、Modal 35、Spin 11 个示例，含语义示例。
- 英文亮色与中文暗色紧凑各复测 24 个语义节点的类名、样式、固定高亮与取消。中文暗色紧凑组中 Spin 曾在等待主题加载时超时一次，保留原 8 秒限时并增加失败诊断，最终构建复测通过。英文亮色截图统一 1440 × 930、DPR 1、Arial，去掉初始焦点环，暂停加载动画并对齐采样帧。与 React 6.7.3 相比，RGB 任一通道差值超过 16 的像素分别为 Drawer 0/370,800、Modal 2/370,800、Spin 0/350,406。Modal 两处均在确认按钮左上圆角。暗色像素对照、嵌套主题与 RTL 尚待验证。
- 复核初次未命中的 86 项中的 82 项，包含兼容别名和重复条目。下一批为 InputNumber、Skeleton、Splitter、Typography。API 区分组件、继承参数、ConfirmOptions、DialogOptionsBase 和独立配置表。待定位由 562 降至 548 行，已匹配但需核对形态的由 118 增至 152 行，含 Slider 两个字典参数。Drawer 留有 focusable、push，Modal 的 focusable、静态方法和 ClosableType 共 10 行。Spin 的 9 行均有候选，其中 4 行需复核。静态方法、配置对象和平台差异仍需逐项验收。
- .NET 11 Release 增量构建通过，有警告。使用单进程、关闭分析器并保留源生成。3,043 项定向测试和 270 项 StyleGen 测试通过。144 个中英文 SSR 路由结构检查未报错。尚未执行干净构建和完整回归，复现命令见 [第一阶段同步顺序](phase1-execution.md)。

## 2026-12-13 InputNumber、Skeleton、Splitter 和 Typography

- InputNumber 保留输入中的符号和小数点，按配置在失焦或回车时处理越界。新增清空演示，补齐只读、步进事件、键盘、长按、滚轮和 spinner 模式。Skeleton 加载结束直接渲染内容，校准头像与段落宽度，加入五类占位元素共用的第二个语义预览。
- Splitter 支持方向、拖动开始与结束事件、折叠选项、图标和动画，保留 Layout 与 CSS 尺寸字符串回调。英文亮色和中文暗色紧凑下分别点击折叠、采样中间帧并按 Enter 恢复。横向首面板从 376 px 到 0 再回到 376 px，纵向从 150 px 到 0 再回到 150 px。Typography 合并操作按钮组，修正编辑文本与省略后缀，让 textarea 接收语义样式。
- 英文亮色、中文暗色紧凑各新增 33 项状态检查，含 InputNumber 7 项、Skeleton 16 项、Splitter 5 项、Typography 5 项。Splitter 拖动时另查两个状态的类名与样式，Typography 进入编辑后再检查 textarea。首轮 86 个未命中项均已复核，包含兼容别名、重复项和条件节点。更新 6.7.3 语义清单后复测 Dropdown 的 menu、Checkbox 与 Radio 单体。Checkbox.Group 与 Radio.Group 的独立预览仍待接入。
- 英文亮色对照 React 6.7.3，视口 1440 × 930、DPR 1、Arial。RGB 任一通道差值超过 16 的像素分别为 InputNumber 0/20,736、Skeleton 0/97,104、SkeletonElement 0/59,280、Splitter 0/115,600、Typography 0/55,488。Typography 用 inline-flex 避免提示层包装引入额外空白，操作组外框为 87 × 22 px，React 为 87 × 16 px，内部按钮位置和尺寸一致。首页 14 个预设的 7,505 个全局变量无差异，尚需验证暗色截图、局部主题、嵌套弹层和 RTL。
- 修订 API 所属类型与别名后，待定位从 548 行降到 490 行，其中 38 行为事件候选。已匹配但形态或语义待核的从 152 行增至 216 行。InputNumber 仍需核实 stringMode 的精度语义和引用方法。Typography 还缺 copyable.format、ellipsis.tooltip 与 ellipsis.onEllipsis 的映射。Skeleton、Splitter 的参数均有候选，分别有 10 和 12 行标记差异。接下来优先核对组预览、Form、Notification 与 DatePicker。
- .NET 11 Release 单进程增量构建通过，有警告，本轮关闭分析器并保留源生成。Splitter 卸载测试改由渲染器调度，保留 5 秒限时。3,179 项定向测试和 271 项 StyleGen 测试通过，144 个中英文 SSR 路由结构检查未报错。干净构建和完整回归尚未执行。复现命令见 [第一阶段同步顺序](phase1-execution.md)。

## 2026-12-13 Checkbox.Group 与 Radio.Group

- 补齐 Checkbox.Group 的 Name、DefaultValue，以及 Radio.Group 的 Orientation、OptionType；Radio 单项增加选择回调。分组和单项均支持 React v6 的语义 ClassNames、Styles，并按 item、itemIcon、itemLabel 作用于真实子节点，原有 Blazor 属性继续可用。
- 两种语言加入真实组件组成的分组预览。浏览器在英文浅色、中文暗色紧凑下分别验证 Checkbox 和 Radio 单体/分组：每种模式 332 次节点状态检查，覆盖选择变化、类名和内联样式高亮、取消恢复；组预览 4 个语义节点均命中。
- .NET 11 Release Checkbox/Radio 定向测试 52 项通过；StyleGen 全套 272 项通过；文档重新构建并重启 5945 端口，144 个双语 SSR 页面 API/语义/Token 锚点扫描无待查页面。生成清单中 API 未定位由 490 行降至 480 行，语义差异标记为 238 行；Checkbox 有 20 项、Radio 有 29 项需继续核对形态或其他 API 行为。此批未宣称完整 API 或视觉同步。
- 复现命令：`dotnet test tests/AntDesign.Tests -f net11.0 -c Release --filter 'FullyQualifiedName~.Checkbox.|FullyQualifiedName~.Radio.'`；`ANTD_PATH=/private/tmp/antd-v6-673-src node --test tools/AntDesign.StyleGen/test/*.test.mjs`；`DOCS_THEME=light ... verify-semantic-previews.mjs http://127.0.0.1:5945 --headless en-US checkbox radio` 及 `DOCS_THEME=dark-compact` 的 `zh-CN` 命令。干净构建和完整回归尚未执行。

## 2026-12-13 Form 语义样式

- Form 的 `ClassNames`、`Styles` 已传递到根节点和 FormItem 的 label、content、help、helpItem、extra 五类真实节点；Form 语义示例补传标记字典，避免预览只展示名称却无法定位 DOM。
- FormItem 组件测试首次暴露七个已有断言不包含当前 label `title` 属性，另一个 Name setter 在相同值时重复通知。更新断言并让值未变时短路；Form/FormItem 定向测试 12/12 通过。
- 144 个双语 SSR 路由再次扫描无结构待查页面。Form 六个语义节点在英文浅色和中文暗色紧凑各通过高亮、Styles 检查和取消恢复；.NET 11 Release 文档构建 0 错误。API 未定位行数由 480 降至 478，Form 余 58 行候选需按配置、字段、规则及实例方法归属继续复核。完整构建会产生 486 条现有兼容性/弃用警告。
- 下一批按当前缺口数核对 Notification（39）、DatePicker（32）及共享反馈/选择器能力。此批未覆盖的 Form API、其他主题矩阵、RTL 和干净构建仍待验证。

## 2026-12-13 Notification API 与语义节点

- 对照 React 6.7.3 `notification/interface.ts` 和语义示例，Notice 的 9 个节点及列表 `list`、`listContent` 均已接入 `ClassNames` / `Styles`；列表级配置走 `NotificationGlobalConfig`，通知项级配置走 `NotificationConfig`。
- 补充 React 对应的 `Title` / `Actions` 新属性（保留 `Message` / `Btn` 兼容）、`Closable`、`Role`、`PauseOnHover`、`ShowProgress` 和根节点 `Props`。悬停暂停现可按项或全局关闭，重复 key 与 `UpdateAsync` 会更新别名标题；`Props` 的任意根节点属性会与组件参数合并。
- Notification 定向测试 5/5、StyleGen API 提取/映射测试 35/35 通过。英文亮色和中文暗色紧凑的浏览器语义检查均为 11/11，覆盖每个节点的命中、高亮、释放。文档站 .NET 11 Release 构建 0 错误。
- 修正清单扫描器对服务配置类型的归属识别后，Notification 未映射候选曾由 39 降至 5；后续全局 `MaxCount` 已在 `NotificationGlobalConfig` 实现，超限时移除最早通知，并补充双语配置文档及行为测试。`getContainer` 现以 `ElementReference` 配置并将各 placement 宿主移动到目标元素，清单标注其与 React callback 的形状差异。Notification 定向回归 12/12 通过。当前清单剩余未映射项为 `stack` 与旧 `className`；`showProgress` 的百分比/暂停计时语义及其他配置行为仍待复核。
- StyleGen Notification 所属类型映射用例修复重复 owner 覆盖问题：API 表按 notice `NotificationConfig` 解析，`notification.config` 与全局字段按 `NotificationGlobalConfig` 解析。固定 `ANTD_PATH=/private/tmp/antd-v6-673-src` 后，全套 StyleGen 测试 278/278 通过；未提供该环境变量时默认读取其他 React checkout，会造成 revision/token 测试误报。文档站 net11 Debug 构建 0 错误，5945 本地 SSR 路由仍为 200。
- Notification `getContainer` 增加 DOM 挂载回归：确认通知宿主通过现有 `addElementTo` helper 移至配置元素，且不增加语义节点。通知测试 12/12、StyleGen owner 映射 13/13、文档站 net11 Debug 构建 0 错误；5945 英文 Notification SSR 为 200，HTML 中包含该配置说明。此处 API 映射 JSON 已在 `stack` 实现前生成，不能作为现状统计。

## 2026-12-13 DatePicker 日期边界

- 新增 `MinDate`、`MaxDate`（PublicApi 5.14.0），DatePicker 与 RangePicker 共享同一边界判定。日期模式按天禁用，月、季、年等面板仅在整个周期落到边界外时禁用，边界所在周期仍可选择。补齐 `DefaultOpen` 首次渲染展开行为，两个组件共用实现。
- 中英文 API 文档补充日期边界及初始展开说明。DatePicker 定向测试 48/48 通过，覆盖最小/最大边界选择和 DatePicker、RangePicker 初次展开。StyleGen API 抽取映射确认 `minDate` / `maxDate` 对应 5.14.0、`defaultOpen` 映射到 `DefaultOpen`。
- 尚未完成 min/max 与日期区间、周历、年份面板、时间面板及受控面板导航的 React 对照；这项实现只覆盖选择格状态，不宣称导航箭头已按边界禁用。DatePicker 的其他候选属性和 RangePicker 回调仍待逐项实现与行为验证。

## 2026-12-13 RangePicker 日历变更

- 对齐 React RangePicker `onCalendarChange`：每次起止端点实际变化时触发，允许结束日期尚未选择；事件参数携带当前两端日期、格式化字符串和 `start` / `end` 范围标识。API 标记为 6.7.3，中英文 DatePicker 文档同步说明。
- RangePicker 新增回归覆盖确认前选择起始日期的事件内容。DatePicker 定向测试 49/49、StyleGen 测试 11/11 通过；Development 环境下重新扫描全部 72 个中英文文档路由，页面结构问题为 0。API 清单中 DatePicker 未匹配候选从 31 降至 28，整体从 425 降至 422；其余候选仍须按类型和真实行为逐项核验。
- FormItem 错误消息出现、消失和替换动画已完成 .NET 11 定向回归 19/19，TS lint、类型检查和 bundle 构建通过；浏览器动态反转及主题矩阵尚待验证。

## 2026-12-13 Form 标签逻辑对齐

- 按 React 6.7.3 Form / Form.Item 公共 API 同步 `labelAlign`：新增 `AntLabelAlignType.Start`、`End`，保留 `Left`、`Right`；`Left` 继续输出既有兼容类，同时使用 start 逻辑对齐，`Right` 与 `End` 使用默认结束方向。React 已发布 CSS 含 `.ant-form-item-label-start`，无需另加样式。
- Form 与 FormItem 参数标记 `PublicApi("6.7.0")`；中英文 API 文档补充值、默认行为和旧值映射。StyleGen 抽取确认 Form 的两项 `labelAlign` 均映射成功且版本为 6.7.0。FormItem 定向测试 15/15 通过，覆盖 Start、End 和兼容别名的实际标签节点类名。
- 补齐 React Form 的 `scrollToFirstError` 常用布尔模式：增加默认关闭的 `ScrollToFirstError` 参数，提交失败后按表单字段顺序滚动到首个错误的 FormItem，采用自动滚动和 `nearest` 对齐；常规提交、`Submit()` 和 `SubmitAsync()` 均经过失败处理链路；补充中英文 API 文档。React 的 `ScrollFocusOptions` 对象配置仍未映射，需在 API 差异中保留记录。FormItem 定向回归测试 15/15 通过（覆盖现有语义节点及标签对齐）；API 抽取能匹配到新增参数，但类型映射不会识别 React 联合类型造成的形状差异。
- Form tooltip 增加 Form 默认配置、FormItem 覆盖和 ConfigProvider 默认配置，可传标题模板、图标、位置、箭头、颜色、禁用状态；保留旧 `ToolTip` 字符串参数。StyleGen 将 React `tooltip` 映射到 `TooltipConfig` 并标记 shape-difference（React Props/ReactNode 与 Blazor 配置对象不同）；继承/覆盖测试 16/16 通过。
- FormItem 校验消息同步 React `show-help` 与 `show-help-item` 动画：出现时淡入、上移 5px 并展开高度，消失时淡出、上移并收高后卸载；快速反转时取消旧动画，尊重 reduced-motion。真实校验消息回归 1/1、FormItem 定向测试 16/16、TS bundle 构建通过。消息动画使用 Web Animations API 驱动 React 同款时长变量；仍需浏览器实测布局、视觉与动态校验反转。
- 复查后补齐已显示错误文本被新错误文本替换时的过渡：新消息淡入并上移，保留容器当前高度，不走卸载/收起分支，并加入回归断言验证更新动画模式。针对 helper 的 ESLint、TS `--noEmit` 与 bundle 构建通过；清理构建缓存后，FormItem/Message .NET 11 定向回归 19/19 通过；浏览器动态反转仍待测。
- Form 仍有字段、实例方法、验证配置等候选未逐条核验；映射扫描会混入内部 rc-field-form 属性，未据此把候选计数当成真实缺失数。

## 2026-12-13 Message 悬停计时

- 对齐 React 6.7.3 的 `pauseOnHover`：`MessageConfig.PauseOnHover` 可覆盖全局设置，`MessageGlobalConfig.PauseOnHover` 默认启用。悬停时保存计时剩余时长，离开后按剩余时长续计；更新同 Key 消息时重置计时，销毁消息时取消计时任务。
- 自定义 Icon 已接入消息图标节点。中英文 API 文档、StyleGen 配置类型归属映射已同步；按 React 6.7.3 补齐 Message 的全局/单条 `classNames`、`styles`，以及根节点 `className`、`style`、`onClick`，并让消息列表、列表内容、消息根节点、包装层、图标和标题支持语义定制。StyleGen 映射后 Message 未定位项从 19 降到 3 行；剩余 `getContainer`、`prefixCls`、`stack`。扫描器现识别配置对象上的 C# 生命周期事件，`MessageConfig.OnClose` 的两处文档行不再误报缺失；StyleGen 所有者测试 11/11，FormItem/Message .NET 11 定向回归 19/19；测试覆盖类名/样式合并、点击回调、自定义图标，以及悬停暂停和剩余时长恢复。

## 中英文页面清单

两种语言各 72 个组件，示例数按唯一示例 id 计数，含语义示例。API 列仅表示首屏锚点，Token 列按表格实际行数统计。上述四列的中英文结果一致。节点命中和固定高亮为英文浏览器记录（六个选择器、四个输入及浮层组件、Image、FloatButton、Carousel、Tag、Tour、Transfer、Menu、Tabs、Slider、Drawer、Modal、Spin、InputNumber、Skeleton、Splitter 和 Typography 包含双语条件状态复测），分母分别是预览中列出的节点数和抽测的预览数。多个预览重复使用同一节点时分别统计。未命中列出节点名，需切换状态或打开浮层进一步验证。表中 — 表示上游未要求独立预览。所有组件仍需完整 API、主题与视觉验收。

## 2026-12-22 Cascader、语义预览检查与 DatePicker ShowNow

- Cascader 默认 popup 宽度对齐 React 6.7.3 `popupMatchSelectWidth=false`：按全部列内容定宽并保证不小于触发器；显式 true、数值和嵌套 ConfigProvider 覆盖有回归测试。Cascader 定向测试 22/22，语义浏览器复测通过；已推送提交 `fe6274197`。
- Semantic DOM 预览恢复稳定的内容列/item marker 类，供页面样式和验收器定位；语义验收器接受 light/default 主题属性的 `null` 表示，并容许 Modal 间距中的正常行内空白。英文 light 矩阵其余已运行组件均无错误；Upload 在连续全量导航时等待 WASM 接管超时，随后以独立浏览器重跑通过，验证 4 个语义节点、固定高亮和取消恢复。该轮未覆盖完整暗色/紧凑/RTL 矩阵。
- 对照 React 6.7.3 补充公共 `ShowNow` 参数（4.4.0），通过共享日期基类控制纯日期的当前日期快捷项和日期/时间面板的 Now 操作；参数省略时保留 Blazor `ShowToday` 与现有范围默认行为。同步 React `Customize Panel` demo 的 `ShowNow=false`；5945 浏览器中实际打开该示例，确认自定义面板交互渲染且无页面异常。新增关闭日期快捷项、为带时间范围显式开启 Now 两项测试。DatePicker/RangePicker 定向测试 108/108 通过；.NET 11 文档 WebApp 增量构建 0 错误（45 条已有警告）。中英文 API 文档已更新，StyleGen 确认 `showNow` 映射为 `ShowNow`；生成清单未定位项从 350 降至 348，DatePicker 从 25 降至 24、TimePicker 从 8 降至 7（Cascader 参数同时消除一项）。
- 后续继续按所有者核对 Form、Upload、Table 等高候选组件；完整 API 行为、四种主题、RTL、视觉矩阵和干净构建仍未完成，本阶段目标保持进行中。

| 组件 | 示例数 | API | 预览节点命中 | 固定高亮抽测 | 组件 Token | 全局 Token | 后续复核 |
| --- | ---: | --- | ---: | ---: | ---: | ---: | --- |
| Affix | 6 | 有 | — | — | 0 | 0 | 逐例核对交互和样式 |
| Alert | 17 | 有 | 7/7 | 1/1 | 4 | 31 | 已同步 containerBorderRadius，保留旧名兼容 |
| Anchor | 11 | 有 | 4/4 | 1/1 | 2 | 11 | 已同步 11 个全局引用 |
| App | 3 | 有 | 1/1 | 1/1 | 0 | 4 | 本地补充预览 |
| AutoComplete | 24 | 有 | 9/9 | 1/1 | 24 | 62 | 已测输入、选择、清空和局部弹层。待核自定义输入、键盘及其余属性 |
| Avatar | 12 | 有 | — | — | 12 | 11 | 逐例核对交互和样式 |
| Badge | 14 | 有 | 3/3 | 1/1 | 9 | 18 | 逐例核对交互和样式 |
| BorderBeam | 8 | 有 | — | — | 0 | 3 | 逐例核对交互和样式 |
| Breadcrumb | 9 | 有 | 3/3 | 1/1 | 7 | 12 | 已复测下拉关闭 |
| Button | 23 | 有 | 3/3 | 1/1 | 36 | 40 | 逐例核对交互和样式 |
| Calendar | 7 | 有 | 6/6 | 1/1 | 6 | 33 | 已测非公历日号。待核月界、跨年导航和样式 |
| Card | 16 | 有 | 12/12 | 2/2 | 13 | 22 | 逐例核对交互和样式 |
| Carousel | 7 | 有 | 7/7 | 1/1 | 7 | 7 | 本地预览对照上游 arrows。已测翻页、主题切换和容器变化，待核纵向、RTL 和手势 |
| Cascader | 23 | 有 | 13/13 | 1/1 | 8 | 32 | 含单选 10/10 和多选 13/13。待核搜索、异步加载和键盘 |
| Checkbox | 20 | 有 | 3/3 | 1/1 | 0 | 26 | 组预览已补，独立项与分组 7/7 语义节点已测；逐例核对其他 API 行为 |
| Collapse | 14 | 有 | 5/5 | 1/1 | 10 | 23 | 已复测高度动画和交互 |
| ColorPicker | 9 | 有 | 6/6 | 1/1 | 0 | 46 | 已验证触发器和 popup.container，待核弹层内主题切换 |
| ConfigProvider | 6 | 有 | — | — | 0 | 0 | 逐例核对交互和样式 |
| DatePicker | 36 | 有 | 11/11 | 1/1 | 40 | 69 | MinDate/MaxDate、RangePicker OnCalendarChange、Order 自动排序开关已测；待核周历、面板导航、范围取消、键盘、跨主题和额外面板 |
| Descriptions | 8 | 有 | 6/6 | 1/1 | 10 | 16 | 横纵布局及边框组合已测 |
| Divider | 10 | 有 | 3/3 | 1/1 | 3 | 11 | 逐例核对交互和样式 |
| Drawer | 19 | 有 | 10/10 | 1/1 | 4 | 23 | 拖动区双向复测。wrapper 为扩展，content 兼容 section。待查 push 与 focusable |
| Dropdown | 18 | 有 | 6/6 | 1/1 | 2 | 36 | 新增 menu 节点已定位，根节点高亮已抽测 |
| Empty | 7 | 有 | 4/4 | 1/1 | 0 | 8 | 已补 API 表 |
| Flex | 6 | 有 | — | — | 0 | 3 | 逐例核对交互和样式 |
| FloatButton | 16 | 有 | 11/11 | 2/2 | 0 | 21 | 单体 3/3，分组 8/8。已测点击、悬停与拖拽，待核 RTL、多方向动画及 BackTop 进度环 |
| Form | 62 | 有 | 6/6 | 1/1 | 10 | 六个语义节点的 class/style 与亮暗高亮已测；Preserve=false、ValidateTrigger、ValidateDebounce、ValidateFirst、OnValuesChange、HtmlFor、MessageVariables、InitialValue/InitialValues 优先级及卸载恢复通过定向测试；仍需核对主题矩阵及字段/规则/实例 API |
| Grid | 13 | 有 | — | — | 0 | 0 | 逐例核对交互和样式 |
| Icon | 5 | 有 | — | — | 0 | 0 | 842 项 DOM 已逐一核对，待核暗色对比度及清空性能 |
| Image | 15 | 有 | 13/13 | 1/1 | 6 | 20 | 已验证本地与全屏相册、切图、缩放、关闭重开。待核事件参数、键盘焦点和 RTL |
| Input | 37 | 有 | 11/11 | 1/1 | 17 | 26 | 已验证 Search 子按钮、计数和分隔符，待核清除按钮配置 |
| InputNumber | 21 | 有 | 7/7 | 1/1 | 26 | 37 | 已测清空、步进与输入，待核 stringMode 和引用方法 |
| Layout | 13 | 有 | 2/2 | 1/1 | 16 | 2 | 逐例核对交互和样式 |
| List | 15 | 有 | 2/2 | 1/1 | 11 | 29 | 恢复 14 个普通示例，待复测拖拽 |
| Listy | 9 | 有 | 3/3 | 1/1 | 2 | 16 | 已测虚拟滚动和追加加载 |
| Masonry | 7 | 有 | 2/2 | 1/1 | 0 | 3 | 逐例核对交互和样式 |
| Mentions | 10 | 有 | 4/4 | 1/1 | 20 | 45 | 已验证浮层、清空和键盘选择，待核 RTL、多行及输入法 |
| Menu | 17 | 有 | 10/10 | 1/1 | 55 | 29 | 横向 10、纵向 12、内嵌 11 个节点均已复测。popup.root 与 popup 同节点。待查受控选中和 RTL |
| Message | 8 | 有 | 6/6 | 1/1 | 3 | 28 | pauseOnHover 与语义样式、自定义 Icon 已实现并通过定向测试；仍需核对 getContainer、prefixCls、stack 和浏览器动画表现 |
| Modal | 35 | 有 | 9/9 | 1/1 | 6 | 38 | 复测本地遮罩、关闭重开和滚动锁。待查服务方法与关闭配置 |
| Notification | 9 | 有 | 11/11 | 1/1 | 7 | 33 | 已实现 maxCount、getContainer、stack 阈值折叠/悬停展开及 showProgress 倒计时；定向测试 17/17、.NET 11 组件构建通过。5945 浏览器确认 6 条通知超阈值后折叠，悬停时 6 条全部展开；展开/收起期间六条通知间距均保持 16px；Show progress 可打开通知且渲染 progress 节点。倒计时节奏与悬停暂停时序仍待量化 |
| Pagination | 18 | 有 | 2/2 | 1/1 | 12 | 37 | 逐例核对交互和样式 |
| Popconfirm | 7 | 有 | 6/6 | 1/1 | 1 | 7 | 逐例核对交互和样式 |
| Popover | 7 | 有 | 5/5 | 1/1 | 2 | 13 | 已验证五处语义覆盖，待核嵌套主题和边界翻转 |
| Progress | 14 | 有 | 5/5 | 1/1 | 6 | 15 | 逐例核对交互和样式 |
| QRCode | 14 | 有 | 2/2 | 1/1 | 0 | 10 | 已同步 10 个全局引用 |
| Radio | 29 | 有 | 3/3 | 1/1 | 14 | 29 | 组预览已补，独立项与分组 7/7 语义节点已测；逐例核对其他 API 行为 |
| Rate | 9 | 有 | — | — | 6 | 6 | 逐例核对交互和样式 |
| Result | 12 | 有 | 6/6 | 1/1 | 4 | 14 | 逐例核对交互和样式 |
| Segmented | 10 | 有 | 4/4 | 1/1 | 8 | 24 | 切换已测；classNames/styles root、item、label、icon 四节点及回调已测 |
| Select | 28 | 有 | 10/10 | 1/1 | 24 | 62 | 多选另测 13/13，浅色初始展开已对照。待核其他主题、字体和其余回调 |
| Skeleton | 10 | 有 | 8/8 | 2/2 | 6 | 7 | 主预览及五类占位元素已测 |
| Slider | 17 | 有 | 5/5 | 1/1 | 18 | 13 | 复测多段轨道、键盘、拖动和点击。待核嵌套主题和提示配置 |
| Space | 13 | 有 | 3/3 | 1/1 | 0 | 3 | 逐例核对交互和样式 |
| Spin | 11 | 有 | 5/5 | 1/1 | 4 | 16 | 全屏 mask 兼容根节点，tip 兼容 description。已测进度和全屏示例 |
| Splitter | 12 | 有 | 3/3 | 1/1 | 3 | 17 | 拖动另测 dragger.default 和 dragger.active |
| Statistic | 6 | 有 | 7/7 | 1/1 | 2 | 8 | 逐例核对交互和样式 |
| Steps | 20 | 有 | 18/18 | 1/1 | 11 | 44 | 逐例核对交互和样式 |
| Switch | 7 | 有 | 3/3 | 1/1 | 13 | 16 | 逐例核对交互和样式 |
| Table | 78 | 有 | 13/13 | 1/1 | 31 | 37 | 逐例核对交互和样式 |
| Tabs | 21 | 有 | 8/8 | 1/1 | 26 | 35 | 复测内容区、溢出选择和移除。待核更多菜单配置和 RTL |
| Tag | 16 | 有 | 6/6 | 2/2 | 3 | 25 | 单体 4/4、组 2/2。已测关闭和键盘切换，待核其余变体 |
| TimePicker | 14 | 有 | 9/9 | 1/1 | 40 | 69 | 范围模式另测 9/9。待核 12 小时制、禁用时间和主题切换 |
| Timeline | 16 | 有 | 16/16 | 1/1 | 6 | 11 | 逐例核对交互和样式 |
| Tooltip | 10 | 有 | 3/3 | 1/1 | 2 | 17 | 已测首页主题提示和重复浮层 |
| Tour | 9 | 有 | 12/12 | 1/1 | 4 | 27 | 已测局部遮罩、步骤、封面和主题切换。待核滚动、挂载点和配置 |
| Transfer | 13 | 有 | 29/29 | 1/1 | 6 | 33 | 已测双侧页脚、过滤、单向和双向移动、分页及自定义操作。待核其余模板和 RTL |
| Tree | 14 | 有 | 5/5 | 1/1 | 9 | 35 | 逐例核对交互和样式 |
| TreeSelect | 19 | 有 | 13/13 | 1/1 | 7 | 35 | 含单选 9/9 和多选 13/13。待核勾选联动、过滤和键盘 |
| Typography | 12 | 有 | 4/4 | 1/1 | 2 | 44 | 切换编辑后检查 textarea |
| Upload | 25 | 有 | 4/4 | 1/1 | 2 | 36 | 逐例核对交互和样式 |
| Watermark | 6 | 有 | — | — | 0 | 0 | 逐例核对交互和样式 |

## Form.Item 隐藏字段

- 对照 React 6.7.3 FormItem，增加 `Hidden` 公共参数并使用上游已有的 `.ant-form-item-hidden` 样式类。仅隐藏布局，不移除 FormItem 或其子树，因此字段仍注册在表单并参与验证。
- 中英文 API 文档已补充。新增 bUnit 覆盖隐藏类和子字段仍保留在渲染树中；FormItem 定向测试 16/16 通过。文档站 .NET 11 Debug 构建 0 错误。StyleGen 已识别 `Form.Item.hidden → FormItem.Hidden`，并从未映射清单移除。继续核对隐藏字段提交/校验、受控值以及 Form.Item 其他真实 API 缺口。

## Form 标签 API 对齐

- 对照 React 6.7.3 Form 与 FormItem 标签逻辑，新增 Form `Colon`、`LabelWrap` 和 FormItem `Colon` 参数；支持 `ConfigProvider.Form` 的全局默认值，单项 `Colon` 覆盖表单默认值。横向/内联布局在冒号开启时会清理字符串标签末尾已有的 `:` 或 `：`；关闭冒号时保留原文字并添加上游 `ant-form-item-no-colon` 类；LabelWrap 使用上游 `ant-form-item-label-wrap` 类。
- Form 中英文 API 表与 `PublicApi` 版本元数据已更新。Form/FormItem 定向测试 22/22 通过，文档站 net11 Debug 构建 0 错误，`git diff --check` 通过。测试及构建有仓库原有依赖安全、Analyzer 和文档警告；未做浏览器视觉矩阵，本条行为由 bUnit 覆盖。

## DatePicker 多选与范围排序

- 补上 React 6.7.3 的 `order` 参数（Blazor `Order`，默认 `true`，版本 5.14.0）。RangePicker 初始参数在完整绑定后按 `Order` 处理，避免参数书写顺序导致 `Order=false` 仍提前排序；关闭时保留绑定数组顺序。DatePicker 多选值的读取同样遵循该开关。
- RangePicker 新增默认排序和 `Order=false` 的行为测试；DatePicker/RangePicker 定向测试 564/564 通过。文档站 net11 Debug 构建 0 错误，中英文 API 表更新。尚未验证多选 tag 顺序的浏览器视觉；StyleGen 清单正在刷新。
- 重提取当前 Blazor API 并生成 React-first 映射：75 个 React 声明组件、3039 个 props 中，Form `colon`/`labelWrap` 和 DatePicker `order` 均已精确映射。72 个公开映射组件整体仍有 1315 个扫描候选标记为 missing（含内部声明与子类型差异），后续仍须按 owner 逐个审查，不能视为用户 API 缺口总数。

## 文档站样式编译器归并

- 删除文档站 `CssInJs.CreateStyles` 自有的反射、单位换算和 CSS 规则编译实现；该入口现在将样式交给共享 `StyleFactory.CreateStyles`，保证生成类名、缓存、嵌套规则和匿名对象语义统一。保留 `CssStyleSheet`/`CssText` 兼容包装，避免一次性改变所有文档组件调用点。
- `CssInJs.CreateGlobalStyles` 也复用共享 `CssStyleObject.ToCssRules` 编译嵌套 CSS，避免维护第二套规则生成器。
- 首页样式已从嵌套 `Dictionary<string, object>` 迁移为匿名对象形式的共享 `StyleFactory.CreateStyles`，伪类、RTL、媒体查询用 `CssStyleRule` 描述；页面输出使用 `StyleSheetResult.Css`。其余文档组件的旧字典调用仍待逐批迁移。

## Notification 堆叠与 CSS 编译统一回归

- 按 React 6.7.3 实现 Notification `stack`：默认阈值 3，支持配置阈值；超过阈值时按新通知优先折叠，悬停展开；测量各通知高度并设置层叠偏移，关闭 stack 时清除 JS 写入的尺寸变量。公开设置使用 `OneOf<bool, NotificationStackOptions>`。
- Notification 与 CSS 编译器定向 .NET 测试 17/17、Notification JS 测试 2/2、StyleGen worklist 测试 13/13 通过；组件 net11 Debug 构建成功，`git diff --check` 通过。堆叠效果尚未通过真实浏览器视觉回归。
- 重新从当前源码提取 Blazor API 并生成 React 映射：Notification `stack`、`maxCount`、`getContainer` 均解析到 `NotificationGlobalConfig`，不再以旧 JSON 的 missing 状态误报。新映射总计 72 个目标组件已对应，仍有大量属性形状/映射待审，不能据此声称全 API 同步完成。
- `CssStyleObject.ToCssIdentifier` 修复 camelCase 样式键生成 kebab-case 类名；全局规则使用共享编译器验证，不再依赖旧紧凑格式。`CreateStyles` 的文档包装仍留作兼容入口，文档组件现存字典调用点尚未逐项迁移。
- 首页直接使用共享 `StyleFactory.CreateStyles`，去掉该页对 `CssInJs` / `CssStyleSheet` 兼容包装的依赖；文档站 WebApp net11 Debug 构建 0 错误，Development 模式下 5945 英文首页 SSR 返回 200，输出包含生成类及 grid、RTL 等 CSS 规则。首次 Production 启动因开发静态资源缺失返回 500，改回原本 Development 模式后验证通过。
- 复核首页样式入口后确认匿名对象 `CreateStyles` 已生效（SSR 返回 200，生成 `docs-home-root-*` 类）；StyleGen 全量回归 279/279 通过，`git diff --check` 通过。其余文档页面仍有 17 处旧字典样式定义经兼容包装接入共享编译器，尚未全部转换为匿名对象 `CreateStyles`；不把首页迁移误报为全站完成。
- 将 `MockBrowser`、`GithubButton`、`ContributorsList`、消息语义预览和 Select 样式示例迁至匿名对象 `StyleFactory.CreateStyles`，覆盖嵌套伪类、暗色选择器、媒体查询和多样式键；文档站 net11 Debug 构建 0 错误，StyleFactory 测试 6/6。5945 的首页与 Button 文档 SSR 均 200，并验证 GithubButton 与 contributors 的生成类落在实际 HTML 中。
- 复跑 72 页 API/SSR 清单，已将最新结果写回 [phase1-worklist.md](phase1-worklist.md)：1919 个候选中 774 个未匹配，2121 行文档属性中 412 行未定位，223 行存在类型/语义差异，另有 54 项 Name/Shape 和 183 项弃用声明待复核。修正后的语义预览检测没有再把当前哈希类名误报为缺失。
- 上述迁移后，文档站仍有 12 个 `CssInJs.CreateStyles(..., Dictionary<...>)` 样式定义待迁移；共享字典包装继续保留到剩余调用点完成改写后再移除。
- 随后将 `NavMenu`、`MobileDocsNavigation`、`PrevNextNav` 和 `Monaco` 的 CSS 定义也迁到匿名对象 `CreateStyles`。Select 文档 SSR 200，实际输出 NavMenu、移动导航及前后页导航的生成类；net11 文档站构建 0 错误，`git diff --check` 通过。旧字典定义现剩 8 处；其余调用待逐个迁移，兼容包装尚不能删除。
- 首页推荐卡片 `Recommend` 与 `MainFooter` 也完成迁移，匿名对象规则覆盖卡片悬停/响应式样式，以及 footer 的暗色/浅色、图标、移动布局。net11 文档站构建 0 错误；首页 SSR 200，HTML 确认生成并使用 Recommend 和 Footer 的 root、main、description、container 等样式类。当前扫描到 6 个旧字典样式调用点待迁移，`CssInJs` 兼容包装仍需保留。
- 文档主布局 `MainLayout` 也已迁到匿名对象 `CreateStyles`，保留响应式断点、RTL、暗色背景及局部 `--ant-font-family`。为支持匿名对象声明非标 CSS 属性，`CssStyleObject` 现在能编译 `StyleDeclaration` 属性值，并加入覆盖测试。文档站 net11 Debug 构建 0 错误，StyleFactory 测试 6/6，Select 页 SSR 200 且输出自定义属性；剩余 5 个旧字典样式点。
- Icon 图标目录迁到匿名对象 `CreateStyles`；`SemanticDomPreview` 改为直接使用 `StyleFactory.CreateStyles`，保留运行时生成的任意选择器；`Components`、`CodeBox`、`MainHeader` 也已绕过文档专用包装，直接调用共享 `CreateStyles`。移除了 `CssStyleSheet` 和 `CssInJs.CreateStyles` 兼容层。随后将三个大型静态样式定义也转换为匿名对象；再把 `HomeThemePreview` 的动态 Token 值、主题 swatch 和响应式样式，以及 `SemanticDomPreview` 的动态高亮选择器转换为匿名样式对象。新增 `CssStyleRule.Group` 支持在匿名定义中表达运行时规则集合；Semantic DOM 的全局 portaled 样式仍通过 `CreateGlobalStyles` 生成。Grid `FlexAlign` 与 `UseBreakpoint` demo 也把全局选择器迁成局部生成类。将旧 `CssInJsTests` 中的样式定义测试迁移到共享 API，并添加动态规则组测试。net11 文档站构建 0 错误，StyleFactory/CssInJs 样式相关测试 11/11，5945 首页、Select 和 Grid 路由均为 200；检查首页主题 CSS、swatch 与语义预览生成 CSS。文档站里剩余 `CreateGlobalStyles` 仅用于 portaled 节点高亮，其运行时全局选择器不可绑定到局部组件类；`git diff --check` 通过。Grid 页面 SSR 先显示懒加载占位，尚未通过交互浏览器确认 demo 实例上的类。
- 本轮将 Semantic DOM 的 Markdown reset 与 portaled 高亮规则也改成匿名对象 `CreateStyles`，新增 `CssStyleRule.Global` 显式表达必须跨越生成类作用域的 portal 选择器，并覆盖全局/局部规则同组生成。删除文档专用 `CssInJs.CreateGlobalStyles` 服务以及最后一处样式字典生成入口；剩余的 `Dictionary<string, object>` 均用于 Blazor 属性、表格数据等，不是 CSS 声明。文档站 net11 Debug 构建产物已生成；定向 CreateStyles 测试 5/5 通过，`git diff --check` 通过。尚待用 5945 浏览器验证语义预览的实际全局高亮样式。
- RangePicker 对齐 React 6.7.3 `allowEmpty`：增加 `OneOf<bool, bool[]> AllowEmpty`（默认两端必填），在弹层关闭时提交已选的一端；清空被允许为空的端点时也提交部分范围，必填端点仍不提前提交。避免 `Order=true` 对部分范围排序并把空值挪到另一端。更新 AllowEmpty demo 与中英文 API/说明。API 提取已覆盖 76 个 Blazor 组件、3138 个参数，React 映射为 1584 exact、134 alias、103 shape difference、1313 missing 候选；`allowEmpty → AllowEmpty` 状态为 exact。RangePicker 定向测试 54/54，组件 net11 构建成功，文档 WebApp net11 构建成功，5945 日期文档 SSR 200，`git diff --check` 通过。浏览器自动化连接两次超时，未取得实际交互截图；下次需人工在 5945 检查 AllowEmpty 示例。72 项 worklist 已重跑，DatePicker 缺失项列表不再包含 `allowEmpty`。
- DatePicker/RangePicker 补齐 React 6.7.3 `preserveInvalidOnBlur`，作为共享参数公开并标注 `5.14.0`。输入期间保留原始无效文本；失焦后仅在开启该参数时保留，默认行为仍清空；有效输入、选中日期和清除操作会清除旧草稿。更新双语 API 文档并新增可交互示例。单选保留、范围端点保留、默认失焦清空和范围值未初始化时清除草稿共 4 个新增 bUnit 回归全部通过；DatePicker 测试组 569/569。组件和 Docs WebApp net11 Debug 构建通过，`/en-US/components/datepicker` SSR 200。使用本机 Chrome 实际加载 WASM 示例，输入 `not a date` 并失焦后仍显示原文。重新提取 React 映射后两张 DatePicker API 表均识别 `preserveInvalidOnBlur → PreserveInvalidOnBlur`，DatePicker 待定位项由 26 降至 25；`git diff --check` 通过。

## CreateStyles 统一匿名对象样式入口

- 移除公开的 `CssStyleObject` 字典转换接口，将其内部职责收敛为 `CssStyleCompiler`。样式作者现在统一通过 `StyleFactory.CreateStyles` 将动态匿名对象编译为带哈希类名的 CSS，覆盖简单属性、token/CSS 变量、嵌套选择器和媒体查询；theme token 与 ConfigProvider 字典保留为配置数据结构。
- `CreateStyles` 测试覆盖 camelCase 到 kebab-case、像素与 unitless 数值、零值和 vendor 前缀。定向 net11 测试 6/6 通过，`git diff --check` 通过。
- `IStyleFactory` 现直接公开 `CreateStyles`，使依赖注入的工厂契约也能接收匿名对象样式定义；删除了仅对具体 `StyleFactory` 有效的强转扩展。接口调用回归已包含在 6 项 CreateStyles 定向测试中；文档站 net11 Debug 构建 0 错误。
- 本轮继续清理首页 Theme Preview 的最后一个组件内联 CSS 字典：`Card.Styles` 的 root/body 字典改为 `CreateStyles` 生成的 `mainCard` 类及 `.ant-card-body` 规则，暗色背景也从当前生成主题定义读取。构建后 `/en-US/` SSR 返回 200，输出 mainCard 与 body 规则；`git diff --check` 通过。`CreateStyles`/`StyleFactory` 定向测试 12/12 通过。随后将 HomeThemePreview 测试选择器与 CSS 断言改为验证当前 hash 类和序列化输出；Theme Preview 定向回归 12/12 通过，消除了迁移后使用旧 `adb-*` 类名造成的误报。

## Form variant 级联

- 对齐 React 6.7.3 Form `variant`（5.13.0）：Form 默认 outlined，并将变体级联给 Input、InputNumber、Select、TreeSelect、Cascader、DatePicker、Mentions、AutoComplete 与 OTP；控件显式 Variant 优先，旧 Bordered=false 仍映射为 borderless。Form 文档 demo 改为实际设置 Form.Variant，移除原先用于模拟变体的 CSS。
- Form 定向回归 136/136，CreateStyles 定向测试 7/7，Docs WebApp net11 Debug 构建成功。API 映射将 Form `variant → Variant` 记为 exact。重启实际运行的 5945 WebApp 后用 Chrome 检查 Variant demo：默认 filled 下 Input、InputNumber、Select、DatePicker 均含 filled 类，显式 underlined 的 Input 保持 underlined。

## FormItem ValidateDebounce 与 AntDesign Styles API 文档

- FormItem 新增 `ValidateDebounce`（React 5.9.0），字段变更时延迟规则校验，并取消同字段过期任务；表单提交仍立即校验。中英文 API 文档与 demo 已补齐。
- 新增中英文 AntDesign Styles 文档，覆盖 `IStyleFactory.CreateStyles`、`StyleContext`、`CssStyleRule`、`StyleDeclaration`、`StyleSheetResult` 和 `Cx`，并从主题定制页加入链接。
- 文档明确记录当前边界：`CreateStyles` 仍在方法调用时编译匿名对象，StyleGen 尚未将这些 C# 定义提取为构建阶段 CSS 静态文件。此项与用户要求的静态文件生成能力不等价，需在生成器侧继续实现；不能把 `<style>` 运行时注入称作已完成。
- 对固定 React 6.7.3 源码复核后确认，104 个 dumi 页面/主题/demo 源文件使用 `antd-style` 的 `createStyles`，73 个组件样式源文件使用 `genStyleHooks`。Blazor `CreateStyles` 对应文档和应用样式编写场景；组件自身样式仍按 React 的静态组件样式生成机制同步。React 的 `createStyles` 也是运行时 API，构建期生成 C# 定义的 CSS 文件属于单独的 Blazor 能力。

## Tag Semantic DOM 回调

- 按 React 6.7.3 `TagProps` 与 `CheckableTagGroupProps` 类型补齐 `ClassNamesFunc`、`StylesFunc`。回调接收当前 Blazor 组件实例，返回值覆盖对应静态字典；Tag 的 `root/icon/content/close` 和分组的 `root/item` 均读取回调结果。Card 的同类回调已存在，本次修正映射说明，避免清单误报为静态字典独有。
- 增加 Tag 与 CheckableTagGroup 参数上下文和实际节点输出测试；Tag、CheckableTagGroup 与 Card 定向回归 33/33 通过。API/映射快照重生成，后续仍需在 React 与 Blazor 同条件页面核验计算样式及嵌套 Tag 行为。

## AutoComplete / Mentions AllowClear

- 为 AutoComplete 与 Mentions 接入共享 `AllowClearConfig` 对象：支持图标、aria-label、tabIndex 和 disabled 行为，同时保留原有 bool `AllowClear` 与自定义图标用法。双语 API 页面补充 options 参数。
- ConfigProvider 新增 AutoComplete、Mentions 子树默认配置；嵌套 Provider 对 allow-clear 标志、options 字段和自定义图标逐字段继承。组件显式 `AllowClear`/`AllowClearOptions` 优先于 Provider 值。
- 回归覆盖局部选项、自定义图标/aria-label/tabIndex、禁用状态、Provider 默认值、显式局部关闭及嵌套 Provider 的字段回退；定向 net11 测试 11/11 通过。文档站 net11 Release 构建 0 错误。API 抽取及映射已重生成（75 个 React 声明组件，72 个目标页映射）；最新 worklist 为 2121 行文档 API 中 393 行待定位、223 行形状差异，仍须逐项判断和实现，不能视为完成。

## Pagination Semantic DOM

- 对照 React 6.7.3 `PaginationSemanticType` 与 semantic tests，补齐 `root`/`item` 的静态 `ClassNames`、`Styles` 和基于当前 Pagination 实例计算的回调。样式覆盖实际挂到根列表、页码、简单模式页项以及前后/跳转分页项；保留既有 `Class`、`Style`、`ItemClass`、`ItemStyle`。
- 双语 API 表和 Style demo 已展示静态/动态用法；回归检查 root/item 的输出和 `Disabled` 改变后回调结果。新增测试 1/1 通过，Docs net11 Release 构建 0 错误，API 映射中 `classNames` 与 `styles` 均从 missing 变为 exact；72 页清单未定位行由 393 降至 391。包含 Table demo coverage 的宽泛 Pagination 过滤还触发既有未配置 `tableHelper.bindTableRowHover` 的测试失败，Pagination 语义测试本身单独通过。未取得浏览器实测，本项仍需视觉回归。

## Message Semantic DOM 回调

- 对照 React Message `ArgsProps` 和全局 `ConfigOptions` 的语义样式函数，在 `MessageConfig` 与 `MessageGlobalConfig` 增加 `ClassNamesFunc` / `StylesFunc`。回调按每条消息的类型与参数生成 `root/wrapper/icon/title` 等 slot；全局结果与消息局部结果合并，局部结果后应用。更新同 key 消息时也替换语义回调。
- 新增全局+局部回调优先级测试；该测试 1/1、Message/Notification SemanticDomStructure 测试组 10/10 通过。双语 API 表和函数式 demo 已补齐，Docs net11 Release 构建 0 错误。API 抽取将 MessageConfig/MessageGlobalConfig 归属到 Message 后，72 个目标页的 React 映射统计为 exact 1608、alias 133、shape difference 103、missing 1290；源码候选 1907 项中有 754 项尚未匹配，文档 Property 仍有 391 行待定位。尚未取得新 demo 的实际浏览器运行证据。

## 2026-12-18 Form 值变化回调

- Form 增加 `OnValuesChange` 和泛型 `FormValuesChangeEventArgs<TModel>`，返回变更字段与更新后的模型；Form 保留既有 `OnFieldChanged`，Reset 时抑制值变化通知，并忽略值未实际变化的字段通知。参数与事件数据属性按 PublicApi 标记为 6.7.0。双语 API 说明与 Values change demo 已补齐。
- EditContext 测试覆盖字段值、当前模型、原有 `OnFieldChanged` 同时触发、忽略未变化通知和 Reset；定向测试 2/2 通过。Docs Server net11 Release 构建 0 错误。5945 Development 文档站实际加载 Form 页面；首轮直接跳转时示例仍处于视口外 Skeleton，滚动进入范围后完成懒加载。通过真实输入事件修改 Username，浏览器显示 `Changed: Username = Browser test` 且当前模型更新为 `Browser test / antd@example.com`。仅验证单字段路径，嵌套字段路径和快速连续变更仍需覆盖。
- 按 React 6.7.3 `FormItemProps`（继承的 `FormItemLabelProps.htmlFor`）增加 `FormItem.HtmlFor`，显式目标优先于从子控件取得的 id；显式 null 可取消关联，省略参数则保留自动推导。API 清单映射为 exact，版本标记 6.7.3。新增双语文档和真实 Input demo。FormItem 定向回归 26/26 通过，Docs Server net11 Release 构建 0 错误。5945 浏览器验证自定义关联 `label[for="account-email"]` 指向 `input#account-email`，第二个显式 null 的 label 没有 `for` 属性。
- 用当前 C# 源码重抽 API 清单并重生成 React-first 映射：72 个目标组件有映射，React 3039 个候选属性，Blazor 侧 3207 个参数/回调；映射状态为 exact 1616、alias 133、shape difference 103、missing 1282。映射统计包含内部声明，不等同于 72 页文档缺口计数。React baseline 仍固定于 6.7.3；本轮未以不同工作副本重写组件级 worklist。

## 文档站、Form 校验及 Notification 动画浏览器回归

- 5945 曾以 Release 环境直接运行未发布的 WebApp，缺少开发静态资源清单，导致 CSS、Blazor 脚本等请求失败并呈现无样式页面。改用 `ASPNETCORE_ENVIRONMENT=Development` 运行 Release 构建后，`antd-v6/light.css`、`component-parity.css`、`docs-layout.css` 和 `_framework/blazor.web.js` 均返回正确资源类型；首页渐变 Hero、标题、按钮和 Notification 页面卡片、导航样式在浏览器恢复。5945 保持运行并留有文档页供人工检查。
- 5945 必须在 Development 环境加载 RCL 静态资源清单；Release 直接启动会漏掉文档静态资源。用 Chrome 验证修正后的启动命令后，文档 CSS、组件 JS 均返回成功，Blazor Server circuit 正常连接。
- Form 的 `ValidateTrigger` 浏览器演示已进入交互态：Field A 输入超长值后未即时提示，失焦后显示错误；Field B 输入后立即检查仍无新错误，等待 1.2 秒后显示 debounce 错误。对应 FormItem/EditContext 定向回归 27/27 通过。
- Notification 浏览器检查实际打开 6 条持久通知，DOM 显示阈值以上条目的透明度为 0，悬停后根节点出现 `ant-notification-stack-expanded` 与 `ant-notification-list-hovered`，全部 6 条透明度变为 1。展开/收起 transform 动画期间按当前可视高度逐帧重算 stack offset；在 0、50、100、180、260、340 ms 采样，六条 notice 的相邻间距始终为 16 px。Show progress 示例弹出通知并渲染 `.ant-notification-notice-progress`。倒计时进度变化速率及暂停/继续时序仍待量化。
- Drawer 关闭时保留面板和遮罩直到 `AfterOpenChange(false)`，DrawerService 不再用与组件过渡不同步的固定 300ms 定时器提前移除节点；中断关闭并重新打开时，容器也会检查最新 Visible 状态，避免清理新打开的实例。关闭过渡期间 overlay 根节点裁切视口外的滑动内容以阻止水平滚动条，遮罩同步淡出。Drawer net11 定向回归 60/60；5945 Chrome 实测右侧面板在 45–270ms 连续滑出、约 315ms 到位，遮罩透明度同步从 0.89 降至 0，过渡期间 document 宽度始终等于 viewport（1291px）。
- Modal 点击原点动画对照 React 6.7.3：在 JS 文档捕获阶段记录短期 pageX/pageY；每个 Dialog 实例在开启时独立读取并保存到自己的字段，显式 `MousePosition` 优先，离场期间沿用同一原点。考虑 Blazor Server 事件与渲染往返，将可用窗口设为 1 秒（React 客户端原版为 100ms）。modalHelper 的坐标/过期 JS 测试 2/2 通过，Modal 定向 net11 测试 15/15 通过，组件 net11 Release 构建 0 错误。5945 Chrome 实测打开变换矩阵从 0.2 逐步到 0.997；收起从 0.993 逐步到 0.278，原点始终为点击坐标 `399px 636px`，约 240ms 后隐藏。连续打开三个 Modal 时，三个实例各自保留 `399px 636px`、`812px 935px`、`454px 878px`，确认同屏实例不会覆盖对方的动画原点；另加双实例 MousePosition 回归测试。浏览器页面留在 Modal 文档，所有示例弹窗已关闭。
- FormItem 新增 React `messageVariables`（4.7.0）：自定义占位符用于 `FormValidateErrorMessages` 与规则消息，`label` 变量可覆盖 FormItem 标签；数组默认字段和对象子字段校验继承同一变量映射。测试覆盖 Form 全局 Required 模板中的自定义占位符及 label 覆盖，定向 net11 测试 1/1；Docs Server net11 Release 构建和组件 net8 Release 构建成功。5945 浏览器实际点击新 demo 的 Validate，显示 `Account name is required`。API 映射 exact 增至 1617，missing 降至 1281。netstandard2.1 全组件构建当前因既有 Table OneOf、EditorRequired、IReadOnlySet 与 IJSObjectReference 编译错误失败，错误不涉及本次 Form 改动；需要作为独立兼容性问题跟进。
- FormItem 补齐 React `initialValue`（4.2.0）：当绑定模型字段为空/默认值时采用项级值，模型中已有值优先；初始化值同时成为 `Preserve=false` 移除时的恢复值。测试覆盖空字符串回退、现有模型值优先以及移除恢复，FormItem 定向 net11 测试 33/33；双语 API 行、版本标记与真实绑定 demo 已补。Docs Server net11 Release 构建成功。5945 Chrome 实测 demo 输入分别为 `Initial value from FormItem` 与 `antd@example.com`，确认 fallback 与模型优先级；API 映射 exact 增至 1618，missing 降至 1280。
- Form 增加 React `initialValues` 对应参数（4.0.0）：仅在未传 `Model` 时作为实际绑定模型；两者同时传入则 `Model` 优先，延续 Blazor 的模型编辑语义。回归同时检查表单模型引用与 Input 实际值；定向 net11 测试 1/1 通过。补双语 API 行及 demo，5945 浏览器确认 InitialValues-only 表单值为 `Initial value`，Model+InitialValues 表单值为 `Model value`。从源码重抽并重生成映射后，initialValues 标记 alias；整体映射 exact 1619、alias 133、shape difference 103、missing 1279。Docs Server net11 Release 构建 0 错误。
- FormItem 新增 React `dependencies`（4.5.0）到 Blazor `Dependencies` 映射：依赖字段改变时重新校验当前项的完整规则，普通字段仍按 ValidateTrigger 过滤；采用 `ValidateDebounce` 时继续沿用延迟校验。新增真实依赖校验 demo 与中英文 API 说明。专项 bUnit 1/1、Form 全组 155/155 通过；Docs WebApp net11 Debug 构建成功。5945 浏览器实际输入确认值后修改密码，页面显示密码不匹配错误且确认项 `aria-invalid=true`。重生成的 72 页 worklist 中待定位属性由 353 降至 352，Form 由 23 降至 22；`git diff --check` 通过。
- FormProvider 补齐 React `onFormChange`：字段值变化时传递表单名、`ChangedFields` 和 Provider 中已注册的表单；字段条目含 `Name`、`Value`、`Errors`、`Warnings`、`Touched`、`Validating`，并以 `ChangedValues` 和当前模型补充 Blazor 绑定数据。即使 Form 未设置 `OnValuesChange`，Provider 仍收到字段变更；未命名表单不会注册或触发事件。修复 FormProvider 移除表单时错误地重复订阅完成事件，并在表单销毁时解除 Provider 订阅；同名表单替换也会先解除旧实例。回归覆盖变更字段、未设置 `OnValuesChange`、未命名表单及表单卸载后不再通知；FormProvider 专项 2/2、Form 全组 157/157，StyleGen 清单测试 16/16。Docs WebApp net11 Debug 构建成功；5945 Chrome 改变 Group Name 并失焦，Provider 提示更新为 `basicForm: GroupName: Core Team`。API 清单现为 2121 行中 351 行待定位，Form 21 行；`git diff --check` 通过。
- FormItem 增加 `ValidateFirst`：true 在首条失败规则后停止执行；`parallel` 会执行全部同步规则，再按声明顺序仅显示第一条错误。React 并行异步校验在 Blazor `FormValidationRule.Validator` 上没有一对一异步语义，已在 API 映射和双语文档明确记录。回归分别验证默认收集全部、true 只执行首条、parallel 执行全部且只返回首错；net11 定向测试通过 1/1。新增真实表单 demo。StyleGen 重抽后映射为 1620 exact、133 alias、104 shape difference、1278 missing；有效文档 API 未定位从 375 降至 374。Docs Server net11 Release 构建 0 错误。5945 浏览器点击两个 Validate 按钮复验：默认模式呈现两条规则错误，true 模式只呈现第一条。
- Modal 多实例状态补充组件入口回归：同时渲染两个 `<Modal>`，分别传入不同 `MousePosition`，检查各自 `.ant-modal` 的 `transform-origin` 仍为对应坐标；net11 定向测试 1/1 通过。动画状态保存在每个 Dialog 实例，不使用共享静态字段；先前 5945 浏览器也验证过三个同时打开的 Modal 保留不同点击原点，开合动画使用各自捕获的原点。
- ModalService 并行实例回归：同时创建两个服务 Modal，关闭第一个后检查第二个的 wrap 仍显示且 DOM 未被移除。定向 net11 测试 1/1 通过，覆盖多个同事/服务调用同时打开 Modal 的隔离行为。
- Segmented 补齐 React 6.7.3 `classNames` 与 `styles`：映射至 root、item、label、icon 四个实际节点，并增加接收当前 Segmented 实例的 `ClassNamesFunc` / `StylesFunc`。中英文 API 行和 Semantic Styles 示例已补，API worklist 两条同名缺口结清；净待定位行由 374 降到 372。重新抽取映射后为 1622 exact、133 alias、106 shape difference、1276 missing。Segmented net11 定向测试 6/6，文档 Server net11 Release 构建成功；5945 浏览器确认四节点 class/style 输出正确，并通过点击交互切换到 Stable。
- Table 筛选关闭与默认值初始化：默认筛选值在筛选选项完成注册后应用，并将首次数据刷新安排到渲染完成；`FilterOnClose=false` 从遮罩关闭时仅关闭弹层，不提交暂选项。遮罩点击回调改为等待异步处理。Table 筛选用例 10/10，Table + Overlay net11 回归 49/49 通过。5945 WebApp 浏览器实际打开 Filter and sorter 筛选器后，在页面外触发 mouseup，触发器移除 open 状态且筛选面板节点被卸载，数据未应用暂选条件。bUnit 不会运行由 JS 管理的 open CSS class，因此相关断言改为检查组件受控可见状态。
- ThemeConfig 当前工作树新增的 CSS 变量配置形状包含 `Enabled`、`Prefix` 和 `Key`，并保留 `CssVar=true/false` 的赋值兼容。ConfigProvider、导出器、缓存键和 TokenView 已接入这些选项；ThemeConfigCompilation、ConfigProviderThemeInheritance 与 StaticStyleExporter 定向 net11 回归 19/19 通过。尚未验证运行中组件的自定义前缀、嵌套主题与独立提取文件，不能计为静态提取完成。
- 重新生成 72 页 API 复核清单：React 基线仍为 6.7.3，首屏结构检查中英文均为 0 个待查；有效文档 Property 待定位从 372 降至 364，类型扫描候选从 748 降至 737。清单还将 ConfigProvider 的待定位数从 16 调整为 8，反映已声明的 C# 参数映射。剩余名称候选仍需按组件、所属类型和行为逐项验证，不能据此推断 API 同步完成。
- StyleGen 同步修复：将 React Alert `borderRadius` PublicApi 纳入固定版本 IR，同时保留 C# `AlertComponentToken.BorderRadius` 到实际 `ContainerBorderRadius` 的旧用法映射；同步 672 个组件 token 的定义和 LLM 文档表。生成器独立 token 命令现在可在仅有 React 已生成 token metadata、没有 `tsx/cli` 时运行，并保留已有默认值。进度核对为组件 token 文档 584/584、组件全局 Token 使用 1464/1464，名称/说明/默认值/CSS 变量差异均为 0。StyleGen 三个针对文件共 53/53 通过；系统盘空间恢复后，ThemeConfigCompilation、ConfigProviderThemeInheritance 与 StaticStyleExporter net11 定向回归 22/22 通过。完整 StyleGen 回归为 276 通过、2 失败、1 跳过；两项失败分别依赖固定 React checkout 中缺失的 `tsx/cli` 和 `@ant-design/compatible`，npm registry 当前不可达。
- Form API 复核器补充嵌套所有者映射：`Form.component`、`Form.onFieldsChange`、Form/ Form.Item `tooltip`、Provider 及 Rule 现在按真实 C# 类型核对；`FormValidationRule` 的默认字段、枚举和嵌套规则属性不再误报。新增 resolver 单测 15/15 通过。72 页清单的有效 Property 未定位从 364 降至 353，Form 从 34 降至 23；保留 Form.List、字段依赖联动、Form.ErrorList 和 FieldData 等确实未实现候选。
- 前述浏览器回归通过实际本地文档站验证；不将样式资源修复视为组件主题或 72 页视觉验收的替代。
- 2026-12-22：补齐 `FormValidationRule.WarningOnly`。失败规则不加入 EditContext 错误集合，因此不会阻止表单提交；FormItem 显示 warning 状态和 warning help class，反馈图标上下文与 FormProvider 变更数据均包含警告；重置表单会清除警告。将原有 Warning Only Demo 从手工 `ValidateStatus` 改为真实 URL 校验规则，并补齐中英文说明和 bUnit 重置断言。net11 Form 测试组 158/158、WarningOnly 定向回归通过；Docs WebApp net11 构建 0 错误。5945 浏览器实测错误格式 URL 显示 warning 且提交成功，点击 Fill 改为有效 URL 后 warning 消失。重新生成 API 复核清单后，总待定位从 351 降至 350，Form 从 21 降至 20。固定 React v6.7.3 的 StyleGen 全量测试恢复为 280/280；恢复其本地 npm 依赖后，CSS 基线生成测试成功覆盖组件主题组合。
- 2026-12-22：FormItem 新增 React 6.7.3 `layout`（5.18.0）对应的 `Layout` 覆盖参数，可逐项在 horizontal/vertical 间切换，并据此计算 label 冒号和布局 class。LayoutMultiple demo 改为与 React 一致的混合布局示例，API 表和说明同步更新。net11 FormItem 定向测试 25/25、Docs WebApp 构建 0 错误；5945 浏览器绕过缓存重载后确认水平 Form 中的纵向项、纵向 Form 中的水平项均输出正确 class。API worklist 的 Form 未定位参数由 20 降至 19，总数 350 降至 347；`git diff --check` 通过。
- 2026-12-22：将 React 6.7.3 DatePicker/TimePicker `cellRender`（5.4.0）接到日期、月/年/季度/年代面板及 hour/minute/second/meridiem 时间列。回调上下文提供原始单元格、面板类型、locale、范围端点和时间子类型；未配置新回调时仍按旧 `DateRender`/`MonthCellRender` 渲染。重写 Cell Render demo 并补中英文 API 文档。DatePicker、RangePicker、TimePicker 定向测试 120/120，Docs WebApp net11 构建 0 错误；5945 浏览器打开演示后实际出现自定义的日期单元格。worklist 从 347 降至 344，DatePicker 24→22、TimePicker 7→6；`git diff --check` 通过。
- 2026-12-22：Calendar 补齐 React 6.7.3 的 `cellRender` 和 `fullCellRender`（均为 5.4.0），复用含 `type`、`today`、`locale`、`originNode` 和 `prefixCls` 的日期单元格上下文。新 `cellRender` 覆盖旧 `dateCellRender`/`monthCellRender` 内容，新 `fullCellRender` 覆盖旧完整单元格回调；未设置新回调时保持旧行为。Notice Calendar demo 已改用统一回调并更新双语 API 文档。Calendar 新增日期内容优先级和整格覆盖回归；Calendar、DatePicker、RangePicker、TimePicker 定向测试 122/122，Docs WebApp net11 构建 0 错误。5945 浏览器实际加载 Notice Calendar，42 个日期格中确认 notice 内容输出到 calendar date-content；重新生成 72 页清单后总待定位从 344 降至 342，Calendar 从 2 降至 0。推送继续受 GitHub HTTPS empty-reply 阻塞，GitHub App 对 create-blob 返回 403（integration 无写权限）；本次和上一提交仍留在本地分支。
- 2026-12-22：DatePicker/RangePicker 增加 React `panelRender`（4.5.0）对应的 `PanelRender`，可用 `RenderFragment<RenderFragment>` 包装原始面板及页脚；原片段仍负责面板选择和导航。新增日期/范围两种包装 demo 及中英文 API 行；bUnit 验证单面板和范围双面板均完整保留，Calendar、DatePicker、RangePicker、TimePicker 定向测试 126/126。Docs WebApp net11 构建 0 错误；5945 Chrome 实测打开自定义包装的日期面板，确认外壳中含 1 个面板和 42 个日期格，选择 `2026-11-01` 后输入值更新为 `1/11/2026`。StyleGen 重新生成的 72 页清单中 DatePicker 待定位属性从 22 降至 21；未定位候选剩余 `mode`、图标、后缀、确认/当前日期按钮、自定义 label、tabIndex、pickerValue、showTime 默认值、tagRender 和 separator。另修复 Calendar 内层 DatePickerTemplate 转发漏掉 `FullCellRender` 的问题，避免其回归测试失败。
