// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using AntDesign.Core.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using OneOf;

namespace AntDesign
{
    /**
    <summary>
        <para>A panel which slides in from the edge of the screen.</para>

        <h2>When To Use</h2>
        <para>
            A Drawer is a panel that is typically overlaid on top of a page and slides in from the side.
            It contains a set of information or actions.
            Since the user can interact with the Drawer without leaving the current page, tasks can be achieved more efficiently within the same context.
        </para>
        <list type="bullet">
            <item>Use a Form to create or edit a set of information.</item>
            <item>Processing subtasks. When subtasks are too heavy for a Popover and we still want to keep the subtasks in the context of the main task, Drawer comes very handy.</item>
            <item>When the same Form is needed in multiple places.</item>
        </list>
    </summary>
    <seealso cref="DrawerService" />
    <seealso cref="DrawerOptions" />
    <seealso cref="DrawerRef" />
     */
    [Documentation(DocumentationCategory.Components, DocumentationType.Feedback, "https://gw.alipayobjects.com/zos/alicdn/7z8NJQhFb/Drawer.svg", Title = "Drawer", SubTitle = "抽屉")]
    public partial class Drawer : AntDomComponentBase
    {
        #region Parameters

        [CascadingParameter(Name = "FromContainer")]
        private DrawerRef DrawerRef { get; set; }

        /// <summary>
        /// The content of Drawer.
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>Additional actions rendered in the Drawer header.</summary>
        [Parameter]
        public RenderFragment Extra { get; set; }

        /// <summary>Content rendered in the Drawer footer.</summary>
        [Parameter]
        public RenderFragment Footer { get; set; }

        /// <summary>
        /// The content of Drawer. <para>If <see cref="Content"/> is a string, it will be rendered as HTML.</para>
        /// </summary>
        [Parameter]
        public OneOf<RenderFragment, string> Content
        {
            get => _content;
            set
            {
                _content = value;
                value.Switch(rf => ContentTemplate = rf, str => ContentString = str);
            }
        }

        /// <summary>
        /// Whether a close (x) button is visible on top right of the Drawer dialog or not.
        /// </summary>
        /// <default value="true" />
        [Parameter]
        public bool Closable { get; set; } = true;

        /// <summary>Place the close button before the title or after the header actions.</summary>
        [Parameter] public DrawerClosePlacement ClosePlacement { get; set; }

        /// <summary>Custom contents for the close button.</summary>
        [Parameter] public RenderFragment CloseIcon { get; set; }

        /// <summary>Keep the close action visible but disabled.</summary>
        [Parameter] public bool CloseDisabled { get; set; }

        /// <summary>
        /// Clicking on the mask (area outside the Drawer) to close the Drawer or not.
        /// </summary>
        /// <default value="true" />
        [Parameter]
        public bool MaskClosable { get; set; } = true;

        /// <summary>
        /// Whether to show mask or not.
        /// </summary>
        /// <default value="true" />
        [Parameter]
        public bool Mask { get; set; } = true;

        /// <summary>
        /// Blur the page content behind the drawer mask.
        /// </summary>
        [Parameter]
        public bool MaskBlur { get; set; }

        /// <summary>
        /// Display an active skeleton in place of the drawer content while data is loading.
        /// </summary>
        [Parameter]
        public bool Loading { get; set; }

        /// <summary>
        /// Style for Drawer's mask element.
        /// </summary>
        [Parameter]
        public string MaskStyle { get; set; }

        /// <summary>Semantic class names for Drawer slots.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>Semantic inline styles for Drawer slots.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        /// <summary>Enable dragging the drawer edge to resize the panel.</summary>
        [Parameter]
        public bool Resizable { get; set; }

        /// <summary>Maximum size in pixels when the drawer is resizable. Zero or null means no maximum.</summary>
        [Parameter]
        public int? MaxSize { get; set; }

        /// <summary>Invoked when the user starts resizing the drawer.</summary>
        [Parameter]
        public EventCallback OnResizeStart { get; set; }

        /// <summary>Invoked while resizing, with the new width or height in pixels.</summary>
        [Parameter]
        public EventCallback<int> OnResize { get; set; }

