# v6 第一阶段同步顺序

本轮基线为 React 6.7.3，提交 `bf7ab6fd4f786344d96bc8b818e14bdb09150522`。范围沿用 [迁移需求](../../.vibedev/specs/antd-v6-css-variable-theme-migration/requirements.md)，并将当前目标要求的公开 API 行为、C# Token、文档和语义预览纳入本阶段验收。保留 Blazor 已有调用方式。ProComponents 不计入。完整移植所有上游测试可以独立进行。

[按组件排列的 API 复核清单](phase1-worklist.md) · [中英文页面、示例和 Token 表](component-progress-2026-12-12.md) · [生成数据检查](phase1-progress.json)

## 先用运行结果决定优先级

| 证据 | 本轮结果 | 对后续工作的影响 |
| --- | --- | --- |
| 版本与组件范围 | 72 个公开组件页与 72 个样式目录的成员不同。Grid 涉及 Row、Col，TimePicker 复用 DatePicker，Icon 来自独立包，BackTop 归入 FloatButton | 以公开组件页为入口，保留源目录、子组件、配置对象和依赖的对应关系 |
| 全局主题 | 12 个 C# 算法场景共 6432 个值。浏览器对 14 个首页预设逐个检查 7505 个全局值，V4 预设修复前有 21 处差异，修复后为 0 | 保留自动回归，下一步比组件局部覆盖、嵌套和浮层。该检查只验证固定预设的全局变量 |
| 文档 | 中英文 144 个路由的首屏结构待查组件从 34 降至 0。更新 Checkbox.Group、Radio.Group 独立语义预览后，英文浅色和中文暗色紧凑各检查 332 次节点状态。两种模式的组选择、ClassNames、Styles、高亮和恢复均通过 | 首轮未命中的 86 项均已复核，包含别名、重复项和条件节点。仍需按组件逐项验证其余 ClassNames、Styles 与高亮作用范围 |
| 公开 API | 最新清单为 2121 行非弃用 Property，350 行待定位，其中 25 行为事件候选；229 行找到参数但带有类型或语义差异标记。Form.Item.hidden、Form.Colon/LabelWrap、FormItem.Colon/Dependencies、FormProvider.OnFormChange、FormValidationRule.WarningOnly、DatePicker.Order、RangePicker.allowEmpty 和 DatePicker.preserveInvalidOnBlur 已实现；React-first 映射已识别这些新增属性 | 按所有者确认映射，保留方法、嵌套配置、弃用项和类型提取独有项。Checkbox/Radio 分组新增默认选择、Name、Orientation、OptionType 及选项事件映射；Form 的 classNames/styles 已接入六个实际节点；匹配名称仍不能证明行为一致 |
| 统计偏差实例 | Notification 显示 39 行待定位，实际 NotificationConfig 已有 Duration、Description 等成员。Select 仅剩的未匹配行是 OptGroup.key | 先查参数、配置类、服务、泛型基类、模板和事件绑定，再决定是否新增组件 API |

## 实施顺序

**两个方向同时推进，共用一次构建。** 主题和文档检查可以与 API 功能修复并行。修改同一组件时由一处实现同时补齐接口、DOM、样式和中英文示例。每一批先跑受影响的测试，再跑共享依赖的回归。

| 顺序 | 主题与页面 | API 与组件 | 通过条件 |
| --- | --- | --- | --- |
| 1 | 用 Select 和 Icon 校准浏览器、字体、视口、滚动位置和示例加载。对照首页 Components / Dashboard 与复制配置结果 | 用 Select 验证受控值、多选、清空、搜索、键盘、翻转、关闭与回调参数。用 Icon 验证主题筛选、搜索、复制与双色 | 每个差异有同条件 React / Blazor 记录。先确定来自文档、主题或组件哪一层 |
| 2 | 已统一预览注册、补齐中英文入口。26 个组件每种语言覆盖 332 次节点状态检查，含 Checkbox.Group 和 Radio.Group 预览。其他覆盖日期与时间的两种模式、输入框、浮层、图片预览、悬浮按钮、走马灯、标签、新手引导、穿梭框、菜单、页签、滑块、抽屉、对话框、加载指示器、数字输入框、骨架屏、分隔面板和排版。继续核对主题变体及剩余条件节点 | 仍需按组件复核 classNames、styles、配置和回调。先查 slot、字典、回调和样式合并顺序，再集中验证 ConfigProvider 和 Tour 的 getPopupContainer | 每个公开 slot 的 class 和 style 实际到达目标节点。弹层打开时切换主题仍继承正确，关闭无残留 |
| 3 | 校验 light、dark、light-compact、dark-compact 下的表单和弹层，覆盖局部主题与全局主题切换 | 先核对 Form、Notification 和 DatePicker 的 20、1 和 25 个待定位候选，连同 TimePicker、Input、AutoComplete 和 Message、Modal、Drawer 验证共用行为。Overlay 相关共用 Dropdown、Tooltip、Popover、Popconfirm 回归 | 先验证受控变更、校验、事件顺序、焦点及挂载容器，再验证禁用、空数据、滚动、RTL 和减少动态效果 |
| 4 | 依赖前述共用组件的复杂示例与首页整体验收 | 按复核后真实缺口从多到少处理 Upload、Table、Tree / TreeSelect、Mentions、Image、Typography，其余按清单逐项结清 | 每项有验证过的 Blazor 用法、行为断言、双语说明和必要的迁移示例。无证据的项继续待查 |
| 5 | 在干净构建上重新生成样式和文档，跑全量 DOM、计算样式、视觉、性能和可访问性检查。复查主题偏好、刷新恢复和增强导航 | 检查所有公开属性、方法和回调。单独验证 54 行 Name / Shape、183 行弃用项以及只出现在源码中的公开接口 | 逐项记录 React 证据、实现、测试、余差。所有未解释或未验证项清零再提交第一阶段合并请求 |

