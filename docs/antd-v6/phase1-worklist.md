# 第一阶段组件复核清单

React 6.7.3（bf7ab6fd4f），72 个公开组件页。由 phase1-worklist.mjs 读取两端源码并访问本地中英文文档生成。

类型扫描得到 3067 个候选，其中 1485 个尚未匹配。该扫描还包含内部接口。下表独立统计英文文档从 API 标题到 Semantic DOM、Design Token 或 FAQ 前的 Property、Name 和 Shape 表格，包括通过 embed 引用的共享表格，保留子表同名行，覆盖 Icon 等外部包。

共 2121 行有效 Property，其中 670 行未找到同名参数或登记的别名（含 71 行 onXxx 事件候选），71 行已找到参数但带有类型或语义差异标记。另有 54 行 Name 或 Shape 和 183 行弃用项需分别复核。匹配只代表候选，目录内不同子组件可能同名，仍需验证归属、默认值、事件和实际行为。

## 共用能力的复核顺序

按未匹配属性涉及的不同组件数降序，前十项如下。

- `classNames` 涉及 20 个组件
- `styles` 涉及 20 个组件
- `label` 涉及 12 个组件
- `getPopupContainer` 涉及 7 个组件
- `tabIndex` 涉及 7 个组件
- `items` 涉及 7 个组件
- `key` 涉及 7 个组件
- `clearIcon` 涉及 6 个组件
- `title` 涉及 6 个组件
- `icon` 涉及 6 个组件

## 各组件

两种语言有 34 个组件待查页面结构。标记仅检查 React 要求的 API、Semantic DOM、Design Token 标准锚点和示例入口。— 表示本次未发现这些问题。