        /// <summary>Invoked when the user finishes resizing the drawer.</summary>
        [Parameter]
        public EventCallback OnResizeEnd { get; set; }

        /// <summary>
        /// Whether to support keyboard esc off
        /// </summary>
        /// <default value="true" />
        [Parameter]
        public bool Keyboard { get; set; } = true;

        private RenderFragment TitleTemplate { get; set; }

        private string TitleString { get; set; }

        private OneOf<RenderFragment, string> _title;

        /// <summary>
        /// The title for Drawer.
        /// </summary>
        [Parameter]
        public OneOf<RenderFragment, string> Title
        {
            get => _title;
            set
            {
                _title = value;
                value.Switch(rf =>
                {
                    TitleTemplate = rf;
                    TitleString = null;
                }, str =>
                {
                    TitleString = str;
                    TitleTemplate = null;
                });
            }
        }

        /// <summary>
        /// The placement of the Drawer, option could be left, top, right, bottom
        /// </summary>
        /// <default value="right" />
        [Parameter]
        public DrawerPlacement Placement { get; set; } = DrawerPlacement.Right;

        /// <summary>
        /// Body style for modal body element. Such as height, padding etc.
        /// </summary>
        [Parameter]
        public string BodyStyle { get; set; }

        /// <summary>
        /// Header style for modal header element. Such as height, padding etc.
        /// </summary>
        [Parameter]
        public string HeaderStyle { get; set; }

        /// <summary>
        /// The class name of the container of the Drawer dialog. 
        /// </summary>
        [Parameter]
        public string WrapClassName { get; set; }

        /// <summary>
        /// Width of the Drawer dialog, only when placement is 'left' or 'right'.
        /// </summary>
        /// <default value="378" />
        [Parameter]
        public string Width { get; set; } = "378";

        /// <summary>
        /// Height of the Drawer dialog, only when placement is 'top' or 'bottom'.
        /// </summary>
        /// <default value="378" />
        [Parameter]
        public string Height { get; set; } = "378";

        /// <summary>
        /// The z-index of the Drawer.
        /// </summary>
        /// <default value="1000" />
        [Parameter]
        public int ZIndex
        {
            get { return _zIndex; }
            set
            {
                _zIndex = value;
                if (_zIndex == DefaultZIndez)
                    _zIndexStyle = "";
                else
                    _zIndexStyle = $"z-index: {_zIndex};";
            }
        }

        private string InnerZIndexStyle => (_status.IsOpen() || _status == ComponentStatus.Closing || _leaving) ? _zIndexStyle : "z-index:-9999;";

        /// <summary>
        /// The the X coordinate offset(px), only when placement is 'left' or 'right'.
        /// </summary>
        /// <default value="0" />
        [Parameter]
        public int OffsetX { get; set; } = 0;

        /// <summary>
        /// The the Y coordinate offset(px), only when placement is 'top' or 'bottom'.
        /// </summary>
        /// <default value="0" />
        [Parameter]
        public int OffsetY { get; set; } = 0;

        /// <summary>
        /// Whether the Drawer dialog is visible or not.
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool Visible
        {
            get => _isOpen;
            set
            {
                if (_isOpen && !value)
                {
                    _status = ComponentStatus.Closing;
                    _leaving = true;
                }
                else if (!_isOpen && value)
                {
                    _status = ComponentStatus.Opening;
                    _leaving = false;
                }
                _isOpen = value;
            }
        }

        /// <summary>Whether the drawer is open. React-compatible alias for <see cref="Visible"/>.</summary>
        [Parameter]
        public bool? Open
        {
            get => _isOpen;
            set
            {
                if (value.HasValue) Visible = value.Value;
            }
        }

        /// <summary>
        /// EventCallback trigger on Visible was changed.
        /// </summary>
        [Parameter]
        public EventCallback<bool> VisibleChanged { get; set; }

        /// <summary>Callback for changes to the React-compatible <see cref="Open"/> parameter.</summary>
        [Parameter]
        public EventCallback<bool> OpenChanged { get; set; }