第一批先按功能风险排序，阻断使用的交互错误优先。后续按同一修复能覆盖的组件数、已证实缺口数、回归风险依次排序。将每批新增的行为测试、消除的真实差异和仍待核验项写入进度表。根据前两批实际耗时和剩余功能类型估算时间，不用参数匹配率推算完工日期。

## 控制重复工作

- 固定 React 版本、依赖、字体、两端视口和示例数据。只在升级上游或变更生成逻辑时运行完整 `sync-v6`。主题生成、C# 配置、文档和参考快照统一记录上游提交。
- 每个 API 用「组件、所属类型或子表、属性名、状态」定位，保留 React 原始契约。分别登记直接映射、别名、拆分、组合、服务配置、平台差异和确实缺失。为每一种行为写最小可执行场景，比较前后状态、事件次数与参数。
- 优先复用现有 StyleGen、bUnit、DOM 对比工具和 dim-sum 注册表。生成文件只通过生成器更新。对交互和样式差异用相同数据复现，一次从共享层修复，再跑所有消费者。
- 日常只运行变更组件及共享依赖。浏览器按模板和交互选取代表样例，完整矩阵在每批结束时运行。缺页、超时、JS 异常和示例尚未加载分别记录，禁止计为通过。
- 每批保留同宽截图、DOM、计算样式和可复现的测试命令。对英雄区、主题预览、Semantic DOM、全局主题文档和组件文档分别验收。前一轮通过的场景放入回归，避免反复手工检查同一页面。

## 可重复执行的检查

在 v6 分支仓库根目录运行。设置 `ANTD_PATH` 指向上述提交的 React 检出，安装两端工具依赖并准备 React 的 token.json、token-meta.json。启动 .NET 11 Release 文档站和带调试端口的本机 Chrome。每次更换基线时先核对 StyleGen 清单。