| 组件 | Property | 待定位 | 已标差异 | Name / Shape | 弃用 | 首屏待查 |
| --- | ---: | ---: | ---: | ---: | ---: | --- |
| Form | 91 | 60 | 0 | 15 | 0 | en/semantic-dom、zh/semantic-dom |
| Notification | 41 | 39 | 0 | 0 | 2 | en/semantic-dom、zh/semantic-dom |
| Typography | 79 | 38 | 0 | 0 | 0 | — |
| DatePicker | 111 | 33 | 0 | 2 | 8 | en/semantic-dom、zh/semantic-dom |
| Image | 53 | 31 | 0 | 0 | 12 | en/semantic-dom、zh/semantic-dom |
| Mentions | 37 | 27 | 0 | 2 | 0 | en/semantic-dom、zh/semantic-dom |
| Upload | 53 | 22 | 3 | 0 | 0 | — |
| Table | 112 | 21 | 17 | 0 | 3 | — |
| AutoComplete | 37 | 20 | 0 | 2 | 10 | en/api |
| Message | 21 | 19 | 0 | 0 | 0 | en/semantic-dom、zh/semantic-dom |
| ConfigProvider | 21 | 18 | 0 | 0 | 2 | — |
| Tree | 54 | 18 | 0 | 1 | 1 | en/semantic-dom、zh/semantic-dom |
| TreeSelect | 69 | 18 | 12 | 2 | 14 | — |
| Modal | 60 | 15 | 0 | 0 | 5 | en/semantic-dom、zh/semantic-dom |
| InputNumber | 34 | 14 | 0 | 3 | 3 | en/semantic-dom、zh/semantic-dom |
| List | 32 | 14 | 0 | 0 | 0 | en/semantic-dom、en/examples、zh/semantic-dom、zh/examples |
| Listy | 14 | 14 | 0 | 5 | 0 | — |
| ColorPicker | 33 | 13 | 7 | 0 | 1 | en/semantic-dom、zh/semantic-dom |
| Tour | 33 | 13 | 0 | 0 | 0 | — |
| Cascader | 51 | 12 | 0 | 2 | 14 | — |
| Menu | 45 | 12 | 0 | 0 | 0 | — |
| Popconfirm | 30 | 12 | 0 | 0 | 4 | en/semantic-dom、zh/semantic-dom |
| Tabs | 36 | 12 | 0 | 0 | 6 | — |
| Slider | 29 | 11 | 0 | 2 | 4 | — |
| TimePicker | 40 | 11 | 0 | 2 | 4 | en/semantic-dom、zh/semantic-dom |
| Popover | 21 | 10 | 0 | 0 | 4 | en/semantic-dom、zh/semantic-dom |
| Steps | 22 | 10 | 0 | 0 | 4 | en/semantic-dom、zh/semantic-dom |
| Breadcrumb | 16 | 9 | 0 | 0 | 0 | en/semantic-dom、zh/semantic-dom |
| Drawer | 29 | 9 | 0 | 0 | 10 | en/semantic-dom、zh/semantic-dom |
| Collapse | 29 | 7 | 0 | 0 | 2 | en/semantic-dom、zh/semantic-dom |
| Input | 56 | 7 | 0 | 2 | 3 | en/semantic-dom、zh/semantic-dom |
| Segmented | 19 | 7 | 0 | 0 | 0 | — |
| Statistic | 28 | 7 | 0 | 0 | 1 | en/semantic-dom、zh/semantic-dom |
| Watermark | 19 | 7 | 0 | 0 | 0 | — |
| Checkbox | 20 | 6 | 0 | 3 | 0 | — |
| Progress | 23 | 6 | 0 | 0 | 2 | en/semantic-dom、zh/semantic-dom |
| Transfer | 29 | 6 | 0 | 0 | 3 | — |
| Alert | 22 | 5 | 0 | 0 | 6 | — |
| Descriptions | 12 | 5 | 0 | 0 | 4 | en/api、en/semantic-dom、zh/api、zh/semantic-dom |
| Masonry | 13 | 5 | 0 | 0 | 0 | — |
| Skeleton | 21 | 5 | 0 | 0 | 0 | en/semantic-dom、zh/semantic-dom |
| Splitter | 20 | 5 | 0 | 0 | 2 | en/api、zh/api |
| Radio | 29 | 4 | 0 | 2 | 0 | en/semantic-dom、zh/semantic-dom |
| Switch | 13 | 4 | 0 | 2 | 0 | en/semantic-dom、zh/semantic-dom |
| Timeline | 14 | 4 | 0 | 0 | 6 | — |
| Tooltip | 21 | 4 | 0 | 0 | 4 | en/semantic-dom、zh/semantic-dom |
| Layout | 15 | 3 | 0 | 0 | 0 | — |
| Pagination | 24 | 3 | 0 | 0 | 0 | en/semantic-dom、zh/semantic-dom |
| Avatar | 13 | 2 | 2 | 0 | 4 | — |
| BorderBeam | 12 | 2 | 0 | 0 | 0 | — |
| Calendar | 16 | 2 | 2 | 0 | 1 | — |
| Rate | 15 | 2 | 0 | 2 | 0 | — |
| Spin | 9 | 2 | 0 | 0 | 2 | en/semantic-dom、zh/semantic-dom |
| Affix | 4 | 1 | 0 | 0 | 0 | — |
| Button | 20 | 1 | 2 | 0 | 1 | — |
| Carousel | 15 | 1 | 1 | 3 | 1 | — |
| QRCode | 15 | 1 | 0 | 0 | 0 | en/semantic-dom、zh/semantic-dom |
| Select | 70 | 1 | 4 | 2 | 15 | — |
| Anchor | 25 | 0 | 0 | 0 | 0 | — |
| App | 3 | 0 | 0 | 0 | 0 | — |
| Badge | 17 | 0 | 4 | 0 | 0 | — |
| Card | 21 | 0 | 5 | 0 | 3 | — |
| Divider | 10 | 0 | 0 | 0 | 2 | — |
| Dropdown | 13 | 0 | 2 | 0 | 4 | en/semantic-dom、zh/semantic-dom |
| Empty | 4 | 0 | 0 | 0 | 1 | en/api、en/semantic-dom、zh/api、zh/semantic-dom |
| Flex | 8 | 0 | 0 | 0 | 0 | — |
| FloatButton | 25 | 0 | 0 | 0 | 1 | — |
| Grid | 17 | 0 | 0 | 0 | 0 | — |
| Icon | 16 | 0 | 0 | 0 | 0 | — |
| Result | 7 | 0 | 0 | 0 | 0 | en/semantic-dom、zh/semantic-dom |
| Space | 13 | 0 | 0 | 0 | 3 | — |
| Tag | 22 | 0 | 10 | 0 | 1 | — |