        /// <summary>
        /// Specify a callback that will be called before drawer displayed
        /// </summary>
        [Parameter]
        public EventCallback OnOpen { get; set; }

        /// <summary>
        /// Specify a callback that will be called when a user clicks mask, close button or Cancel button.
        /// </summary>
        [Parameter]
        public EventCallback OnClose { get; set; }

        [Parameter]
        public RenderFragment Handler { get; set; }

        [Inject] private ClientDimensionService ClientDimensionService { get; set; }

        private OneOf<RenderFragment, string> _content;

        private string ContentString { get; set; }

        private RenderFragment ContentTemplate { get; set; }

        #endregion Parameters

        private ComponentStatus _status;
        /// <summary>Panel size in pixels, a CSS length, "default" (378px) or "large" (736px).</summary>
        [Parameter] public string Size { get; set; }

        /// <summary>Styles on the outer drawer, including its mask.</summary>
        [Parameter] public string RootStyle { get; set; }

        /// <summary>Constrain the drawer to its positioned parent.</summary>
        [Parameter] public bool Inline { get; set; }

        /// <summary>Optional element that receives the drawer.</summary>
        [Parameter] public ElementReference? GetContainer { get; set; }

        /// <summary>Wrap the drawer panel in a custom template.</summary>
        [Parameter] public RenderFragment<RenderFragment> DrawerRender { get; set; }

        /// <summary>Keep the panel mounted when closed. When omitted, preserve eager Blazor rendering.</summary>
        [Parameter] public bool? ForceRender { get; set; }

        /// <summary>Unmount the panel after it finishes closing.</summary>
        [Parameter] public bool DestroyOnHidden { get; set; }

        /// <summary>Invoked when the transition to an open or closed drawer finishes.</summary>
        [Parameter] public EventCallback<bool> AfterOpenChange { get; set; }

        private bool _leaving;
        private bool RenderPanel => _leaving || ForceRender == true || _isOpen || _status == ComponentStatus.Closing
            || (!DestroyOnHidden && (ForceRender == null || _status == ComponentStatus.Closed));
        private int _transition;
        private string _lastSize;
        private DrawerPlacement _resizePlacement;
        private int? _resizeLimit;
        private ElementReference? _mountedContainer;
        private bool _isOpen = default;



        /// <summary>
        /// 设置 Drawer 是否显示，以及显示时候的位置 Offset
        /// </summary>
        private string OffsetTransform
        {
            get
            {
                if (_status.IsNotOpen() || (OffsetX == 0 && OffsetY == 0))
                {
                    return null;
                }

                return Placement switch
                {
                    DrawerPlacement.Left => $"translateX({OffsetX}px);",
                    DrawerPlacement.Right => $"translateX(-{OffsetX}px);",
                    DrawerPlacement.Top => $"translateY({OffsetY}px);",
                    DrawerPlacement.Bottom => $"translateY(-{OffsetY}px);",
                    _ => null
                };
            }
        }

        private const int DefaultZIndez = 1000;

        /// <summary>
        /// 设置 Drawer 是否隐藏，以及隐藏时候的位置 Offset
        /// </summary>
        private string Transform
        {
            get
            {
                if (_status.IsOpen())
                {
                    return null;
                }

                return Placement switch
                {
                    DrawerPlacement.Left => "translateX(-100%)",
                    DrawerPlacement.Right => "translateX(100%)",
                    DrawerPlacement.Top => "translateY(-100%)",
                    DrawerPlacement.Bottom => "translateY(100%)",
                    _ => null
                };
            }
        }

        private bool IsLeftOrRight => Placement == DrawerPlacement.Left || Placement == DrawerPlacement.Right;

        private string PanelSize => StyleHelper.ToCssPixel(_resizedSize?.ToString() ?? (Size switch
        {
            "large" => "736",
            "default" => "378",
            null or "" => IsLeftOrRight ? Width : Height,
            _ => Size
        }));

        private ClassMapper TitleClassMapper { get; set; } = new ClassMapper();