```sh
tools=tools/AntDesign.StyleGen/src
node "$tools/phase1-worklist.mjs" http://127.0.0.1:5945 docs/antd-v6/phase1-worklist.md /tmp/phase1-api.json
node "$tools/verify-preview-tokens.mjs" http://127.0.0.1:5945/en-US/ http://127.0.0.1:9540 > /tmp/phase1-preview.json
node "$tools/verify-semantic-previews.mjs" http://127.0.0.1:5945 http://127.0.0.1:9540 en-US
node "$tools/verify-semantic-previews.mjs" http://127.0.0.1:5945 http://127.0.0.1:9540 zh-CN descriptions select checkbox cascader dropdown menu
for lang in en-US zh-CN; do
  node "$tools/verify-semantic-previews.mjs" http://127.0.0.1:5945 --headless "$lang" auto-complete cascader tree-select select date-picker time-picker
done
DOCS_THEME=light node "$tools/verify-semantic-previews.mjs" http://127.0.0.1:5945 --headless en-US mentions input color-picker popover image float-button carousel tag tour transfer menu tabs slider drawer modal spin input-number skeleton splitter typography checkbox radio dropdown
DOCS_THEME=dark-compact node "$tools/verify-semantic-previews.mjs" http://127.0.0.1:5945 --headless zh-CN mentions input color-picker popover image float-button carousel tag tour transfer menu tabs slider drawer modal spin input-number skeleton splitter typography checkbox radio dropdown
node "$tools/capture-select-previews.mjs" http://127.0.0.1:5945 /tmp/v6-select-previews
node "$tools/capture-select-previews.mjs" http://127.0.0.1:5945 /tmp/v6-tag-previews tag tag-group transfer tour
node "$tools/capture-select-previews.mjs" http://127.0.0.1:5945 /tmp/v6-menu-previews menu tabs slider
node "$tools/capture-select-previews.mjs" http://127.0.0.1:5945 /tmp/v6-feedback-previews drawer modal spin
node "$tools/capture-select-previews.mjs" http://127.0.0.1:5945 /tmp/v6-fields-previews input-number skeleton skeleton-element splitter typography
node "$tools/verify-icon-gallery.mjs" http://127.0.0.1:5945 http://127.0.0.1:9540 en-US
node "$tools/verify-icon-gallery.mjs" http://127.0.0.1:5945 http://127.0.0.1:9540 zh-CN
dotnet test tests/AntDesign.Tests -f net11.0 -c Release --filter 'FullyQualifiedName~InputNumber|FullyQualifiedName~Skeleton|FullyQualifiedName~Splitter|FullyQualifiedName~Typography|FullyQualifiedName~Drawer|FullyQualifiedName~Modal|FullyQualifiedName~Spin|FullyQualifiedName~.Card.|FullyQualifiedName~.Slider.|FullyQualifiedName~Slider_exposes|FullyQualifiedName~SliderSemantic|FullyQualifiedName~.Tabs.|FullyQualifiedName~Tabs_|FullyQualifiedName~TabsSemantic|FullyQualifiedName~MenuSemantic|FullyQualifiedName~AntDesign.Tests.Image.|FullyQualifiedName~Carousel|FullyQualifiedName~Tag|FullyQualifiedName~AntDesign.Tests.Button.|FullyQualifiedName~Button_exposes|FullyQualifiedName~Tour|FullyQualifiedName~Transfer|FullyQualifiedName~FloatButton|FullyQualifiedName~AntDesign.Tests.Icon.|FullyQualifiedName~AntDesign.Tests.Input.|FullyQualifiedName~Mentions|FullyQualifiedName~ColorPicker|FullyQualifiedName~Cascader|FullyQualifiedName~TreeSelect|FullyQualifiedName~AntDesign.Tests.Tree.|FullyQualifiedName~AntDesign.Tests.DatePicker.|FullyQualifiedName~AntDesign.Tests.Calendar.|FullyQualifiedName~AutoComplete|FullyQualifiedName~.Theming.|FullyQualifiedName~OverlayTrigger|FullyQualifiedName~.Dropdown.|FullyQualifiedName~.Popover.|FullyQualifiedName~.Tooltip.|FullyQualifiedName~.Popconfirm.|FullyQualifiedName~.Menu.|FullyQualifiedName~ComponentTokenDocumentationTests|FullyQualifiedName~HomeThemePreview|FullyQualifiedName~IconSearch|FullyQualifiedName~AntDesign.Tests.Select.|FullyQualifiedName~SemanticDomPreviewTests|FullyQualifiedName~DescriptionsSemanticTests|FullyQualifiedName~CollapseDemoParityTests|FullyQualifiedName~TreeSelectSemanticCatalogTests|FullyQualifiedName~.Docs.HeaderResponsiveTests|FullyQualifiedName~.Docs.MenuDocumentationTests'
node --test --test-concurrency=2 tools/AntDesign.StyleGen/test/*.test.mjs
```

清单命令在内存中重读上游类型、公开表格和当前 C# 源码，扫描结果只作为复核入口。JSON 保留每一行的表名、候选参数和标记。主题检查通过 React 预览 hook 和 getDesignToken 取值，比较实际打开的 Blazor 首页主题根节点，遇到差异以非零状态退出并保留浏览器。不要用局部组件的覆盖值替代全局值。

语义检查使用 React 依赖中的 Puppeteer，等待 WebAssembly 接管页面。每个预览抽测一个可见节点，记录固定、样式变化和取消状态，另列出未命中节点。命令失败时检查输出中的 errors。可在语言参数后指定组件名重试。Select 还会在选中非默认值后逐项检查两种模式的节点、样式变化、取消后的选中值和高亮范围，结果见 checkedSlots。英文亮色无头模式还会在 Image 预览打开时切换四种主题，再检查全屏相册和页面内相册能否独立关闭。FloatButton 分别检查独立按钮和按钮组，再进入演示框操作点击、悬停和拖拽。Carousel 在英文亮色下切换四种主题，检查当前面板和容器对齐。无头检查随后进入 390px 宽的本地首页，验证色块和移动端轮播。Tag 分开检查单体和组，验证关闭及键盘切换。Tour 验证局部遮罩、切换步骤、结束与重新打开，并在英文亮色下切换四种主题。Transfer 检查搜索、双向移动、单向移除、禁用项、自定义操作和分页全选。浮层和条件节点需结合示例状态复测。