## 待定位属性

同一组件内同名属性仅在此处合并。原始表名和每一行的候选映射可通过命令的 JSON 输出查看。

- **Affix**　target
- **Alert**　errorIcon、infoIcon、successIcon、warningIcon、disabled
- **AutoComplete**　defaultOpen、defaultValue、popupRender、popupMatchSelectWidth、getPopupContainer、notFoundContent、showSearch、suffix、virtual、onBlur、onChange、onFocus、onSelect、onClear、onInputKeyDown、onPopupScroll、clearIcon、tabIndex、filterOption、onSearch
- **Avatar**　draggable、crossOrigin
- **BorderBeam**　children、items
- **Breadcrumb**　classNames、dropdownIcon、itemRender、styles、dropdownProps、path、menu、title、type
- **Button**　autoInsertSpace
- **Calendar**　cellRender、fullCellRender
- **Carousel**　fade
- **Cascader**　displayRender、expandIcon、fieldNames、optionRender、label、filter、limit、matchInputWidth、render、sort、onSearch、searchIcon
- **Checkbox**　defaultChecked、onBlur、onFocus、defaultValue、name、title
- **Collapse**　activeKey、destroyOnHidden、expandIconPlacement、items、forceRender、label
- **ColorPicker**　classNames、defaultFormat、mode、panelRender、styles、onChangeComplete、toCssString、toHex、toHexString、toHsb、toHsbString、toRgb、toRgbString
- **ConfigProvider**　componentDisabled、componentSize、csp、getPopupContainer、getTargetContainer、iconPrefixCls、locale、popupMatchSelectWidth、popupOverflow、prefixCls、renderEmpty、virtual、warning、disabled、showEffect、triggerType
- **DatePicker**　cellRender、defaultOpen、order、preserveInvalidOnBlur、getPopupContainer、minDate、maxDate、mode、nextIcon、panelRender、prevIcon、suffix、superNextIcon、superPrevIcon、clearIcon、nowButton、okButton、label、tabIndex、pickerValue、showNow、showTime.defaultOpenValue、tagRender、allowEmpty、separator、onCalendarChange
- **Descriptions**　classNames、extra、items、styles、label
- **Drawer**　afterOpenChange、destroyOnHidden、forceRender、focusable、getContainer、push、rootStyle、size、drawerRender
- **Form**　classNames、colon、disabled、component、fields、form、feedbackIcons、initialValues、labelWrap、preserve、scrollToFirstError、styles、validateMessages、validateTrigger、variant、onFieldsChange、onValuesChange、clearOnDestroy、dependencies、getValueFromEvent、getValueProps、hidden、htmlFor、initialValue、messageVariables、normalize、shouldUpdate、trigger、validateDebounce、validateFirst、valuePropName、add、move、remove、errors、onFormChange、warnings、touched、validating、value、defaultField、enum、len、max、message、min、pattern、transform、type、warningOnly、whitespace
- **Image**　progress、percent、render、closeIcon、cover、focusTrap、getContainer、mask、maxScale、minScale、movable、open、rootClassName、scaleStep、wheel、onOpenChange、onTransform、countRender、onChange
- **Input**　clearIcon、label、tabIndex、searchIcon、visible、onVisibleChange
- **InputNumber**　allowClear、changeOnBlur、classNames、decimalSeparator、readOnly、styles、stringMode、mode、onClear、onPressEnter、onStep、clearIcon、label、tabIndex
- **Layout**　hasSider、reverseArrow、zeroWidthTriggerStyle
- **List**　locale、renderItem、rowKey、position、align、column、gutter、xs、sm、md、lg、xl、xxl、xxxl
- **Listy**　classNames、group、height、itemRender、items、rowHoverable、rowKey、scrollWidth、sticky、styles、virtual、onScroll、key、title
- **Masonry**　children、column、data、height、key
- **Mentions**　allowClear、autoSize、classNames、defaultValue、filterOption、getPopupContainer、notFoundContent、popupRender、split、size、validateSearch、onBlur、onChange、onClear、onFocus、onResize、onSelect、onPopupScroll、options、styles、clearIcon、disabled、label、tabIndex、key
- **Menu**　expandIcon、forceSubMenuRender、items、subMenuCloseDelay、subMenuOpenDelay、tooltip、onDeselect、onSelect、label、popupOffset
- **Message**　content、duration、onClose、classNames、icon、pauseOnHover、key、styles、onClick、getContainer、maxCount、prefixCls、rtl、stack、top
- **Modal**　classNames、destroyOnHidden、focusable、style、styles、scrollLock、afterOpenChange、className、content、focusable.autoFocusButton、icon、disabled、onClose
- **Notification**　actions、className、classNames、closable、closeIcon、description、duration、showProgress、pauseOnHover、icon、key、title、placement、role、style、styles、onClick、props、bottom、getContainer、rtl、stack、top、maxCount
- **Pagination**　classNames、components、styles
- **Popconfirm**　showCancel、description、onPopupClick、align、arrow、autoAdjustOverflow、color、classNames、defaultOpen、fresh、styles、zIndex
- **Popover**　classNames、styles、align、autoAdjustOverflow、color、defaultOpen、fresh、zIndex
- **Progress**　classNames、styles、success、rounding、percentPosition、gapPlacement
- **QRCode**　bgColor
- **Radio**　optionType、orientation、size、label
- **Rate**　onChange、onHoverChange
- **Segmented**　classNames、orientation、styles、vertical、shape、name、tooltip
- **Select**　key
- **Skeleton**　round、width、rows、block
- **Slider**　keyboard、orientation、range、startPoint、tooltip、onChangeComplete、autoAdjustOverflow、open、placement、getPopupContainer、formatter
- **Spin**　fullscreen、percent
- **Splitter**　onCollapse、orientation、vertical、onResizeEnd、onResizeStart
- **Statistic**　classNames、formatter、loading、styles、onChange、type
- **Steps**　classNames、iconRender、initial、maxCount、orientation、styles、titlePlacement、variant、items、content
- **Switch**　classNames、defaultChecked、defaultValue、styles
- **Table**　columns、components、expandable、pagination、rowSelection、scroll、nativeElement、scrollTo、sorter、placement、columnWidth、showExpandColumn、renderCell、selectedRowKeys、defaultSelectedRowKeys、onSelect、x、y、text
- **Tabs**　addIcon、items、more、removeIcon、destroyOnHidden、closeIcon、label、icon、popupRender、DropdownProps
- **TimePicker**　cellRender、changeOnScroll、getPopupContainer、hideDisabledOptions、showNow、suffix、onCalendarChange、clearIcon、label、tabIndex、order
- **Timeline**　content、icon、loading、title
- **Tooltip**　align、defaultOpen、fresh、zIndex
- **Tour**　arrow、closeIcon、gap、placement、scrollIntoViewOptions、getPopupContainer、target、nextButtonProps、prevButtonProps
- **Transfer**　actions、selectionsIcon、oneWay、pagination、filteredItems、onItemSelectAll
- **Tree**　allowDrop、classNames、fieldNames、filterTreeNode、height、loadData、loadedKeys、motion、styles、switcherLoadingIcon、titleRender、treeData、virtual、onDoubleClick、onDragOver、onLoad、onRightClick、expandAction
- **TreeSelect**　defaultValue、fieldNames、listHeight、notFoundContent、treeDataSimpleMode、treeExpandAction、treeLoadedKeys、treeNodeLabelProp、virtual、label、filterTreeNode、treeNodeFilterProp、checkable、disableCheckbox、isLeaf、key、selectable、title
- **Typography**　classNames、styles、onClick、placement、format、icon、tabIndex、text、tooltips、onCopy、autoSize、editing、enterIcon、maxLength、tooltip、triggerType、onCancel、onEnd、onStart、defaultExpanded、expandable、expanded、rows、suffix、symbol、onEllipsis、onExpand、duration
- **Upload**　customRequest、iconRender、isImageUrl、itemRender、previewFile、progress、onFocus、uid、lastModifiedDate、crossOrigin、percent、status、thumbUrl、url、filename、file、onProgress、onError、onSuccess、format、filter
- **Watermark**　inherit、font、onRemove、text、color、textAlign