        private ElementReference _wrapperRef;
        private ElementReference _draggerRef;
        private DotNetObjectReference<Drawer> _drawerReference;
        private IJSObjectReference _resizeHandler;
        private int? _resizedSize;
        private string _lastWidth;
        private string _lastHeight;
        private DrawerPlacement? _lastPlacement;
        private bool _isResizing;

        internal string GetSemanticClass(string slot, string baseClass = null)
        {
            var customClass = ClassNames != null && ClassNames.TryGetValue(slot, out var value) ? value : null;
            if (slot == "section" && string.IsNullOrWhiteSpace(customClass)
                && ClassNames != null && ClassNames.TryGetValue("content", out var deprecatedContentClass))
            {
                customClass = deprecatedContentClass;
            }

            return string.Join(" ", new[] { baseClass, customClass }.Where(value => !string.IsNullOrWhiteSpace(value)));
        }

        internal string GetSemanticStyle(string slot, string baseStyle = null, string overrideStyle = null)
        {
            var semanticStyle = Styles != null && Styles.TryGetValue(slot, out var value) ? value : null;
            if (slot == "section" && string.IsNullOrWhiteSpace(semanticStyle)
                && Styles != null && Styles.TryGetValue("content", out var deprecatedContentStyle))
            {
                semanticStyle = deprecatedContentStyle;
            }

            var merged = string.Join(";", new[] { baseStyle, semanticStyle, overrideStyle }
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Select(value => value.Trim().TrimEnd(';')).Where(value => value.Length > 0));
            return merged.Length > 0 ? merged : null;
        }

        private string WrapperStyle => $@"
            {(IsLeftOrRight ? "width" : "height")}:{PanelSize};
            {(Transform != null ? $"transform:{Transform};" : "")}";

        private string _drawerStyle;

        private void SetClass()
        {
            var prefixCls = "ant-drawer";
            ClassMapper.Clear()
                .Add(prefixCls)
                .If($"{prefixCls}-open", () => _isOpen)
                .Add($"{prefixCls}-{Placement.ToString().ToLowerInvariant()}")
                .Add($"{prefixCls}-css-var")
                .If($"{prefixCls}-inline", () => Inline || GetContainer.HasValue)
                .If($"{prefixCls}-rtl", () => RTL)
                ;

            TitleClassMapper.Clear()
                .Add("ant-drawer-header")
                .If("ant-drawer-header-close-only", () => _title.Value == null && Closable && Extra == null)
                ;
        }

        protected override void OnParametersSet()
        {
            if (_lastSize != Size || _lastWidth != Width || _lastHeight != Height || _lastPlacement != Placement)
            {
                _resizedSize = null;
                _lastSize = Size;
                _lastWidth = Width;
                _lastHeight = Height;
                _lastPlacement = Placement;
            }

            SetClass();
            _drawerStyle = OffsetTransform == null ? null : $"transform: {OffsetTransform}";
            base.OnParametersSet();
        }

        protected override async Task OnAfterRenderAsync(bool isFirst)
        {
            if (isFirst)
            {
                await ClientDimensionService.GetScrollBarSizeAsync();
            }

            if (!Inline && GetContainer is { } container && !container.Equals(_mountedContainer))
            {
                await JsInvokeAsync(JSInteropConstants.AddElementTo, Ref, container);
                _mountedContainer = container;
            }

            // The JS drag listener captures the direction and maximum at attach time.
            if (_resizeHandler != null && (!Resizable || _resizePlacement != Placement || _resizeLimit != MaxSize))
            {
                await DisposeResizeHandlerAsync();
                _isResizing = false;
            }

            if (Resizable && _resizeHandler == null)
            {
                _resizePlacement = Placement;
                _resizeLimit = MaxSize;
                _drawerReference ??= DotNetObjectReference.Create(this);
                _resizeHandler = await JsInvokeAsync<IJSObjectReference>(
                    JSInteropConstants.DrawerHelper.Attach,
                    _drawerReference,
                    _wrapperRef,
                    _draggerRef,
                    Placement.ToString().ToLowerInvariant(),
                    MaxSize ?? 0);
            }

            if (_status == ComponentStatus.Opening || _status == ComponentStatus.Closing)
            {
                var opening = _status == ComponentStatus.Opening;
                var version = ++_transition;
                _leaving = !opening;
                _status = opening ? ComponentStatus.Opened : ComponentStatus.Closed;
                if (opening)
                {
                    if (OnOpen.HasDelegate) await OnOpen.InvokeAsync(this);
                    if (OpenChanged.HasDelegate) await OpenChanged.InvokeAsync(true);
                    if (Keyboard && !Inline && !_mountedContainer.HasValue)
                        await FocusAsync(Ref, true);
                }

                if (AfterOpenChange.HasDelegate || !opening)
                {
                    await Task.Delay(300);
                    if (IsDisposed || version != _transition || opening != _isOpen) return;
                    _leaving = false;
                    if (AfterOpenChange.HasDelegate) await AfterOpenChange.InvokeAsync(opening);
                }
                StateHasChanged();
            }

            await base.OnAfterRenderAsync(isFirst);
        }

