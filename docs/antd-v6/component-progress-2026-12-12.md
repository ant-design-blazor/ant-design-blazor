# Blazor v6 组件文档检查进度（更新至 2026-12-13）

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

## 中英文页面清单

两种语言各 72 个组件，示例数按唯一示例 id 计数，含语义示例。API 列仅表示首屏锚点，Token 列按表格实际行数统计。上述四列的中英文结果一致。节点命中和固定高亮为英文浏览器记录（Select 含条件状态复测），分母分别是预览中列出的节点数和抽测的预览数。多个预览重复使用同一节点时分别统计。未命中列出节点名，需切换状态或打开浮层进一步验证。表中 — 表示上游未要求独立预览。所有组件仍需完整 API、主题与视觉验收。

| 组件 | 示例数 | API | 预览节点命中 | 固定高亮抽测 | 组件 Token | 全局 Token | 后续复核 |
| --- | ---: | --- | ---: | ---: | ---: | ---: | --- |
| Affix | 6 | 有 | — | — | 0 | 0 | 逐例核对交互和样式 |
| Alert | 17 | 有 | 7/7 | 1/1 | 4 | 31 | 已同步 containerBorderRadius，保留旧名兼容 |
| Anchor | 11 | 有 | 4/4 | 1/1 | 2 | 11 | 已同步 11 个全局引用 |
| App | 3 | 有 | 1/1 | 1/1 | 0 | 4 | 本地补充预览 |
| AutoComplete | 24 | 有 | 3/9 | 1/1 | 24 | 62 | 已补英文 API 入口。待核 clear、placeholder、popup.list、popup.listItem、popup.root、prefix |
| Avatar | 12 | 有 | — | — | 12 | 11 | 逐例核对交互和样式 |
| Badge | 14 | 有 | 3/3 | 1/1 | 9 | 18 | 逐例核对交互和样式 |
| BorderBeam | 8 | 有 | — | — | 0 | 3 | 逐例核对交互和样式 |
| Breadcrumb | 9 | 有 | 3/3 | 1/1 | 7 | 12 | 已复测下拉关闭 |
| Button | 23 | 有 | 3/3 | 1/1 | 36 | 40 | 逐例核对交互和样式 |
| Calendar | 7 | 有 | 6/6 | 1/1 | 6 | 33 | 逐例核对交互和样式 |
| Card | 16 | 有 | 12/12 | 2/2 | 13 | 22 | 逐例核对交互和样式 |
| Carousel | 7 | 有 | 2/7 | 1/1 | 7 | 7 | 本地补充预览。待核 root、list、track、slide、dots |
| Cascader | 23 | 有 | 6/13 | 1/1 | 8 | 32 | 已修复类名重复注册。待核 item、itemContent、itemRemove、placeholder、popup.list、popup.listItem、popup.root |
| Checkbox | 17 | 有 | 3/3 | 1/1 | 0 | 26 | 逐例核对交互和样式 |
| Collapse | 14 | 有 | 5/5 | 1/1 | 10 | 23 | 已复测高度动画和交互 |
| ColorPicker | 9 | 有 | 4/6 | 1/1 | 0 | 46 | 待核 description、popupOverlayInner |
| ConfigProvider | 6 | 有 | — | — | 0 | 0 | 逐例核对交互和样式 |
| DatePicker | 36 | 有 | 4/12 | 1/1 | 40 | 69 | 已同步 69 个全局引用。待核 popup、popup.body、popup.container、popup.content、popup.footer、popup.header、popup.item、popup.root |
| Descriptions | 8 | 有 | 6/6 | 1/1 | 10 | 16 | 横纵布局及边框组合已测 |
| Divider | 10 | 有 | 3/3 | 1/1 | 3 | 11 | 逐例核对交互和样式 |
| Drawer | 19 | 有 | 11/12 | 1/1 | 4 | 23 | 待核 dragger |
| Dropdown | 18 | 有 | 5/5 | 1/1 | 2 | 36 | 逐例核对交互和样式 |
| Empty | 7 | 有 | 4/4 | 1/1 | 0 | 8 | 已补 API 表 |
| Flex | 6 | 有 | — | — | 0 | 3 | 逐例核对交互和样式 |
| FloatButton | 16 | 有 | 13/20 | 2/2 | 0 | 21 | 待核 list、trigger、triggerContent、triggerIcon、content、itemContent |
| Form | 58 | 有 | 6/6 | 1/1 | 10 | 31 | 逐例核对交互和样式 |
| Grid | 13 | 有 | — | — | 0 | 0 | 逐例核对交互和样式 |
| Icon | 5 | 有 | — | — | 0 | 0 | 842 项 DOM 已逐一核对，待核暗色对比度及清空性能 |
| Image | 15 | 有 | 6/13 | 1/1 | 6 | 20 | 待核 placeholder.progress.content、popup.actions、popup.body、popup.close、popup.footer、popup.mask、popup.root |
| Input | 37 | 有 | 7/11 | 1/1 | 17 | 26 | 待核 button.content、button.icon、button.root、separator |
| InputNumber | 20 | 有 | 5/6 | 1/1 | 26 | 37 | 已同步 37 个全局引用。待核 actions |
| Layout | 13 | 有 | 2/2 | 1/1 | 16 | 2 | 逐例核对交互和样式 |
| List | 15 | 有 | 2/2 | 1/1 | 11 | 29 | 恢复 14 个普通示例，待复测拖拽 |
| Listy | 9 | 有 | 3/3 | 1/1 | 2 | 16 | 已测虚拟滚动和追加加载 |
| Masonry | 7 | 有 | 2/2 | 1/1 | 0 | 3 | 逐例核对交互和样式 |
| Mentions | 10 | 有 | 2/4 | 1/1 | 20 | 45 | 待核 popup、suffix |
| Menu | 17 | 有 | 11/13 | 1/1 | 55 | 29 | 已复测内嵌子菜单动画和分类导航。待核 popup、popup.root |
| Message | 8 | 有 | 6/6 | 1/1 | 3 | 28 | 逐例核对交互和样式 |
| Modal | 35 | 有 | 8/9 | 1/1 | 6 | 38 | 待核 root |
| Notification | 9 | 有 | 11/11 | 1/1 | 7 | 33 | 逐例核对交互和样式 |
| Pagination | 18 | 有 | 2/2 | 1/1 | 12 | 37 | 逐例核对交互和样式 |
| Popconfirm | 7 | 有 | 6/6 | 1/1 | 1 | 7 | 逐例核对交互和样式 |
| Popover | 7 | 有 | 5/5 | 1/1 | 2 | 13 | 逐例核对交互和样式 |
| Progress | 14 | 有 | 5/5 | 1/1 | 6 | 15 | 逐例核对交互和样式 |
| QRCode | 14 | 有 | 2/2 | 1/1 | 0 | 10 | 已同步 10 个全局引用 |
| Radio | 22 | 有 | 3/3 | 1/1 | 14 | 29 | 逐例核对交互和样式 |
| Rate | 9 | 有 | — | — | 6 | 6 | 逐例核对交互和样式 |
| Result | 12 | 有 | 6/6 | 1/1 | 4 | 14 | 逐例核对交互和样式 |
| Segmented | 10 | 有 | 4/4 | 1/1 | 8 | 24 | 切换与语义高亮已实测 |
| Select | 28 | 有 | 10/10 | 1/1 | 24 | 62 | 多选另测 13/13，待核字体、主题及其余回调 |
| Skeleton | 9 | 有 | 6/7 | 1/1 | 6 | 7 | 待核 paragraph |
| Slider | 17 | 有 | 3/5 | 1/1 | 18 | 13 | 待核 track、tracks |
| Space | 13 | 有 | 3/3 | 1/1 | 0 | 3 | 逐例核对交互和样式 |
| Spin | 9 | 有 | 6/7 | 1/1 | 4 | 16 | 待核 mask |
| Splitter | 12 | 有 | 4/5 | 1/1 | 3 | 17 | 已补 API 表。待核 dragger.active |
| Statistic | 6 | 有 | 7/7 | 1/1 | 2 | 8 | 逐例核对交互和样式 |
| Steps | 20 | 有 | 18/18 | 1/1 | 11 | 44 | 逐例核对交互和样式 |
| Switch | 7 | 有 | 3/3 | 1/1 | 13 | 16 | 逐例核对交互和样式 |
| Table | 78 | 有 | 13/13 | 1/1 | 31 | 37 | 逐例核对交互和样式 |
| Tabs | 21 | 有 | 6/8 | 1/1 | 26 | 35 | 待核 body、popup.root |
| Tag | 16 | 有 | 6/10 | 2/2 | 3 | 25 | 待核 item、close、content、icon |
| TimePicker | 14 | 有 | 4/10 | 1/1 | 40 | 69 | 与 DatePicker 共用 69 个全局引用。待核 popup、popup.container、popup.content、popup.footer、popup.item、popup.root |
| Timeline | 16 | 有 | 16/16 | 1/1 | 6 | 11 | 逐例核对交互和样式 |
| Tooltip | 10 | 有 | 3/3 | 1/1 | 2 | 17 | 已测首页主题提示和重复浮层 |
| Tour | 9 | 有 | 9/12 | 1/1 | 4 | 27 | 待核 cover、indicator、indicators |
| Transfer | 13 | 有 | 26/29 | 1/1 | 6 | 33 | 待核 footer、source.footer、target.footer |
| Tree | 14 | 有 | 5/5 | 1/1 | 9 | 35 | 逐例核对交互和样式 |
| TreeSelect | 19 | 有 | 5/13 | 1/1 | 7 | 35 | 已修复类名重复注册。待核 item、itemContent、itemRemove、placeholder、popup.item、popup.itemSwitcher、popup.itemTitle、popup.root |
| Typography | 12 | 有 | 3/4 | 1/1 | 2 | 44 | 待核 textarea |
| Upload | 25 | 有 | 4/4 | 1/1 | 2 | 36 | 逐例核对交互和样式 |
| Watermark | 6 | 有 | — | — | 0 | 0 | 逐例核对交互和样式 |