        [JSInvokable]
        public async Task OnDrawerResizeStarted(int _)
        {
            _isResizing = true;
            if (OnResizeStart.HasDelegate)
            {
                await OnResizeStart.InvokeAsync(this);
            }
            await InvokeAsync(StateHasChanged);
        }

        [JSInvokable]
        public async Task OnDrawerResized(int size)
        {
            _resizedSize = Math.Max(0, MaxSize > 0 ? Math.Min(size, MaxSize.Value) : size);
            if (OnResize.HasDelegate)
            {
                await OnResize.InvokeAsync(_resizedSize.Value);
            }
            await InvokeAsync(StateHasChanged);
        }

        [JSInvokable]
        public async Task OnDrawerResizeEnded(int size)
        {
            _isResizing = false;
            _resizedSize = Math.Max(0, MaxSize > 0 ? Math.Min(size, MaxSize.Value) : size);
            if (OnResizeEnd.HasDelegate)
            {
                await OnResizeEnd.InvokeAsync(this);
            }
            await InvokeAsync(StateHasChanged);
        }

        private async Task DisposeResizeHandlerAsync()
        {
            if (_resizeHandler == null)
            {
                return;
            }

            try
            {
                await _resizeHandler.InvokeVoidAsync("dispose");
                await _resizeHandler.DisposeAsync();
            }
            catch (JSDisconnectedException) { }
            catch (ObjectDisposedException) { }
            _resizeHandler = null;
        }

        private int _zIndex = DefaultZIndez;
        private string _zIndexStyle = "";

        /// <summary>
        /// trigger when mask is clicked
        /// </summary>
        /// <returns></returns>
        private async Task MaskClick(MouseEventArgs args)
        {
            if (MaskClosable && Mask)
            {
                await CloseClick(args);
            }
        }

        /// <summary>
        /// trigger when Closer is clicked
        /// </summary>
        /// <returns></returns>
        private async Task CloseClick(MouseEventArgs args)
        {
            if (DrawerRef != null)
            {
                await DrawerRef.CancelAsync(args);
                return;
            }

            Visible = false;
            if (OnClose.HasDelegate)
            {
                await OnClose.InvokeAsync(this);
            }
            if (VisibleChanged.HasDelegate)
            {
                await VisibleChanged.InvokeAsync(false);
            }
            if (OpenChanged.HasDelegate)
            {
                await OpenChanged.InvokeAsync(false);
            }
        }

        private Task HandleKeyDown(KeyboardEventArgs args) =>
            Keyboard && Visible && args.Key == "Escape" ? CloseClick(new MouseEventArgs()) : Task.CompletedTask;

        protected override void Dispose(bool disposing)
        {
            if (_resizeHandler != null)
            {
                _ = DisposeResizeHandlerAsync();
            }
            if (disposing && _mountedContainer is { } container)
            {
                _ = JsInvokeAsync(JSInteropConstants.DelElementFrom, "#" + Id, container);
            }
            _drawerReference?.Dispose();
            base.Dispose(disposing);
        }
    }
}
